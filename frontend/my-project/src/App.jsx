import React from 'react';
import { ToastContainer } from 'react-toastify';
import 'react-toastify/dist/ReactToastify.css';
import { BrowserRouter } from 'react-router-dom';
import AppRoutes from './Routes/AppRoutes'; // adjust path if needed
import Navbar from './Components/Navbar';   // adjust path if needed
import "./index.css"

const App = () => {
  return (
    <BrowserRouter>
      <Navbar />
       <ToastContainer position="top-right" autoClose={3000} />
      <AppRoutes />
    </BrowserRouter>
  );
};


export default App;
