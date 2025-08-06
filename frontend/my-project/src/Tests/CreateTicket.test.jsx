import React from 'react'
import { render, screen, fireEvent, waitFor } from '@testing-library/react'
import { describe, it, expect, vi, beforeEach } from 'vitest'
import CreateTicket from '../Pages/CreateTicket' // Adjust path
import axios from 'axios'
import { MemoryRouter } from 'react-router-dom'
import { toast } from 'react-toastify'

// Mock axios
vi.mock('axios')

// Mock toast
vi.mock('react-toastify', () => ({
  toast: {
    success: vi.fn(),
    error: vi.fn(),
  },
}))

const navigate = vi.fn()
vi.mock('react-router-dom', async () => {
  const actual = await vi.importActual('react-router-dom')
  return {...actual, useNavigate: () => navigate}
})

describe('CreateTicket Component', () => {
  beforeEach(() => {
    vi.clearAllMocks()
    navigate.mockClear()
    Storage.prototype.getItem = vi.fn((key) => key === 'userName' ? 'John Doe' : null)
  })

  it('renders form and shows initial creator', async () => {
    axios.get.mockImplementation(url => {
      if (url.includes('/User')) return Promise.resolve({ data: [{ userId: 'u1', name: 'Alice', teamName: 'Team A' }] })
      if (url.includes('/Team')) return Promise.resolve({ data: [{ teamId: 't1', teamName: 'Team A' }] })
      return Promise.resolve({ data: [] })
    })

    render(<MemoryRouter><CreateTicket /></MemoryRouter>)

    await waitFor(() => expect(axios.get).toHaveBeenCalledWith('https://localhost:7180/User'))
    await waitFor(() => expect(axios.get).toHaveBeenCalledWith('https://localhost:7180/Team'))

    expect(screen.getByLabelText(/creator/i)).toHaveValue('John Doe')
  })

  it('validates empty fields and shows alert', async () => {
    render(<MemoryRouter><CreateTicket /></MemoryRouter>)

    const alertSpy = vi.spyOn(window, 'alert').mockImplementation(() => {})

    fireEvent.click(screen.getByRole('button', { name: /create ticket/i }))

    await waitFor(() => expect(alertSpy).toHaveBeenCalledWith('Please enter title'))

    alertSpy.mockRestore()
  })

  it('submits form successfully and navigates', async () => {
    axios.get.mockImplementation(url => {
      if (url.includes('/User')) return Promise.resolve({ 
        data: [{ userId: 'u1', name: 'Bob', teamName: 'Team A' }] })
      if (url.includes('/Team')) return Promise.resolve({ data: [{ teamId: 't1', teamName: 'Team A' }] })
      return Promise.resolve({ data: [] })
    })

    axios.post.mockResolvedValueOnce({ data: { ticketId: 'ticket-xyz' } })

    render(<MemoryRouter><CreateTicket /></MemoryRouter>)

    fireEvent.change(screen.getByLabelText(/title/i), { target: { value: 'Test Title' } })
    fireEvent.change(screen.getByLabelText(/description/i), { target: { value: 'Test Description' } })
    fireEvent.change(screen.getByLabelText(/status/i), { target: { value: 'Open' } })
    fireEvent.change(screen.getByLabelText(/priority/i), { target: { value: 'High' } })
    fireEvent.change(screen.getByLabelText(/category/i), { target: { value: 'Bug' } })

    await waitFor(() => screen.getByLabelText(/team name/i))
    fireEvent.change(screen.getByLabelText(/team name/i), { target: { value: 'Team A' } })

    await waitFor(() => screen.getByLabelText(/assignee/i))
    fireEvent.change(screen.getByLabelText(/assignee/i), { target: { value: 'Bob' } })

    fireEvent.click(screen.getByRole('button', { name: /create ticket/i }))

    
      expect(axios.post).toHaveBeenCalledWith('https://localhost:7180/Ticket', expect.objectContaining({
        title: 'Test Title',
        description: 'Test Description',
        status: 'Open',
        priority: 'High',
        category: 'Bug',
        teamName: 'Team A',
        assignee: 'Bob',
        creator: 'John Doe',
      }))
    
await waitFor(() => {
  expect(toast.success).toHaveBeenCalledWith(
    'Ticket created successfully with ID: ticket-xyz',
    { autoClose: 3000 }
  )
})
  })
})
