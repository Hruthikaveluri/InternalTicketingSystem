import React from 'react';
import { Routes, Route, BrowserRouter } from 'react-router-dom';
import Login from '../Components/Login';
import Register from '../Pages/Register';
import Dashboard from '../Pages/Dashboard';
import CreateTicket from '../Pages/CreateTicket';
import TicketDetails from '../Pages/TicketDetails';
import UpdateTicket from '../Pages/UpdateTicket';
import TicketOverview from '../Pages/TicketOverview';
import ProtectedRoute from '../Components/ProtectedRoute';

function AppRoutes() {
  return (
    
    <Routes>
      <Route path="/" element={<Login />} />
      <Route path="/register" element={<Register />} />
       <Route
        path="/dashboard"
        element={
          <ProtectedRoute>
            <Dashboard />
          </ProtectedRoute>
        }
      />
      <Route path="/create-ticket" element={<CreateTicket />} />
      <Route path="/ticket/:ticketId" element={<TicketDetails />} />
      <Route path="/ticket/edit/:ticketId" element={<UpdateTicket />} />
      <Route path="/ticket-overview" element={<TicketOverview/>} /> 
    </Routes>
    

  );
}

export default AppRoutes;
