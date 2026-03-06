import axios from 'axios';

const API_URL = process.env.REACT_APP_API_URL || 'http://localhost:5000/api';

const api = axios.create({
  baseURL: API_URL,
  headers: {
    'Content-Type': 'application/json'
  }
});

// Add token to requests
api.interceptors.request.use((config) => {
  const token = localStorage.getItem('token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

// Auth API
export const authAPI = {
  register: (data) => api.post('/auth/register', data),
  login: (data) => api.post('/auth/login', data),
  socialLogin: (data) => api.post('/auth/social-login', data)
};

// User API
export const userAPI = {
  getProfile: () => api.get('/user/profile'),
  updateProfile: (data) => api.put('/user/profile', data),
  uploadImage: (formData) => api.post('/user/profile/image', formData, {
    headers: { 'Content-Type': 'multipart/form-data' }
  })
};

// Topic API
export const topicAPI = {
  search: (query, limit = 10) => api.get(`/topic/search?query=${query}&limit=${limit}`),
  getDetails: (id) => api.get(`/topic/${id}`),
  getFlashcards: (id) => api.get(`/topic/${id}/flashcards`),
  getForumPosts: (id, limit = 10) => api.get(`/topic/${id}/forum?limit=${limit}`)
};

// Quiz API
export const quizAPI = {
  getQuiz: (chapterId) => api.get(`/quiz/chapter/${chapterId}`),
  getQuestions: (quizId) => api.get(`/quiz/${quizId}/questions`),
  submit: (data) => api.post('/quiz/submit', data)
};

// Syllabus API
export const syllabusAPI = {
  getBoards: () => api.get('/syllabus/boards'),
  getClasses: (boardId) => api.get(`/syllabus/boards/${boardId}/classes`),
  getSubjects: (classId) => api.get(`/syllabus/classes/${classId}/subjects`),
  getChapters: (subjectId) => api.get(`/syllabus/subjects/${subjectId}/chapters`)
};

export default api;
