import React, { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import axios from 'axios';
import TicketList from '../Components/TicketList';
import { toast } from 'react-toastify';

function Dashboard() {
  const navigate = useNavigate();
  const userId = localStorage.getItem('userId');
  const userName = localStorage.getItem('userName');

  const [tickets, setTickets] = useState([]);
  const [loading, setLoading] = useState(false);
  const [searchId, setSearchId] = useState('');
  const [searchedTicket, setSearchedTicket] = useState(null);
  const [showModal, setShowModal] = useState(false);

  useEffect(() => {
    fetchUserTickets();
  }, []);

  const fetchUserTickets = async () => {
    setLoading(true);
    try {
      const response = await axios.get(`https://localhost:7180/Ticket/User/${userId}`);
      setTickets(response.data);
    } catch (error) {
      console.error('Failed to fetch tickets:', error);
      alert('Unable to fetch your tickets.');
    }
    setLoading(false);
  };

  const handleSearch = async () => {
    if (!searchId.trim()) return toast.error('Enter a valid Ticket ID');

    try {
      const response = await axios.get(`https://localhost:7180/Ticket/${searchId}`);
      setSearchedTicket(response.data);
      setShowModal(true);
    } catch (error) {
      console.error('Ticket not found:', error);
      toast.error('Ticket not found.');
      setSearchedTicket(null);
      setShowModal(false);
    }
  };

  const handleCreateTicket = () => navigate('/create-ticket');
  const handleOverview = () => navigate('/ticket-overview');

  const handleLogout = () => {
    localStorage.clear();
    navigate('/');
  };

  const handleDelete = async (ticketId) => {
    if (!window.confirm('Are you sure you want to delete this ticket?')) return;

    try {
      await axios.delete(`https://localhost:7180/Ticket/${ticketId}`);
      setTickets((prev) => prev.filter((t) => t.ticketId !== ticketId));
      toast.success('Ticket deleted successfully.');
    } catch (error) {
      console.error('Delete failed:', error);
      toast.error('Failed to delete ticket.');
    }
  };

  return (
    <div className="min-h-screen bg-gradient-to-br from-gray-900 via-gray-800 to-gray-900 text-white px-6 py-10">
      <div className="max-w-4xl mx-auto">
        {/* Header */}
        <header className="flex justify-between items-center mb-8">
          <h1 className="text-3xl font-bold">
            Welcome, <span className="text-indigo-400">{userName}</span>
          </h1>
          <button
            onClick={handleLogout}
            className="bg-red-600 hover:bg-red-700 text-white font-semibold px-4 py-2 rounded-md transition duration-300"
          >
            Logout
          </button>
        </header>

        {/* Search Box */}
        <div className="mb-6 flex flex-col md:flex-row md:justify-between md:items-center space-y-4 md:space-y-0 md:space-x-4">
          <input
            type="text"
            placeholder="Search by Ticket ID"
            value={searchId}
            onChange={(e) => setSearchId(e.target.value)}
            className="w-full md:w-2/3 p-3 rounded-md text-white shadow-inner focus:outline-none focus:ring-2 focus:ring-indigo-500"
          />
          <button
            onClick={handleSearch}
            className="bg-blue-600 hover:bg-blue-700 text-white font-semibold px-4 py-2 rounded-md transition duration-300"
          >
            Search
          </button>
        </div>

        {/* Buttons */}
        <div className="mb-6 flex justify-end space-x-4">
          <button
            onClick={handleOverview}
            className="bg-yellow-500 hover:bg-yellow-600 text-white font-semibold px-5 py-2 rounded-md shadow transition duration-300"
          >
            Ticket Overview
          </button>
          <button
            id="createTicketBtn"
            onClick={handleCreateTicket}
            className="bg-indigo-600 hover:bg-indigo-700 text-white font-semibold px-5 py-2 rounded-md shadow transition duration-300"
          >
            + Create Ticket
          </button>
        </div>

        {/* Ticket List */}
        <section className="bg-gray-800 rounded-lg shadow-md p-6">
          <h2 className="text-xl font-semibold mb-4 border-b border-gray-600 pb-2">Your Tickets</h2>
          <TicketList tickets={tickets} loading={loading} onDelete={handleDelete} />
        </section>

        {/* Search Modal */}
        {showModal && searchedTicket && (
          <div className="fixed inset-0 z-50 flex items-center justify-center bg-black bg-opacity-70 backdrop-blur-sm">
            <div className="bg-white text-gray-900 p-6 rounded-xl shadow-2xl w-full max-w-xl border border-indigo-300">
              <h2 className="text-3xl font-bold text-indigo-700 mb-4 text-center">Ticket Details</h2>
              <div className="space-y-3 text-lg">
                <p><strong>ID:</strong> {searchedTicket.ticketId}</p>
                <p><strong>Title:</strong> {searchedTicket.title}</p>
                <p><strong>Description:</strong> {searchedTicket.description}</p>
                <p><strong>Status:</strong> {searchedTicket.status}</p>
                <p><strong>Priority:</strong> {searchedTicket.priority}</p>
                <p><strong>Team:</strong> {searchedTicket.teamName}</p>
                <p><strong>Category:</strong> {searchedTicket.category}</p>
                <p><strong>Assignee:</strong> {searchedTicket.assignee}</p>
              </div>

              <div className="mt-6 flex justify-end space-x-4">
                <button
                  onClick={() => {
                    setSearchId('');
                    setSearchedTicket(null);
                    setShowModal(false);
                  }}
                  className="bg-gray-500 hover:bg-gray-600 text-white font-semibold px-4 py-2 rounded"
                >
                  Clear
                </button>
                <button
                  onClick={() => setShowModal(false)}
                  className="bg-red-600 hover:bg-red-700 text-white font-semibold px-4 py-2 rounded"
                >
                  Close
                </button>
              </div>
            </div>
          </div>
        )}
      </div>
    </div>
  );
}

export default Dashboard;
