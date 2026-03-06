import React from 'react';
import { BrowserRouter as Router, Routes, Route, Navigate } from 'react-router-dom';
import LoginScreen from './pages/LoginScreen';
import LoginEmail from './pages/LoginEmail';
import Register from './pages/Register';
import CreateProfile from './pages/CreateProfile';
import HomePage from './pages/HomePage';
import TopicPage from './pages/TopicPage';

function App() {
  const isAuthenticated = () => {
    return localStorage.getItem('token') !== null;
  };

  const PrivateRoute = ({ children }) => {
    return isAuthenticated() ? children : <Navigate to="/" />;
  };

  return (
    <Router>
      <Routes>
        <Route path="/" element={<LoginScreen />} />
        <Route path="/login-email" element={<LoginEmail />} />
        <Route path="/register" element={<Register />} />
        <Route path="/create-profile" element={<PrivateRoute><CreateProfile /></PrivateRoute>} />
        <Route path="/home" element={<PrivateRoute><HomePage /></PrivateRoute>} />
        <Route path="/topic/:id" element={<PrivateRoute><TopicPage /></PrivateRoute>} />
      </Routes>
    </Router>
  );
}

export default App;
