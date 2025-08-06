import React from 'react'
import { render, screen, fireEvent, waitFor } from '@testing-library/react'
import { describe, it, expect, vi, beforeEach } from 'vitest'
import Login from '../Components/Login' // Adjust the path as needed
import axios from 'axios'
import { MemoryRouter, useNavigate } from 'react-router-dom'

// Mock useNavigate from react-router-dom
vi.mock('react-router-dom', async () => {
  const actual = await vi.importActual('react-router-dom')
  return {
    ...actual,
    useNavigate: vi.fn(),
  }
})

// Mock axios post for api calls
vi.mock('axios')

describe('Login Component', () => {
  const navigate = vi.fn()
  const alertMock = vi.fn()

  beforeEach(() => {
    vi.clearAllMocks()
    useNavigate.mockReturnValue(navigate)
    global.alert = alertMock
  })

  it('renders form fields and login button', () => {
    render(
      <MemoryRouter>
        <Login />
      </MemoryRouter>
    )
    expect(screen.getByLabelText(/email/i)).toBeInTheDocument()
    expect(screen.getByLabelText(/password/i)).toBeInTheDocument()
    expect(screen.getByRole('button', { name: /login/i })).toBeInTheDocument()
  })

  it('shows validation errors when submitting empty form', async () => {
    
    fireEvent.click(screen.getByRole('button', { name: /login/i }))

    expect(await screen.findByText(/email is required/i)).toBeInTheDocument()
    expect(await screen.findByText(/password is required/i)).toBeInTheDocument()
  })

  it('shows validation errors for invalid email and short password', async () => {
    render(
      <MemoryRouter>
        <Login />
      </MemoryRouter>
    )

    fireEvent.change(screen.getByLabelText(/email/i), {
      target: { value: 'invalidemail' },
    })
    fireEvent.change(screen.getByLabelText(/password/i), {
      target: { value: '123' },
    })
    fireEvent.click(screen.getByRole('button', { name: /login/i }))

    expect(await screen.findByText(/invalid email format/i)).toBeInTheDocument()
    expect(await screen.findByText(/password must be at least 6 characters/i)).toBeInTheDocument()
  })

  it('submits form with valid data and navigates on success', async () => {
    axios.post.mockResolvedValue({
      data: { token: 'token123', userId: 'user123', userName: 'John Doe' },
    })

    render(
      <MemoryRouter>
        <Login />
      </MemoryRouter>
    )

    fireEvent.change(screen.getByLabelText(/email/i), {
      target: { value: 'test@example.com' },
    })
    fireEvent.change(screen.getByLabelText(/password/i), {
      target: { value: 'password123' },
    })

    fireEvent.click(screen.getByRole('button', { name: /login/i }))

    await waitFor(() => {
      expect(axios.post).toHaveBeenCalledWith(
        'https://localhost:7180/User/login',
        { Email: 'test@example.com', Password: 'password123' }
      )
    })

    await waitFor(() => {
      expect(localStorage.getItem('token')).toBe('token123')
      expect(localStorage.getItem('userId')).toBe('user123')
      expect(localStorage.getItem('userName')).toBe('John Doe')
    })

    expect(alertMock).toHaveBeenCalledWith('Login successful!')
    expect(navigate).toHaveBeenCalledWith('/dashboard')
  })

  it('handles API error 500 - invalid credentials', async () => {
    axios.post.mockRejectedValue({
      response: { status: 500 },
    })

    render(
      <MemoryRouter>
        <Login />
      </MemoryRouter>
    )

    fireEvent.change(screen.getByLabelText(/email/i), {
      target: { value: 'user@example.com' },
    })
    fireEvent.change(screen.getByLabelText(/password/i), {
      target: { value: 'password' },
    })

    fireEvent.click(screen.getByRole('button', { name: /login/i }))

    await waitFor(() => {
      expect(alertMock).toHaveBeenCalledWith('Invalid credentials')
    })
  })

  it('handles API error 404 - user not found, redirect to register', async () => {
    axios.post.mockRejectedValueOnce({
      response: { status: 404 },
    })

    render(
      <MemoryRouter>
        <Login />
      </MemoryRouter>
    )

    fireEvent.change(screen.getByLabelText(/email/i), {
      target: { value: 'unknown@example.com' },
    })
    fireEvent.change(screen.getByLabelText(/password/i), {
      target: { value: 'password123' },
    })

    fireEvent.click(screen.getByRole('button', { name: /login/i }))

    await waitFor(() => {
      expect(alertMock).toHaveBeenCalledWith('User not found. Redirecting to registration...')
      expect(navigate).toHaveBeenCalledWith('/register')
    })
  })

  it('handles other API errors gracefully', async () => {
    axios.post.mockRejectedValueOnce(new Error('Network error'))

    render(
      <MemoryRouter>
        <Login />
      </MemoryRouter>
    )

    fireEvent.change(screen.getByLabelText(/email/i), {
      target: { value: 'user@example.com' },
    })
    fireEvent.change(screen.getByLabelText(/password/i), {
      target: { value: 'password' },
    })

    fireEvent.click(screen.getByRole('button', { name: /login/i }))

    await waitFor(() => {
      expect(alertMock).toHaveBeenCalledWith('Login failed. Please try again.')
    })
  })
})
