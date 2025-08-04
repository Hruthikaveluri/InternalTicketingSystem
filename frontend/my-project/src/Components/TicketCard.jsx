import React from 'react';
import { useNavigate } from 'react-router-dom';
import { FaTrash, FaEdit } from 'react-icons/fa';

function TicketCard({ ticket, onDelete }) {
  const navigate = useNavigate();

  const handleNavigate = () => navigate(`/ticket/${ticket.ticketId}`);
  const handleEdit = (e) => {
    e.stopPropagation();
    navigate(`/ticket/edit/${ticket.ticketId}`);
  };
  const handleDelete = (e) => {
    e.stopPropagation();
    onDelete(ticket.ticketId);
  };

  return (
    <div
    id="ticket-card"
      onClick={handleNavigate}
      className="bg-gray-700 hover:bg-gray-600 transition duration-300 text-white rounded-lg shadow-md p-4 cursor-pointer w-full sm:w-72"
    >
      <h1>{ticket.ticketId}</h1>
      <h4 className="text-lg font-semibold mb-1 truncate">{ticket.title}</h4>
      <p className="text-sm text-gray-300">Status: <span className="text-indigo-300">{ticket.status}</span></p>
      <p className="text-sm text-gray-300 mb-3">Assignee: <span className="text-indigo-200">{ticket.assignee}</span></p>

      <div className="flex justify-end space-x-4">
        <FaEdit
          title="Edit"
          className="text-indigo-400 hover:text-indigo-300 transition"
          onClick={handleEdit}
        />
        <FaTrash
          title="Delete"
          className="text-red-400 hover:text-red-300 transition"
          onClick={handleDelete}
        />
      </div>
    </div>
  );
}

export default TicketCard;
