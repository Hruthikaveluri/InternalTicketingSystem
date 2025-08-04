import React, { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import axios from 'axios';
import { toast } from 'react-toastify';

function UpdateTicket() {
  const { ticketId } = useParams();
  const navigate = useNavigate();

  const [users, setUsers] = useState([]);
  const [ticket, setTicket] = useState({
    title: '',
    description: '',
    status: '',
    priority: '',
    assignee: '',
    category: '',
  });

  useEffect(() => {
    const fetchTicket = async () => {
      try {
        const response = await axios.get(`https://localhost:7180/Ticket/${ticketId}`);
        setTicket(response.data);
      } catch (error) {
        console.error('Failed to fetch ticket:', error);
        toast.error('Ticket not found.');
        navigate('/dashboard');
      }
    };
    fetchTicket();
  }, [ticketId, navigate]);

  useEffect(() => {
    const fetchUsers = async () => {
      try {
        const res = await axios.get('https://localhost:7180/User');
        setUsers(res.data);
      } catch (error) {
        console.error('Failed to fetch users', error);
      }
    };
    fetchUsers();
  }, []);

  const handleChange = (e) => {
    const { name, value } = e.target;
    setTicket((prevTicket) => ({
      ...prevTicket,
      [name]: value,
    }));
  };

  const handleUpdate = async (e) => {
    e.preventDefault();
    try {
      await axios.put(`https://localhost:7180/Ticket/${ticketId}`, ticket);
      toast.success(` Ticket updated successfully!`);
      navigate('/dashboard');
    } catch (err) {
      console.error('Update failed:', err);
      toast.error('Failed to update ticket.');
      navigate('/dashboard');
    }
  };

  return (
    <div className="min-h-screen flex items-center justify-center bg-gradient-to-br from-gray-900 to-gray-800 p-6">
      <div className="w-full max-w-2xl bg-gray-800 text-white rounded-lg shadow-md p-8">
        <h2 className="text-3xl font-bold text-center mb-6">Edit Ticket</h2>

        <form onSubmit={handleUpdate} className="space-y-4">
          {/* Title */}
          <div>
            <label className="block mb-1">Title</label>
            <input
              type="text"
              name="title"
              value={ticket.title}
              onChange={handleChange}
              required
              className="w-full px-4 py-2 rounded-md bg-gray-900 border border-gray-600 focus:ring-2 focus:ring-indigo-500"
              placeholder="Enter title"
            />
          </div>

          {/* Description */}
          <div>
            <label className="block mb-1">Description</label>
            <textarea
              name="description"
              value={ticket.description}
              onChange={handleChange}
              required
              rows={4}
              className="w-full px-4 py-2 rounded-md bg-gray-900 border border-gray-600 focus:ring-2 focus:ring-indigo-500"
              placeholder="Enter description"
            />
          </div>

          {/* Status */}
          <div>
            <label className="block mb-1">Status</label>
            <select
              name="status"
              value={ticket.status}
              onChange={handleChange}
              required
              className="w-full px-4 py-2 rounded-md bg-gray-900 border border-gray-600 focus:ring-2 focus:ring-indigo-500"
            >
              <option value="">-- Select Status --</option>
              <option value="Open">Open</option>
              <option value="In Progress">In Progress</option>
              <option value="Resolved">Resolved</option>
              <option value="Closed">Closed</option>
            </select>
          </div>

          {/* Priority */}
          <div>
            <label className="block mb-1">Priority</label>
            <select
              name="priority"
              value={ticket.priority}
              onChange={handleChange}
              required
              className="w-full px-4 py-2 rounded-md bg-gray-900 border border-gray-600 focus:ring-2 focus:ring-indigo-500"
            >
              <option value="">-- Select Priority --</option>
              <option value="Low">Low</option>
              <option value="Medium">Medium</option>
              <option value="High">High</option>
              <option value="Critical">Critical</option>
            </select>
          </div>

          {/* Assignee */}
          <div>
            <label className="block mb-1">Assignee</label>
            <select
              name="assignee"
              value={ticket.assignee}
              onChange={handleChange}
              className="w-full px-4 py-2 rounded-md bg-gray-900 border border-gray-600 focus:ring-2 focus:ring-indigo-500"
            >
              <option value="">-- Select Assignee --</option>
              {users
                .filter((user) => user.name !== ticket.creator)
                .map((user) => (
                  <option key={user.userId} value={user.name}>
                    {user.name}
                  </option>
                ))}
            </select>
          </div>

          {/* Category */}
          <div>
            <label className="block mb-1">Category</label>
            <select
              name="category"
              value={ticket.category}
              onChange={handleChange}
              className="w-full px-4 py-2 rounded-md bg-gray-900 border border-gray-600 focus:ring-2 focus:ring-indigo-500"
            >
              <option value="">-- Select Category --</option>
              <option value="Bug">Bug</option>
              <option value="Feature">Feature</option>
              <option value="Task">Task</option>
              <option value="Support">Support</option>
            </select>
          </div>

          {/* Submit */}
          <button
            type="submit"
            className="w-full bg-indigo-600 hover:bg-indigo-700 text-white font-semibold py-2 rounded-md transition duration-300"
          >
            Update Ticket
          </button>
        </form>
      </div>
    </div>
  );
}

export default UpdateTicket;
