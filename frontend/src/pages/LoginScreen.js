import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { authAPI } from '../services/api';
import logger from '../services/logger';

function LoginScreen() {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const navigate = useNavigate();

  useEffect(() => {
    logger.logPageView('Login Screen');
  }, []);

  const handleLogin = async (e) => {
    e.preventDefault();
    await logger.logButtonClick('Login Submit', 'Login Screen', { email });
    try {
      const response = await authAPI.login({ email, password });
      localStorage.setItem('token', response.data.token);
      localStorage.setItem('userId', response.data.userId);
      localStorage.setItem('userEmail', response.data.email);
      await logger.logAction('Login Success', 'Login Screen', { userId: response.data.userId });
      navigate('/home');
    } catch (err) {
      await logger.logError(err, 'Login Screen', { email });
      setError(err.response?.data?.message || 'Login failed');
    }
  };

  const handleSocialLogin = async (provider) => {
    await logger.logButtonClick(`${provider} Login`, 'Login Screen');
    alert(`${provider} login - Integrate Firebase here`);
  };

  return (
    <div className="bg-gradient-to-br from-slate-900 via-blue-950 to-slate-900 font-display text-slate-100 min-h-screen flex flex-col">
      <div className="flex-grow flex items-center justify-center p-6 relative overflow-hidden">
        <div className="absolute top-10 left-10 text-blue-500/10 scale-150">
          <span className="material-symbols-outlined text-8xl">cloud</span>
        </div>
        <div className="absolute bottom-20 right-10 text-blue-500/10 scale-125">
          <span className="material-symbols-outlined text-7xl">auto_stories</span>
        </div>
        <div className="absolute top-1/4 right-20 text-blue-500/5 -rotate-12">
          <span className="material-symbols-outlined text-9xl">edit</span>
        </div>
        <div className="absolute bottom-10 left-20 text-blue-500/10 rotate-12">
          <span className="material-symbols-outlined text-6xl">school</span>
        </div>
        
        <div className="max-w-[480px] w-full glossy-card rounded-2xl shadow-2xl shadow-blue-500/20 p-8 md:p-12 z-10">
          <div className="flex flex-col items-center gap-4 mb-8">
            <img src="/logo.jpeg" alt="Conceptify" className="h-20 w-auto rounded-xl shadow-lg shadow-blue-500/30" />
            <p className="text-slate-300 text-center font-medium">Adventure awaits! Ready to learn and play?</p>
          </div>

          {error && <div className="mb-4 p-3 bg-red-900/50 text-red-200 rounded-lg border border-red-700/50 backdrop-blur-sm">{error}</div>}

          <div className="flex flex-col gap-4">
            <button onClick={() => { logger.logButtonClick('Gmail Login', 'Login Screen'); handleSocialLogin('Gmail'); }} className="flex items-center justify-center gap-3 w-full h-14 px-6 rounded-xl bg-slate-800/50 border-2 border-blue-500/30 hover:border-blue-400 hover:bg-slate-800/70 transition-all backdrop-blur-sm">
              <span className="material-symbols-outlined text-red-500">mail</span>
              <span className="text-slate-200 font-bold">Login with Gmail</span>
            </button>
            
            <button onClick={() => { logger.logButtonClick('Facebook Login', 'Login Screen'); handleSocialLogin('Facebook'); }} className="flex items-center justify-center gap-3 w-full h-14 px-6 rounded-xl bg-slate-800/50 border-2 border-blue-500/30 hover:border-blue-400 hover:bg-slate-800/70 transition-all backdrop-blur-sm">
              <span className="material-symbols-outlined text-blue-500">social_leaderboard</span>
              <span className="text-slate-200 font-bold">Login with Facebook</span>
            </button>
            
            <button onClick={() => { logger.logButtonClick('Email Login', 'Login Screen'); navigate('/login-email'); }} className="flex items-center justify-center gap-3 w-full h-14 px-6 rounded-xl bg-gradient-to-r from-blue-600 to-blue-500 text-white shadow-lg shadow-blue-500/30 hover:shadow-blue-500/50 hover:scale-[1.02] transition-all">
              <span className="material-symbols-outlined">account_circle</span>
              <span className="font-bold">Login with Email / Mobile</span>
            </button>
          </div>

          <div className="relative my-8 flex items-center">
            <div className="flex-grow border-t border-blue-500/20"></div>
            <span className="px-4 text-xs font-bold text-blue-400/70 uppercase tracking-widest">OR</span>
            <div className="flex-grow border-t border-blue-500/20"></div>
          </div>

          <div className="flex flex-col items-center">
            <button onClick={() => { logger.logButtonClick('Create Account', 'Login Screen'); navigate('/register'); }} className="text-blue-400 font-bold hover:text-blue-300 hover:underline decoration-2 underline-offset-4 text-lg transition-colors">
              Create New Account
            </button>
          </div>
        </div>
      </div>

      <footer className="w-full py-8 px-6">
        <div className="max-w-[960px] mx-auto flex flex-col items-center gap-4">
          <div className="flex gap-6 text-sm font-medium text-slate-400">
            <a className="hover:text-blue-400 transition-colors" href="#">About</a>
            <span className="text-slate-700">|</span>
            <a className="hover:text-blue-400 transition-colors" href="#">Privacy</a>
            <span className="text-slate-700">|</span>
            <a className="hover:text-blue-400 transition-colors" href="#">Terms</a>
          </div>
          <p className="text-xs text-slate-600">© 2024 Conceptify Learning Platforms Inc.</p>
        </div>
      </footer>
    </div>
  );
}

export default LoginScreen;
