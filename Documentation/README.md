# Conceptify 🎓

**Multi-Syllabus Educational Platform for Indian Students**

A comprehensive learning platform supporting CBSE, ICSE, IB, and State Board syllabuses for classes 5-10.

## 🌟 Features

- **Multi-Board Support**: CBSE, ICSE, IB, State Boards
- **Smart Search**: GPT-like search across all topics
- **Interactive Learning**: Flashcards, Quizzes, Video lessons
- **Community Forum**: Student discussions and peer learning
- **Progress Tracking**: Monitor learning journey
- **Social Login**: Google, Facebook, Email authentication

## 🏗️ Architecture

```
Frontend (React)
    ↓
Backend API (C# Microservices)
    ↓
PostgreSQL Database
```

## 📁 Project Structure

```
Conceptify/
├── frontend/              # React application
├── backend/               # C# .NET microservices
├── databases/             # PostgreSQL scripts
│   ├── 01_schema.sql
│   ├── 02_seed_data.sql
│   └── README.md
├── deployment/            # Deployment guides
├── Wireframes/            # UI wireframes
├── Icons/                 # Brand assets
└── render.yaml           # Render.com config
```

## 🚀 Quick Start

### Prerequisites
- Node.js 18+
- .NET 7.0+
- PostgreSQL 14+
- Git

### Local Development

1. **Clone Repository**
```bash
git clone https://github.com/sujithbairi2016/Conceptify.git
cd Conceptify
```

2. **Setup Database**
```bash
createdb conceptify_db
psql -d conceptify_db -f databases/01_schema.sql
psql -d conceptify_db -f databases/02_seed_data.sql
```

3. **Run Backend**
```bash
cd backend
dotnet restore
dotnet run
```

4. **Run Frontend**
```bash
cd frontend
npm install
npm start
```

## 🌐 Deployment

See [RENDER_DEPLOYMENT.md](deployment/RENDER_DEPLOYMENT.md) for complete deployment guide.

**Live URLs:**
- Frontend: https://conceptify.onrender.com
- API: https://conceptify-api.onrender.com

## 📚 Database Schema

### Hierarchy
```
Syllabus Boards (CBSE, ICSE, IB, State)
  └── Classes (5-10)
      └── Subjects (Math, Science, etc.)
          └── Chapters
              └── Topics
```

### Key Features
- Full-text search on topics
- User progress tracking
- Quiz and flashcard management
- Forum discussions
- Learning analytics

## 🎨 Design System

**Color Palette:**
- Primary: #4299f0 (Blue)
- Background Light: #f6f7f8
- Flashcards: #ffedeb (Red tint)
- Quiz: #e8f5ff (Blue tint)
- Forum: #f0fff4 (Green tint)
- Classes: #fff9db (Yellow tint)

**Typography:**
- Font Family: Lexend (300-900 weights)
- Icons: Material Symbols Outlined

## 🔐 Authentication

Firebase Authentication with:
- Google Sign-In
- Facebook Sign-In
- Email/Password

## 📱 Pages

- `/login` - Login screen
- `/register` - Profile creation
- `/home` - Main dashboard with search
- `/topic/:id` - Topic details
- `/flashcards` - Flashcard practice
- `/quiz` - Quiz section
- `/forum` - Community discussions
- `/classes` - Video lessons
- `/profile` - User profile
- `/progress` - Learning progress

## 🛠️ Tech Stack

**Frontend:**
- React 18
- React Router
- Axios
- Firebase Auth
- Tailwind CSS

**Backend:**
- C# .NET 7
- ASP.NET Core Web API
- Entity Framework Core
- JWT Authentication

**Database:**
- PostgreSQL 14
- Full-text search

**Hosting:**
- Render.com (Free tier)

## 📊 Current Status

✅ Database schema created (syllabus hierarchy)
✅ Seed data for CBSE Class 6 Science (Water chapter)
✅ Deployment configuration (Render.com)
✅ UI/UX wireframes (HTML/Tailwind)
✅ Design system documentation
✅ GitHub setup scripts
⏳ Backend API development (C# .NET)
⏳ Frontend development (React)
⏳ Firebase authentication integration

## 🤝 Contributing

1. Fork the repository
2. Create feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit changes (`git commit -m 'Add AmazingFeature'`)
4. Push to branch (`git push origin feature/AmazingFeature`)
5. Open Pull Request

## 📄 License

This project is licensed under the MIT License.

## 👤 Author

**Sujith Bairi**
- GitHub: [@sujithbairi2016](https://github.com/sujithbairi2016)

## 🙏 Acknowledgments

- CBSE for syllabus content
- Firebase for authentication
- Render.com for hosting
