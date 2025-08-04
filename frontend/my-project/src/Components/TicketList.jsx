import React from 'react';
import TicketCard from './TicketCard';

function TicketList({ tickets, loading, onDelete }) {
  if (loading) return <p>Loading tickets...</p>;
  if (!tickets.length) return <p>No tickets found.</p>;

  return (
    <div style={{ display: 'flex', flexWrap: 'wrap', gap: '20px' }}>
      {tickets.map((ticket) => (
        <TicketCard key={ticket.ticketId} ticket={ticket} onDelete={onDelete} />
      ))}
    </div>
  );
}

export default TicketList;
