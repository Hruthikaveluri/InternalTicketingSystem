import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { toast } from 'react-toastify';
import axios from 'axios';

function CreateTicket() {
  const [ticket, setTicket] = useState({
    title: '',
    description: '',
    status: '',
    priority: '',
    createdDate: new Date().toISOString(),
    creator: '',
    assignee: '',
    category: '',
    teamName: ''
  });

  const [users, setUsers] = useState([]);
  const [teams, setTeams] = useState([]);
  const [filteredAssignees, setFilteredAssignees] = useState([]);

  const navigate = useNavigate();

  // Fetch users and teams
  useEffect(() => {
    const fetchData = async () => {
      try {
        const [userRes, teamRes] = await Promise.all([
          axios.get('https://localhost:7180/User'),
          axios.get('https://localhost:7180/Team')
        ]);
        setUsers(userRes.data);
        setTeams(teamRes.data);
        console.log(users.data.response);
        console.log(teams);
      } catch (error) {
        console.error('Failed to fetch users or teams', error);
      }
    };

    fetchData();
  }, []);

  // Set creator from localStorage
  useEffect(() => {
    const userName = localStorage.getItem('userName');
    if (userName) {
      setTicket((prev) => ({ ...prev, creator: userName }));
    }
  }, []);

  // Filter assignees based on selected team
  useEffect(() => {
    const team = teams.find(t => t.teamName === ticket.teamName);
    if (team) {
      const filtered = users.filter(u => u.teamName === team.teamName && u.name !== ticket.creator);
      setFilteredAssignees(filtered);
    } else {
      setFilteredAssignees([]);
    }
  }, [ticket.teamName, users, teams, ticket.creator]);

  const handleChange = (e) => {
    setTicket({ ...ticket, [e.target.name]: e.target.value });
  };

  const handleSubmit = async (e) => {
    e.preventDefault();

    for (const key in ticket) {
      if (!ticket[key]) {
        alert(`Please enter ${key}`);
        return;
      }
    }

    try {
      const response = await axios.post('https://localhost:7180/Ticket', ticket);
      const createdId = response.data.ticketId;
      toast.success(`Ticket created successfully with ID: ${createdId}`, { autoClose: 3000 });

      setTimeout(() => navigate('/dashboard'), 1000);
    } catch (error) {
      console.error(error);
      alert('Failed to create ticket.');
    }
  };

  return (
    <div className="min-h-screen flex items-center justify-center bg-gradient-to-br from-gray-900 to-gray-800 p-4">
      <div className="w-full max-w-2xl bg-gray-800 rounded-lg shadow-lg p-8">
        <h2 className="text-3xl font-semibold text-white mb-6 text-center">Create New Ticket</h2>

        <form onSubmit={handleSubmit} className="space-y-4 text-white">
          {/* Title */}
          <div>
            <label htmlFor='title' className="block mb-1">Title</label>
            <input
            id="title"
              type="text"
              name="title"
              value={ticket.title}
              onChange={handleChange}
              className="w-full px-4 py-2 rounded-md bg-gray-900 border border-gray-600 focus:ring-2 focus:ring-indigo-500 outline-none"
              placeholder="Enter title"
            />
          </div>

          {/* Description */}
          <div>
            <label htmlFor='description' className="block mb-1">Description</label>
            <textarea
            id="description"
              name="description"
              value={ticket.description}
              onChange={handleChange}
              className="w-full px-4 py-2 rounded-md bg-gray-900 border border-gray-600 focus:ring-2 focus:ring-indigo-500 outline-none"
              placeholder="Enter description"
              rows={4}
            ></textarea>
          </div>

          {/* Status */}
          <div>
            <label htmlFor='status' className="block mb-1">Status</label>
            <select
             id="status"
              name="status"
              value={ticket.status}
              onChange={handleChange}
              className="w-full px-4 py-2 rounded-md bg-gray-900 border border-gray-600 focus:ring-2 focus:ring-indigo-500 outline-none"
            >
              <option value="">-- Select Status --</option>
              <option value="Open">Open</option>
              <option value="InProgress">In Progress</option>
              <option value="Resolved">Resolved</option>
              <option value="Closed">Closed</option>
            </select>
          </div>

          {/* Priority */}
          <div>
            <label htmlFor='priority' className="block mb-1">Priority</label>
            <select
             id="priority"
              name="priority"
              value={ticket.priority}
              onChange={handleChange}
              className="w-full px-4 py-2 rounded-md bg-gray-900 border border-gray-600 focus:ring-2 focus:ring-indigo-500 outline-none"
            >
              <option value="">-- Select Priority --</option>
              <option value="Low">Low</option>
              <option value="Medium">Medium</option>
              <option value="High">High</option>
              <option value="Critical">Critical</option>
            </select>
          </div>

          {/* Category */}
          <div>
            <label htmlFor='category' className="block mb-1">Category</label>
            <select
            id="category"
              name="category"
              value={ticket.category}
              onChange={handleChange}
              className="w-full px-4 py-2 rounded-md bg-gray-900 border border-gray-600 focus:ring-2 focus:ring-indigo-500 outline-none"
            >
              <option value="">-- Select Category --</option>
              <option value="Bug">Bug</option>
              <option value="Feature">Feature</option>
              <option value="Task">Task</option>
              <option value="Support">Support</option>
            </select>
          </div>

          {/* Team Name */}
          <div>
            <label htmlFor='teamName' className="block mb-1">Team Name</label>
            <select
            id="teamName"
              name="teamName"
              value={ticket.teamName}
              onChange={handleChange}
              className="w-full px-4 py-2 rounded-md bg-gray-900 border border-gray-600 focus:ring-2 focus:ring-indigo-500 outline-none"
            >
              <option value="">-- Select Team --</option>
              {teams.map((team) => (
                <option key={team.teamId} value={team.teamName}>
                  {team.teamName}
                </option>
              ))}
            </select>
          </div>

          {/* Assignee */}
          <div>
            <label htmlFor='assignee' className="block mb-1">Assignee</label>
            <select
            id="assignee"
              name="assignee"
              value={ticket.assignee}
              onChange={handleChange}
              className="w-full px-4 py-2 rounded-md bg-gray-900 border border-gray-600 focus:ring-2 focus:ring-indigo-500 outline-none"
            >
              <option value="">-- Select Assignee --</option>
              {filteredAssignees.map((user) => (
                <option key={user.userId} value={user.name}>
                  {user.name}
                </option>
              ))}
            </select>
          </div>

          {/* Creator (Read-Only) */}
          <div>
            <label htmlFor='creator' className="block mb-1">Creator</label>
            <input
            id="creator"
              type="text"
              name="creator"
              value={ticket.creator}
              readOnly
              className="w-full px-4 py-2 rounded-md bg-gray-700 border border-gray-600 text-gray-300 cursor-not-allowed"
            />
          </div>

          {/* Submit Button */}
          <button
          id="submitTicketBtn"
            type="submit"
            className="w-full bg-indigo-600 hover:bg-indigo-700 text-white font-semibold py-2 rounded-md transition duration-300"
          >
            Create Ticket
          </button>
        </form>
      </div>
    </div>
  );
}

export default CreateTicket;
