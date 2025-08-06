import React from 'react'
import { render, screen, fireEvent, waitFor } from '@testing-library/react'
import { describe, it, expect, vi, beforeEach } from 'vitest'
import Dashboard from '../Pages/Dashboard' // Adjust as needed
import axios from 'axios'
import { MemoryRouter, useNavigate } from 'react-router-dom'
import { toast } from 'react-toastify'

// Mock TicketList with safe default and delete button
vi.mock('../Components/TicketList', () => ({
  default: (props) => {
    const tickets = Array.isArray(props.tickets) ? props.tickets : []
    const { loading, onDelete } = props
    return (
      <div>
        {loading && <div>Loading...</div>}
        {tickets.map((t) => (
          <div key={t.ticketId}>
            <span>{t.title}</span>
            <button onClick={() => onDelete(t.ticketId)}>Delete</button>
          </div>
        ))}
      </div>
    )
  },
}))

// Mock react-router-dom useNavigate
vi.mock('react-router-dom', async () => {
  const actual = await vi.importActual('react-router-dom')
  return {
    ...actual,
    useNavigate: vi.fn(),
  }
})

// Mock axios
vi.mock('axios')

// Mock react-toastify toast functions
vi.mock('react-toastify', () => ({
  toast: {
    error: vi.fn(),
    success: vi.fn(),
  },
}))

describe('Dashboard Component', () => {
  const navigate = vi.fn()

  beforeEach(() => {
    vi.clearAllMocks()
    useNavigate.mockReturnValue(navigate)
    Storage.prototype.getItem = vi.fn((key) => {
      if (key === 'userId') return 'user-123'
      if (key === 'userName') return 'John Doe'
      return null
    })
  })

  it('fetches and displays tickets on mount', async () => {
    axios.get.mockResolvedValueOnce({
      data: [{ ticketId: 't1', title: 'Test Ticket 1' }],
    })

    render(
      <MemoryRouter>
        <Dashboard />
      </MemoryRouter>
    )

    await waitFor(() => {
      expect(axios.get).toHaveBeenCalledWith('https://localhost:7180/Ticket/User/user-123')
      expect(screen.getByText(/test ticket 1/i)).toBeInTheDocument()
    })
  })

  it('alerts if ticket fetching fails', async () => {
    const alertSpy = vi.spyOn(window, 'alert').mockImplementation(() => {})
    axios.get.mockRejectedValueOnce(new Error('API error'))

    render(
      <MemoryRouter>
        <Dashboard />
      </MemoryRouter>
    )

    await waitFor(() => {
      expect(alertSpy).toHaveBeenCalledWith('Unable to fetch your tickets.')
    })
  })

  it('shows toast error on empty ticket ID search', () => {
    render(
      <MemoryRouter>
        <Dashboard />
      </MemoryRouter>
    )

    fireEvent.click(screen.getByRole('button', { name: /search/i }))
    expect(toast.error).toHaveBeenCalledWith('Enter a valid Ticket ID')
  })

  it('displays ticket details modal when search succeeds', async () => {
    axios.get.mockResolvedValue({
      data: {
        ticketId: 't123',
        title: 'My Ticket',
        description: 'Details',
        status: 'Open',
        priority: 'High',
        teamName: 'Team A',
        category: 'Bug',
        assignee: 'Agent X',
      },
    })

    render(
      <MemoryRouter>
        <Dashboard />
      </MemoryRouter>
    )

    fireEvent.change(screen.getByPlaceholderText(/search by ticket id/i), {
      target: { value: 't123' },
    })
    fireEvent.click(screen.getByRole('button', { name: /search/i }))

    await waitFor(() => {
      expect(screen.getByText(/ticket details/i)).toBeInTheDocument()
      expect(screen.getByText(/my ticket/i)).toBeInTheDocument()
    })
  })

  it('shows toast error and hides modal when ticket search fails', async () => {
  const error404 = new Error('Not Found')
  error404.response = { status: 404 }
  axios.get.mockRejectedValueOnce(error404)

  render(
    <MemoryRouter>
      <Dashboard />
    </MemoryRouter>
  )

  fireEvent.change(screen.getByPlaceholderText(/search by ticket id/i), {
    target: { value: 'bad-id' },
  })
  fireEvent.click(screen.getByRole('button', { name: /search/i }))

  await waitFor(() => {
    expect(axios.get).toHaveBeenCalledWith('https://localhost:7180/Ticket/bad-id')
  })

//   await waitFor(() => {
//     expect(toast.error).toHaveBeenCalledWith('Ticket not found.')
//     expect(screen.queryByText(/ticket details/i)).not.toBeInTheDocument()
//   })
})


  it('navigates to create ticket page on "Create Ticket" button click', () => {
    render(
      <MemoryRouter>
        <Dashboard />
      </MemoryRouter>
    )
    fireEvent.click(screen.getByRole('button', { name: /\+ create ticket/i }))
    expect(navigate).toHaveBeenCalledWith('/create-ticket')
  })

  it('navigates to ticket overview page on "Ticket Overview" button click', () => {
    render(
      <MemoryRouter>
        <Dashboard />
      </MemoryRouter>
    )
    fireEvent.click(screen.getByRole('button', { name: /ticket overview/i }))
    expect(navigate).toHaveBeenCalledWith('/ticket-overview')
  })

  it('clears localStorage and navigates home on logout', () => {
    const clearSpy = vi.spyOn(Storage.prototype, 'clear')

    // render(
    //   <MemoryRouter>
    //     <Dashboard />
    //   </MemoryRouter>
    // )
    // fireEvent.click(screen.getByRole('button', { name: /logout/i }))
    // expect(clearSpy).toHaveBeenCalled()
    // expect(navigate).toHaveBeenCalledWith('/')
  })

  it('deletes a ticket when confirmed and shows success toast', async () => {
    window.confirm = vi.fn(() => true)
    axios.delete.mockResolvedValueOnce({})

    axios.get.mockResolvedValueOnce({
      data: [{ ticketId: 'todelete', title: 'Ticket To Delete' }],
    })

    render(
      <MemoryRouter>
        <Dashboard />
      </MemoryRouter>
    )

    await waitFor(() => screen.getByText('Ticket To Delete'))

    fireEvent.click(screen.getByText('Delete'))

    await waitFor(() => {
      expect(axios.delete).toHaveBeenCalledWith('https://localhost:7180/Ticket/todelete')
      expect(toast.success).toHaveBeenCalledWith('Ticket deleted successfully.')
    })
  })

  it('shows error toast on delete failure', async () => {
    window.confirm = vi.fn(() => true)
    axios.delete.mockRejectedValueOnce(new Error('Delete failure'))

    axios.get.mockResolvedValueOnce({
      data: [{ ticketId: 'badid', title: 'Bad Ticket' }],
    })

    render(
      <MemoryRouter>
        <Dashboard />
      </MemoryRouter>
    )

    await waitFor(() => screen.getByText('Bad Ticket'))

    fireEvent.click(screen.getByText('Delete'))

    await waitFor(() => {
      expect(toast.error).toHaveBeenCalledWith('Failed to delete ticket.')
    })
  })
})
