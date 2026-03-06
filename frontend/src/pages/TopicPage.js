import React, { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { topicAPI } from '../services/api';

function TopicPage() {
  const { id } = useParams();
  const [topic, setTopic] = useState(null);
  const [forumPosts, setForumPosts] = useState([]);
  const navigate = useNavigate();

  useEffect(() => {
    loadTopic();
    loadForumPosts();
  }, [id]);

  const loadTopic = async () => {
    try {
      const response = await topicAPI.getDetails(id);
      setTopic(response.data);
    } catch (err) {
      console.error('Failed to load topic', err);
    }
  };

  const loadForumPosts = async () => {
    try {
      const response = await topicAPI.getForumPosts(id, 3);
      setForumPosts(response.data);
    } catch (err) {
      console.error('Failed to load forum posts', err);
    }
  };

  if (!topic) return <div className="p-8">Loading...</div>;

  return (
    <div className="min-h-screen bg-background-light p-6">
      <div className="max-w-3xl mx-auto bg-white rounded-2xl shadow-xl p-8">
        <div className="flex items-center justify-between mb-6">
          <h1 className="text-3xl font-bold text-slate-900">{topic.topicName}</h1>
          <button onClick={() => navigate('/home')} className="text-slate-500 hover:text-slate-700">
            <span className="material-symbols-outlined">close</span>
          </button>
        </div>

        <div className="space-y-6">
          <div>
            <h3 className="text-lg font-bold text-slate-700 mb-2">Definition:</h3>
            <p className="text-slate-600">{topic.definition}</p>
          </div>

          <div>
            <h3 className="text-lg font-bold text-slate-700 mb-2">Explanation:</h3>
            <p className="text-slate-600">{topic.explanation}</p>
          </div>

          <div>
            <h3 className="text-lg font-bold text-slate-700 mb-2">Extended Understanding:</h3>
            <p className="text-slate-600">{topic.extendedUnderstanding}</p>
          </div>

          <div className="space-y-3 pt-6">
            <button onClick={() => navigate(`/chapter/${topic.chapterId}`)} className="w-full flex items-center justify-center gap-3 bg-primary text-white py-4 rounded-xl font-bold hover:brightness-110">
              <span className="material-symbols-outlined">auto_stories</span>
              Open Chapter
            </button>

            <button onClick={() => navigate(`/quiz/chapter/${topic.chapterId}`)} className="w-full flex items-center justify-center gap-3 bg-blue-500 text-white py-4 rounded-xl font-bold hover:brightness-110">
              <span className="material-symbols-outlined">quiz</span>
              Start Quiz
            </button>

            <button onClick={() => navigate(`/flashcards/${id}`)} className="w-full flex items-center justify-center gap-3 bg-green-500 text-white py-4 rounded-xl font-bold hover:brightness-110">
              <span className="material-symbols-outlined">style</span>
              Practice Flashcards
            </button>
          </div>

          {forumPosts.length > 0 && (
            <div className="pt-6 border-t">
              <h3 className="text-lg font-bold mb-4">Forum Discussions ({forumPosts.length})</h3>
              <div className="space-y-3">
                {forumPosts.map(post => (
                  <div key={post.postId} className="p-3 bg-slate-50 rounded-lg">
                    <h4 className="font-semibold text-sm">{post.title}</h4>
                    <p className="text-xs text-slate-500">by {post.userName}</p>
                  </div>
                ))}
              </div>
              <button onClick={() => navigate(`/forum/${id}`)} className="mt-4 text-primary font-semibold hover:underline">
                Go to Full Forum
              </button>
            </div>
          )}
        </div>
      </div>
    </div>
  );
}

export default TopicPage;
