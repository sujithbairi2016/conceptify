import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { topicAPI } from '../services/api';
import logger from '../services/logger';

function HomePage() {
  const [searchQuery, setSearchQuery] = useState('');
  const [searchResults, setSearchResults] = useState([]);
  const navigate = useNavigate();

  useEffect(() => {
    logger.logPageView('Home Page');
  }, []);

  const handleSearch = async (e) => {
    e.preventDefault();
    if (!searchQuery.trim()) return;
    
    await logger.logSearch(searchQuery, 0);
    try {
      const response = await topicAPI.search(searchQuery);
      setSearchResults(response.data);
      await logger.logSearch(searchQuery, response.data.length);
    } catch (err) {
      await logger.logError(err, 'Home Page', { query: searchQuery });
      console.error('Search failed', err);
    }
  };

  const handleLogout = () => {
    logger.logButtonClick('Logout', 'Home Page');
    localStorage.removeItem('token');
    localStorage.removeItem('userId');
    localStorage.removeItem('userEmail');
    navigate('/');
  };

  return (
    <div className="bg-slate-900 min-h-screen text-slate-100">
      <header className="sticky top-0 z-50 flex items-center justify-between border-b border-slate-700 bg-slate-800/95 backdrop-blur-md px-6 py-3 md:px-12">
        <div className="flex items-center gap-4">
          <img src="/logo.jpeg" alt="Conceptify" className="h-10 w-auto rounded-lg" />
        </div>
        <div className="flex items-center gap-4">
          <div className="hidden md:flex items-center gap-2 bg-primary/20 px-4 py-1.5 rounded-full">
            <span className="material-symbols-outlined text-primary text-sm">stars</span>
            <span className="text-sm font-semibold text-primary">2,450 XP</span>
          </div>
          <button className="flex h-10 w-10 items-center justify-center rounded-full bg-slate-700 hover:bg-slate-600">
            <span className="material-symbols-outlined text-slate-300">notifications</span>
          </button>
          <button className="flex h-10 w-10 items-center justify-center rounded-full bg-slate-700 hover:bg-slate-600">
            <span className="material-symbols-outlined text-slate-300">settings</span>
          </button>
          <div className="h-10 w-10 overflow-hidden rounded-full border-2 border-primary bg-slate-700">
            <span className="material-symbols-outlined text-3xl text-slate-300">person</span>
          </div>
        </div>
      </header>

      <main className="mx-auto flex w-full max-w-[1440px] flex-1 gap-6 p-6">
        <aside className="hidden lg:flex w-64 flex-col gap-6">
          <div className="flex flex-col gap-2 rounded-xl bg-slate-800 p-4 shadow-sm border border-slate-700">
            <div className="mb-4">
              <p className="text-xs font-bold uppercase tracking-wider text-slate-500">Learning Hub</p>
            </div>
            <nav className="flex flex-col gap-1">
              <a className="flex items-center gap-3 rounded-lg bg-primary/20 px-3 py-2.5 text-primary" href="#">
                <span className="material-symbols-outlined">person</span>
                <span className="font-medium">My Profile</span>
              </a>
              <a className="flex items-center gap-3 rounded-lg px-3 py-2.5 text-slate-400 hover:bg-slate-700" href="#">
                <span className="material-symbols-outlined">emoji_events</span>
                <span className="font-medium">My Score</span>
              </a>
              <a className="flex items-center gap-3 rounded-lg px-3 py-2.5 text-slate-400 hover:bg-slate-700" href="#">
                <span className="material-symbols-outlined">monitoring</span>
                <span className="font-medium">My Progress</span>
              </a>
              <div className="my-4 h-px bg-slate-700"></div>
              <button onClick={handleLogout} className="flex items-center gap-3 rounded-lg px-3 py-2.5 text-red-400 hover:bg-red-950/20">
                <span className="material-symbols-outlined">logout</span>
                <span className="font-medium">Logout</span>
              </button>
            </nav>
          </div>
        </aside>

        <div className="flex flex-1 flex-col gap-8">
          <section className="flex flex-col items-center gap-4">
            <div className="w-full max-w-2xl">
              <form onSubmit={handleSearch} className="relative flex w-full items-center">
                <div className="absolute left-4 text-primary">
                  <span className="material-symbols-outlined">search</span>
                </div>
                <input
                  value={searchQuery}
                  onChange={(e) => setSearchQuery(e.target.value)}
                  className="h-14 w-full rounded-2xl border-none bg-slate-800 pl-12 pr-6 text-lg shadow-lg ring-1 ring-slate-700 focus:ring-2 focus:ring-primary text-slate-100 placeholder:text-slate-500"
                  placeholder="Search any topic... like precipitation, fractions, Mughal empire..."
                  type="text"
                />
              </form>
            </div>
            
            {searchResults.length > 0 && (
              <div className="w-full max-w-2xl bg-slate-800 rounded-xl shadow-lg p-4 border border-slate-700">
                {searchResults.map(topic => (
                  <div key={topic.topicId} onClick={() => navigate(`/topic/${topic.topicId}`)} className="p-3 hover:bg-slate-700 rounded-lg cursor-pointer">
                    <h3 className="font-bold text-slate-100">{topic.topicName}</h3>
                    <p className="text-sm text-slate-400">{topic.chapterName} • {topic.subjectName}</p>
                  </div>
                ))}
              </div>
            )}
          </section>

          <section className="grid grid-cols-2 md:grid-cols-4 gap-4">
            <div onClick={() => { logger.logButtonClick('Flashcards Tile', 'Home Page'); navigate('/flashcards'); }} className="group cursor-pointer rounded-2xl bg-red-900/30 p-5 shadow-sm hover:-translate-y-1 hover:shadow-md border border-red-800/50">
              <div className="mb-3 flex h-12 w-12 items-center justify-center rounded-xl bg-red-500 text-white group-hover:scale-110">
                <span className="material-symbols-outlined text-2xl">style</span>
              </div>
              <h3 className="text-lg font-bold text-red-200">Flashcards</h3>
              <p className="text-sm text-red-300/70">Fast & fun recall</p>
            </div>

            <div onClick={() => { logger.logButtonClick('Quiz Tile', 'Home Page'); navigate('/quiz'); }} className="group cursor-pointer rounded-2xl bg-blue-900/30 p-5 shadow-sm hover:-translate-y-1 hover:shadow-md border border-blue-800/50">
              <div className="mb-3 flex h-12 w-12 items-center justify-center rounded-xl bg-primary text-white group-hover:scale-110">
                <span className="material-symbols-outlined text-2xl">quiz</span>
              </div>
              <h3 className="text-lg font-bold text-blue-200">Quiz</h3>
              <p className="text-sm text-blue-300/70">Challenge yourself</p>
            </div>

            <div onClick={() => { logger.logButtonClick('Forum Tile', 'Home Page'); navigate('/forum'); }} className="group cursor-pointer rounded-2xl bg-green-900/30 p-5 shadow-sm hover:-translate-y-1 hover:shadow-md border border-green-800/50">
              <div className="mb-3 flex h-12 w-12 items-center justify-center rounded-xl bg-green-500 text-white group-hover:scale-110">
                <span className="material-symbols-outlined text-2xl">forum</span>
              </div>
              <h3 className="text-lg font-bold text-green-200">Forum</h3>
              <p className="text-sm text-green-300/70">Ask & Answer</p>
            </div>

            <div onClick={() => { logger.logButtonClick('Classes Tile', 'Home Page'); navigate('/classes'); }} className="group cursor-pointer rounded-2xl bg-yellow-900/30 p-5 shadow-sm hover:-translate-y-1 hover:shadow-md border border-yellow-800/50">
              <div className="mb-3 flex h-12 w-12 items-center justify-center rounded-xl bg-yellow-500 text-white group-hover:scale-110">
                <span className="material-symbols-outlined text-2xl">video_camera_front</span>
              </div>
              <h3 className="text-lg font-bold text-yellow-200">Classes</h3>
              <p className="text-sm text-yellow-300/70">Live learning</p>
            </div>
          </section>

          <section>
            <div className="mb-4 flex items-center justify-between">
              <h2 className="text-2xl font-bold text-slate-100">Continue Learning</h2>
              <button className="text-primary text-sm font-semibold hover:underline">View all</button>
            </div>
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div className="flex items-center gap-4 rounded-2xl bg-slate-800 p-4 shadow-sm border border-slate-700">
                <div className="h-20 w-24 overflow-hidden rounded-xl bg-blue-900/50 flex items-center justify-center">
                  <span className="material-symbols-outlined text-4xl text-blue-400">water_drop</span>
                </div>
                <div className="flex-1">
                  <h4 className="font-bold text-slate-100">Water Cycle</h4>
                  <div className="mt-2 h-2 w-full rounded-full bg-slate-700">
                    <div className="h-2 w-3/4 rounded-full bg-primary"></div>
                  </div>
                  <p className="mt-1 text-xs text-slate-400">75% Complete • 1 topic left</p>
                </div>
              </div>
            </div>
          </section>
        </div>
      </main>
    </div>
  );
}

export default HomePage;
