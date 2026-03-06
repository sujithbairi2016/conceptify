import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { userAPI, syllabusAPI } from '../services/api';

function CreateProfile() {
  const [formData, setFormData] = useState({
    fullName: '',
    classId: '',
    schoolName: '',
    city: '',
    mobile: '',
    parentEmail: '',
    parentMobile: ''
  });
  const [classes, setClasses] = useState([]);
  const [profileImage, setProfileImage] = useState(null);
  const [imagePreview, setImagePreview] = useState(null);
  const navigate = useNavigate();

  useEffect(() => {
    loadClasses();
  }, []);

  const loadClasses = async () => {
    try {
      console.log('Loading boards...');
      const boards = await syllabusAPI.getBoards();
      console.log('Boards response:', boards);
      console.log('Boards data:', boards.data);
      
      const cbseBoard = boards.data.find(b => b.boardCode === 'CBSE');
      console.log('CBSE Board:', cbseBoard);
      
      if (cbseBoard) {
        console.log('Loading classes for board ID:', cbseBoard.boardId);
        const response = await syllabusAPI.getClasses(cbseBoard.boardId);
        console.log('Classes response:', response);
        console.log('Classes data:', response.data);
        setClasses(response.data);
      } else {
        console.log('CBSE board not found in boards list');
      }
    } catch (err) {
      console.error('Failed to load classes', err);
      console.error('Error details:', err.response?.data);
    }
  };

  const handleImageChange = (e) => {
    const file = e.target.files[0];
    if (file) {
      setProfileImage(file);
      setImagePreview(URL.createObjectURL(file));
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      await userAPI.updateProfile(formData);
      
      if (profileImage) {
        const imageFormData = new FormData();
        imageFormData.append('image', profileImage);
        await userAPI.uploadImage(imageFormData);
      }
      
      navigate('/home');
    } catch (err) {
      console.error('Profile update error:', err);
      alert('Profile update failed: ' + (err.response?.data?.message || err.message));
    }
  };

  return (
    <div className="bg-gradient-to-br from-slate-900 via-blue-950 to-slate-900 min-h-screen">
      <header className="sticky top-0 z-50 flex items-center justify-between border-b border-blue-500/20 glass-effect px-6 py-3 md:px-12">
        <div className="flex items-center gap-3">
          <img src="/logo.jpeg" alt="Conceptify" className="h-10 w-auto rounded-lg shadow-lg shadow-blue-500/30" />
        </div>
        <div className="text-right">
          <p className="text-xs font-medium text-blue-400/70 uppercase">Step 1 of 2</p>
          <p className="text-sm font-bold text-blue-400">Profile Setup</p>
        </div>
      </header>

      <main className="flex-1 flex justify-center py-8 lg:py-12 px-4">
        <div className="max-w-[800px] w-full glossy-card rounded-2xl shadow-2xl shadow-blue-500/20 p-6 lg:p-10">
          <div className="mb-10">
            <h1 className="text-3xl lg:text-4xl font-black mb-2 text-slate-100">Create Your Profile</h1>
            <p className="text-slate-300 text-lg">Let's get your learning journey started! Tell us a bit about yourself.</p>
          </div>

          <form onSubmit={handleSubmit} className="space-y-8">
            <div className="flex flex-col items-center justify-center p-6 bg-blue-500/10 rounded-xl border-2 border-dashed border-blue-500/30 backdrop-blur-sm">
              <div className="relative group">
                <div className="bg-slate-700/50 rounded-full w-32 h-32 flex items-center justify-center overflow-hidden border-4 border-blue-500/30 shadow-lg shadow-blue-500/20">
                  {imagePreview ? (
                    <img src={imagePreview} alt="Profile" className="w-full h-full object-cover" />
                  ) : (
                    <span className="material-symbols-outlined text-6xl text-blue-400/50">person</span>
                  )}
                </div>
                <label className="absolute bottom-0 right-0 bg-gradient-to-r from-blue-600 to-blue-500 text-white p-2 rounded-full shadow-lg shadow-blue-500/30 hover:scale-110 cursor-pointer transition-transform">
                  <span className="material-symbols-outlined text-sm">edit</span>
                  <input type="file" accept="image/*" onChange={handleImageChange} className="hidden" />
                </label>
              </div>
              <p className="text-slate-100 font-bold text-lg mt-4">Profile Picture</p>
              <p className="text-slate-400 text-sm">Pick a fun photo for your profile</p>
            </div>

            <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
              <div className="space-y-2">
                <label className="text-slate-300 text-sm font-bold ml-1">Full Name</label>
                <div className="relative">
                  <span className="material-symbols-outlined absolute left-4 top-1/2 -translate-y-1/2 text-blue-400/50">person</span>
                  <input
                    type="text"
                    value={formData.fullName}
                    onChange={(e) => setFormData({...formData, fullName: e.target.value})}
                    className="w-full pl-12 pr-4 py-4 rounded-xl border border-blue-500/30 bg-slate-800/50 focus:border-blue-400 focus:ring-2 focus:ring-blue-500/20 text-slate-100 backdrop-blur-sm transition-all"
                    placeholder="Enter your full name"
                    required
                  />
                </div>
              </div>

              <div className="space-y-2">
                <label className="text-slate-300 text-sm font-bold ml-1">Class</label>
                <div className="relative">
                  <span className="material-symbols-outlined absolute left-4 top-1/2 -translate-y-1/2 text-blue-400/50">grade</span>
                  <select
                    value={formData.classId}
                    onChange={(e) => setFormData({...formData, classId: e.target.value})}
                    className="w-full pl-12 pr-4 py-4 rounded-xl border border-blue-500/30 bg-slate-800/50 focus:border-blue-400 focus:ring-2 focus:ring-blue-500/20 text-slate-100 backdrop-blur-sm transition-all"
                    required
                  >
                    <option value="">Select your class (5-10)</option>
                    {classes.map(cls => (
                      <option key={cls.classId} value={cls.classId}>{cls.className}</option>
                    ))}
                  </select>
                </div>
              </div>

              <div className="space-y-2">
                <label className="text-slate-300 text-sm font-bold ml-1">School Name <span className="text-xs text-slate-500">(Optional)</span></label>
                <div className="relative">
                  <span className="material-symbols-outlined absolute left-4 top-1/2 -translate-y-1/2 text-blue-400/50">apartment</span>
                  <input
                    type="text"
                    value={formData.schoolName}
                    onChange={(e) => setFormData({...formData, schoolName: e.target.value})}
                    className="w-full pl-12 pr-4 py-4 rounded-xl border border-blue-500/30 bg-slate-800/50 focus:border-blue-400 focus:ring-2 focus:ring-blue-500/20 text-slate-100 backdrop-blur-sm transition-all"
                    placeholder="Enter your school name"
                  />
                </div>
              </div>

              <div className="space-y-2">
                <label className="text-slate-300 text-sm font-bold ml-1">City</label>
                <div className="relative">
                  <span className="material-symbols-outlined absolute left-4 top-1/2 -translate-y-1/2 text-blue-400/50">location_on</span>
                  <input
                    type="text"
                    value={formData.city}
                    onChange={(e) => setFormData({...formData, city: e.target.value})}
                    className="w-full pl-12 pr-4 py-4 rounded-xl border border-blue-500/30 bg-slate-800/50 focus:border-blue-400 focus:ring-2 focus:ring-blue-500/20 text-slate-100 backdrop-blur-sm transition-all"
                    placeholder="Your current city"
                    required
                  />
                </div>
              </div>

              <div className="md:col-span-2 space-y-2">
                <label className="text-slate-300 text-sm font-bold ml-1">Parent Email / Mobile <span className="text-xs text-slate-500">(Optional)</span></label>
                <div className="relative">
                  <span className="material-symbols-outlined absolute left-4 top-1/2 -translate-y-1/2 text-blue-400/50">family_restroom</span>
                  <input
                    type="text"
                    value={formData.parentEmail}
                    onChange={(e) => setFormData({...formData, parentEmail: e.target.value})}
                    className="w-full pl-12 pr-4 py-4 rounded-xl border border-blue-500/30 bg-slate-800/50 focus:border-blue-400 focus:ring-2 focus:ring-blue-500/20 text-slate-100 backdrop-blur-sm transition-all"
                    placeholder="Parent's email address or mobile number"
                  />
                </div>
                <p className="text-xs text-slate-500 mt-1 ml-1 flex items-center gap-1">
                  <span className="material-symbols-outlined text-sm">info</span>
                  This helps your parents track your awesome progress!
                </p>
              </div>
            </div>

            <div className="pt-6 border-t border-blue-500/20 flex flex-col sm:flex-row items-center justify-between gap-4">
              <button type="button" onClick={() => navigate('/')} className="text-slate-400 hover:text-blue-400 font-bold transition-colors">
                Back to Login
              </button>
              <button type="submit" className="w-full sm:w-auto bg-gradient-to-r from-blue-600 to-blue-500 hover:from-blue-500 hover:to-blue-600 text-white font-black text-lg px-12 py-4 rounded-xl shadow-lg shadow-blue-500/30 hover:shadow-blue-500/50 hover:scale-[1.02] flex items-center justify-center gap-2 transition-all">
                Save & Continue
                <span className="material-symbols-outlined">arrow_forward</span>
              </button>
            </div>
          </form>
        </div>
      </main>
    </div>
  );
}

export default CreateProfile;
