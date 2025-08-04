import React, { useEffect, useState } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import axios from 'axios';

function TicketDetails() {
  const { ticketId } = useParams();
  const navigate = useNavigate();
  const [ticket, setTicket] = useState(null);

  useEffect(() => {
    const fetchTicket = async () => {
      try {
        const res = await axios.get(`https://localhost:7180/Ticket/${ticketId}`);
        setTicket(res.data);
      } catch (error) {
        console.error('Failed to fetch ticket:', error);
        alert('Ticket not found.');
        navigate('/dashboard');
      }
    };

    fetchTicket();
  }, [ticketId, navigate]);

  if (!ticket)
    return <p className="text-gray-300 text-center mt-10">Loading ticket details...</p>;

  return (
    <div className="min-h-screen flex items-center justify-center bg-gradient-to-br from-gray-900 to-gray-800 p-6">
      <div className="w-full max-w-2xl bg-gray-850 rounded-lg shadow-2xl p-8 text-white border border-gray-700">
        <h2 className="text-3xl font-bold text-indigo-300 mb-6 border-b border-gray-600 pb-2">
          🎫 Ticket Details
        </h2>

        <div className="space-y-4 text-sm md:text-base">
          <Detail label="Title" value={ticket.title} color="text-cyan-300" />
          <Detail label="Status" value={ticket.status} color="text-green-400" />
          <Detail label="Priority" value={ticket.priority} color="text-red-400" />
          <Detail label="Category" value={ticket.category} color="text-yellow-300" />
          <Detail label="Team" value={ticket.teamName} color="text-blue-300" />
          <Detail label="Assignee" value={ticket.assignee} color="text-purple-300" />
          <Detail label="Creator" value={ticket.creator} color="text-pink-300" />
          <Detail
            label="Created Date"
            value={new Date(ticket.createdDate).toLocaleString()}
            color="text-gray-300"
          />

          {/* Description as its own styled block */}
          <div>
            <p className="text-gray-400 font-medium mb-1">Description:</p>
            <div className="bg-gray-700 text-gray-100 p-4 rounded-md border border-gray-600">
              {ticket.description}
            </div>
          </div>
        </div>

        <button
          onClick={() => navigate('/dashboard')}
          className="mt-8 w-full py-2 px-4 bg-indigo-600 hover:bg-indigo-700 hover:shadow-lg transition duration-300 rounded-md font-semibold"
        >
          🔙 Back to Dashboard
        </button>
      </div>
    </div>
  );
}

const Detail = ({ label, value, color }) => (
  <div className="flex justify-between items-center border-b border-gray-700 pb-1">
    <span className="text-gray-400">{label}:</span>
    <span className={`font-semibold ${color}`}>{value}</span>
  </div>
);

export default TicketDetails;
