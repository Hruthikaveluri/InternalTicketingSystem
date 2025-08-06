import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import axios from 'axios';

function Login() {
  const [form, setForm] = useState({ Email: '', Password: '' });
  const [errors, setErrors] = useState({});
  const navigate = useNavigate();

  // Validation logic
  const validate = () => {
    const newErrors = {};

    if (!form.Email.trim()) {
      newErrors.Email = "Email is required";
    } else if (!/^[\w-.]+@([\w-]+\.)+[\w-]{2,4}$/.test(form.Email)) {
      newErrors.Email = "Invalid email format";
    }

    if (!form.Password.trim()) {
      newErrors.Password = "Password is required";
    } else if (form.Password.length < 6) {
      newErrors.Password = "Password must be at least 6 characters";
    }

    return newErrors;
  };

  const handleChange = (e) => {
    setForm({ ...form, [e.target.name]: e.target.value });
    setErrors({ ...errors, [e.target.name]: "" });
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    const validationErrors = validate();
    if (Object.keys(validationErrors).length > 0) {
      setErrors(validationErrors);
      return;
    }

    try {
      const response = await axios.post('https://localhost:7180/User/login', form);

      localStorage.setItem('token', response.data.token);
      localStorage.setItem('userId', response.data.userId);
      localStorage.setItem('userName', response.data.userName);
      alert("Login successful!");
      localStorage.setItem("isLoggedIn", "true");
      navigate('/dashboard');
    } catch (err) {
      if (err.response?.status === 500) {
        alert("Invalid credentials");
      } else if (err.response?.status === 404) {
        alert("User not found. Redirecting to registration...");
        navigate('/register');
      } else {
        alert("Login failed. Please try again.");
      }
      console.error("Login error:", err);
    }
  };

  return (
    <div className="min-h-screen bg-gradient-to-r from-sky-100 to-indigo-200 flex items-center justify-center px-4">
      <div className="max-w-md w-full bg-white shadow-md rounded-lg p-8 space-y-6">
        <h2 className="text-3xl font-bold text-center text-indigo-700">Login to Your Account</h2>

        <form onSubmit={handleSubmit} className="space-y-4">
          {/* Email Field */}
          <div>
            <label className="block text-sm font-medium text-gray-700" htmlFor='email'>Email</label>
            <input
             id ="email"
              type="text"
              name="Email"
              value={form.Email}
              onChange={handleChange}
              className={`mt-1 w-full px-4 py-2 border rounded-md focus:outline-none focus:ring-2 ${
                errors.Email ? 'border-red-500 focus:ring-red-300' : 'border-gray-300 focus:ring-indigo-300'
              }`}
            />
            {errors.Email && <p className="text-red-500 text-sm mt-1">{errors.Email}</p>}
          </div>

          {/* Password Field */}
          <div>
            <label className="block text-sm font-medium text-gray-700" htmlFor='password'>Password</label>
            <input
             id="password"
              type="password"
              name="Password"
              value={form.Password}
              onChange={handleChange}
              className={`mt-1 w-full px-4 py-2 border rounded-md focus:outline-none focus:ring-2 ${
                errors.Password ? 'border-red-500 focus:ring-red-300' : 'border-gray-300 focus:ring-indigo-300'
              }`}
            />
            {errors.Password && <p className="text-red-500 text-sm mt-1">{errors.Password}</p>}
          </div>

          {/* Submit Button */}
          <div>
            <button
            id="loginButton"
              type="submit"
              className="w-full bg-indigo-600 hover:bg-indigo-500 text-white py-2 px-4 rounded-md transition duration-200"
            >
              Login
            </button>
          </div>
        </form>

        <p className="text-sm text-center text-gray-600">
          Don’t have an account?{" "}
          <button
            onClick={() => navigate('/register')}
            className="text-indigo-600 hover:underline"
          >
            Register
          </button>
        </p>
      </div>
    </div>
  );
}

export default Login;
