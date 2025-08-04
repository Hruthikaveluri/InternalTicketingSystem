import React, { useState, useEffect } from "react";
import axios from "axios";
import { useNavigate } from "react-router-dom";

function Register() {
  const [form, setForm] = useState({
    Name: "",
    Email: "",
    Password: "",
    TeamName: "",
  });

  const [errors, setErrors] = useState({});
  const [teams, setTeams] = useState([]);
  const [showPassword, setShowPassword] = useState(false);
  const [apiError, setApiError] = useState("");
  const navigate = useNavigate();

  // Fetch teams on mount
  useEffect(() => {
    axios
      .get("https://localhost:7180/Team")
      .then((res) => setTeams(res.data))
      .catch((err) => console.error("Error fetching teams:", err));
  }, []);

  const validateForm = () => {
    const newErrors = {};

    if (!form.Name.trim()) {
      newErrors.Name = "Name is required";
    } else if (form.Name.startsWith(" ")) {
      newErrors.Name = "Name should not start with a space";
    }

    if (!form.Email.trim()) {
      newErrors.Email = "Email is required";
    } else if (!form.Email.endsWith("@gmail.com")) {
      newErrors.Email = "Email must end with @gmail.com";
    }

    if (!form.Password.trim()) {
      newErrors.Password = "Password is required";
    } else {
      const specialCharRegex = /[!@#$%^&*(),.?":{}|<>]/;
      if (form.Password.length < 6) {
        newErrors.Password = "Password must be at least 6 characters";
      } else if (!specialCharRegex.test(form.Password)) {
        newErrors.Password = "Password must contain at least one special character";
      }
    }

    if (!form.TeamName.trim()) {
      newErrors.TeamName = "Team Name is required";
    }

    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleChange = (e) => {
    setForm({ ...form, [e.target.name]: e.target.value });
    setErrors({ ...errors, [e.target.name]: "" });
    setApiError(""); // Clear API errors
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!validateForm()) return;

    try {
      await axios.post("https://localhost:7180/User/register", form);
      alert("Registration successful! Redirecting to login...");
      navigate("/");
    } catch (err) {
      const msg =
        err.response?.data?.message || "Registration failed. Please try again.";
      setApiError(msg);
    }
  };

  return (
    <div className="min-h-screen bg-gradient-to-r from-gray-900 via-gray-800 to-gray-900 flex items-center justify-center px-4">
      <div className="bg-gray-800 shadow-lg rounded-lg w-full max-w-md p-8">
        <h2 className="text-3xl font-semibold text-white mb-6 text-center">Register</h2>

        {apiError && (
          <p className="text-red-500 text-sm text-center mb-4">{apiError}</p>
        )}

        <form onSubmit={handleSubmit} noValidate>
          {/* Name */}
          <div className="mb-4">
            <label htmlFor="Name" className="block text-gray-300 mb-1 font-medium">
              Name
            </label>
            <input
              type="text"
              id="Name"
              name="Name"
              value={form.Name}
              onChange={handleChange}
              className={`w-full px-4 py-2 rounded-md bg-gray-900 text-white border ${
                errors.Name ? "border-red-500" : "border-gray-600"
              } focus:outline-none focus:ring-2 focus:ring-indigo-500`}
            />
            {errors.Name && (
              <p className="text-red-500 mt-1 text-sm">{errors.Name}</p>
            )}
          </div>

          {/* Email */}
          <div className="mb-4">
            <label htmlFor="Email" className="block text-gray-300 mb-1 font-medium">
              Email
            </label>
            <input
              type="email"
              id="Email"
              name="Email"
              value={form.Email}
              onChange={handleChange}
              className={`w-full px-4 py-2 rounded-md bg-gray-900 text-white border ${
                errors.Email ? "border-red-500" : "border-gray-600"
              } focus:outline-none focus:ring-2 focus:ring-indigo-500`}
            />
            {errors.Email && (
              <p className="text-red-500 mt-1 text-sm">{errors.Email}</p>
            )}
          </div>

          {/* Password */}
          <div className="mb-4">
            <label htmlFor="Password" className="block text-gray-300 mb-1 font-medium">
              Password
            </label>
            <div className="relative">
              <input
                type={showPassword ? "text" : "password"}
                id="Password"
                name="Password"
                value={form.Password}
                onChange={handleChange}
                className={`w-full px-4 py-2 rounded-md bg-gray-900 text-white border ${
                  errors.Password ? "border-red-500" : "border-gray-600"
                } focus:outline-none focus:ring-2 focus:ring-indigo-500`}
              />
              <button
                type="button"
                onClick={() => setShowPassword(!showPassword)}
                className="absolute inset-y-0 right-3 text-sm text-gray-400"
              >
                {showPassword ? "Hide" : "Show"}
              </button>
            </div>
            {errors.Password && (
              <p className="text-red-500 mt-1 text-sm">{errors.Password}</p>
            )}
          </div>

          {/* Team Dropdown */}
          <div className="mb-6">
            <label htmlFor="TeamName" className="block text-gray-300 mb-1 font-medium">
              Team Name
            </label>
            <select
              id="TeamName"
              name="TeamName"
              value={form.TeamName}
              onChange={handleChange}
              className={`w-full px-4 py-2 rounded-md focus:outline-none focus:ring-2 focus:ring-indigo-500 transition ${
                errors.TeamName ? "border-2 border-red-500" : "border border-gray-600"
              } bg-gray-900 text-white`}
            >
              <option value="">Select a team</option>
              {teams.map((team) => (
                <option key={team.teamId} value={team.teamName}>
                  {team.teamName}
                </option>
              ))}
            </select>
            {errors.TeamName && (
              <p className="text-red-500 mt-1 text-sm">{errors.TeamName}</p>
            )}
          </div>

          <button
            type="submit"
            className="w-full bg-indigo-600 hover:bg-indigo-700 text-white font-semibold py-2 rounded-md transition duration-300"
          >
            Register
          </button>
        </form>
      </div>
    </div>
  );
}

export default Register;
