import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { authAPI } from '../services/api';

function Register() {
  const [formData, setFormData] = useState({
    email: '',
    password: '',
    confirmPassword: '',
    fullName: ''
  });
  const [error, setError] = useState('');
  const navigate = useNavigate();

  const handleSubmit = async (e) => {
    e.preventDefault();
    
    if (formData.password !== formData.confirmPassword) {
      setError('Passwords do not match');
      return;
    }

    try {
      const response = await authAPI.register({
        email: formData.email,
        password: formData.password,
        fullName: formData.fullName,
        authProvider: 'Email'
      });
      
      localStorage.setItem('token', response.data.token);
      localStorage.setItem('userId', response.data.userId);
      localStorage.setItem('userEmail', response.data.email);
      
      navigate('/create-profile');
    } catch (err) {
      setError(err.response?.data?.message || 'Registration failed');
    }
  };

  return (
    <div className="bg-gradient-to-br from-slate-900 via-blue-950 to-slate-900 min-h-screen flex items-center justify-center p-6">
      <div className="max-w-[480px] w-full glossy-card rounded-2xl shadow-2xl shadow-blue-500/20 p-8 md:p-12">
        <div className="flex flex-col items-center gap-4 mb-8">
          <img src="/logo.jpeg" alt="Conceptify" className="h-20 w-auto rounded-xl shadow-lg shadow-blue-500/30" />
          <h2 className="text-3xl font-black text-slate-100">Create Account</h2>
          <p className="text-slate-300 text-center">Join Conceptify and start your learning adventure!</p>
        </div>

        {error && <div className="mb-4 p-3 bg-red-900/50 text-red-200 rounded-lg border border-red-700/50 backdrop-blur-sm">{error}</div>}

        <form onSubmit={handleSubmit} className="space-y-4">
          <div>
            <label className="text-slate-300 text-sm font-bold ml-1">Full Name</label>
            <input
              type="text"
              value={formData.fullName}
              onChange={(e) => setFormData({...formData, fullName: e.target.value})}
              className="w-full px-4 py-3 rounded-xl border border-blue-500/30 bg-slate-800/50 focus:border-blue-400 focus:ring-2 focus:ring-blue-500/20 text-slate-100 backdrop-blur-sm transition-all mt-2"
              placeholder="Enter your full name"
              required
            />
          </div>

          <div>
            <label className="text-slate-300 text-sm font-bold ml-1">Email</label>
            <input
              type="email"
              value={formData.email}
              onChange={(e) => setFormData({...formData, email: e.target.value})}
              className="w-full px-4 py-3 rounded-xl border border-blue-500/30 bg-slate-800/50 focus:border-blue-400 focus:ring-2 focus:ring-blue-500/20 text-slate-100 backdrop-blur-sm transition-all mt-2"
              placeholder="your.email@example.com"
              required
            />
          </div>

          <div>
            <label className="text-slate-300 text-sm font-bold ml-1">Password</label>
            <input
              type="password"
              value={formData.password}
              onChange={(e) => setFormData({...formData, password: e.target.value})}
              className="w-full px-4 py-3 rounded-xl border border-blue-500/30 bg-slate-800/50 focus:border-blue-400 focus:ring-2 focus:ring-blue-500/20 text-slate-100 backdrop-blur-sm transition-all mt-2"
              placeholder="Create a strong password"
              required
            />
          </div>

          <div>
            <label className="text-slate-300 text-sm font-bold ml-1">Confirm Password</label>
            <input
              type="password"
              value={formData.confirmPassword}
              onChange={(e) => setFormData({...formData, confirmPassword: e.target.value})}
              className="w-full px-4 py-3 rounded-xl border border-blue-500/30 bg-slate-800/50 focus:border-blue-400 focus:ring-2 focus:ring-blue-500/20 text-slate-100 backdrop-blur-sm transition-all mt-2"
              placeholder="Re-enter your password"
              required
            />
          </div>

          <button type="submit" className="w-full bg-gradient-to-r from-blue-600 to-blue-500 hover:from-blue-500 hover:to-blue-600 text-white font-black text-lg py-4 rounded-xl shadow-lg shadow-blue-500/30 hover:shadow-blue-500/50 hover:scale-[1.02] transition-all mt-6">
            Create Account
          </button>
        </form>

        <div className="mt-6 text-center">
          <button onClick={() => navigate('/')} className="text-slate-400 hover:text-blue-400 font-bold transition-colors">
            Already have an account? Login
          </button>
        </div>
      </div>
    </div>
  );
}

export default Register;
