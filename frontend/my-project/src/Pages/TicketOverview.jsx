import React, { useEffect, useState } from "react";
import axios from "axios";
import {
  BarChart,
  Bar,
  PieChart,
  Pie,
  Cell,
  Tooltip,
  ResponsiveContainer,
  XAxis,
  YAxis,
  Legend,
} from "recharts";
import { useNavigate } from "react-router-dom";

const COLORS = ["#1E88E5", "#FFC107", "#4CAF50", "#E53935", "#9C27B0"];

const TicketDashboard = () => {
  const [data, setData] = useState(null);
  const userId = localStorage.getItem("userId");
  const navigate = useNavigate();

  useEffect(() => {
    axios
      .get(`https://localhost:7180/Ticket/Overview/User/${userId}`)
      .then((res) => {
        console.log("Dashboard data:", res.data); // Debug output
        setData(res.data);
      })
      .catch((err) => console.error("Dashboard error:", err));
  }, []);

  if (!data) return <div className="text-center p-10 text-gray-500 text-xl">Loading...</div>;

  const formatData = (obj) =>
    Object.entries(obj || {}).map(([key, value]) => ({ name: key, value }));

  const priorityData = formatData(data.priorityBreakdown);
  const categoryData = formatData(data.categoryBreakdown);

  return (
    <div className="min-h-screen bg-gradient-to-br from-gray-100 to-indigo-50 p-8">
      {/* Header */}
      <div className="flex justify-between items-center mb-6">
        <h1 className="text-3xl font-bold text-black-500">Helpdesk Ticket Dashboard</h1>
        <button
          onClick={() => navigate("/dashboard")}
          className="bg-indigo-600 hover:bg-indigo-700 text-white font-semibold px-4 py-2 rounded-lg shadow"
        >
          Back to Dashboard
        </button>
      </div>

      {/* Stat Boxes */}
      <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4 mb-10">
        <StatBox label="Tickets Due Today" value={data.ticketsDueToday} color="bg-yellow-500" />
        <StatBox label="Open Tickets" value={data.openTickets} color="bg-blue-600" />
        <StatBox label="Resolved Tickets" value={data.resolvedTickets} color="bg-green-500" />
        <StatBox label="Closed Tickets" value={data.closedTickets} color="bg-red-500" />
        <StatBox label="All Tickets" value={data.allTickets} color="bg-gray-800" />
      </div>

      {/* Charts */}
      <div className="grid md:grid-cols-2 lg:grid-cols-3 gap-6">
        {/* Pie Chart */}
        <ChartCard title="Tickets by Priority">
          <ResponsiveContainer width="100%" height={250}>
            <PieChart>
              <Pie
                data={priorityData}
                dataKey="value"
                nameKey="name"
                outerRadius={90}
                label
              >
                {priorityData.map((entry, index) => (
                  <Cell key={`cell-${index}`} fill={COLORS[index % COLORS.length]} />
                ))}
              </Pie>
              <Tooltip />
            </PieChart>
          </ResponsiveContainer>
        </ChartCard>

        {/* Bar Chart */}
        <ChartCard title="Open Tickets by Category">
          <ResponsiveContainer width="100%" height={250}>
            <BarChart data={categoryData}>
              <XAxis dataKey="name" />
              <YAxis />
              <Tooltip />
              <Legend />
              <Bar dataKey="value" fill="#43A047" />
            </BarChart>
          </ResponsiveContainer>
        </ChartCard>
      </div>
    </div>
  );
};

// StatBox Component
const StatBox = ({ label, value, color }) => (
  <div className={`rounded-xl ${color} text-white p-4 shadow-md text-center`}>
    <div className="text-base md:text-lg font-medium">{label}</div>
    <div className="text-3xl font-bold mt-2">{value}</div>
  </div>
);

// ChartCard Component
const ChartCard = ({ title, children }) => (
  <div className="bg-white p-5 rounded-xl shadow-md">
    <h2 className="text-lg font-bold mb-3 text-gray-700">{title}</h2>
    {children}
  </div>
);

export default TicketDashboard;
