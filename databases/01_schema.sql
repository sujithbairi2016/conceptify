-- Conceptify Database Schema
-- PostgreSQL Database for Multi-Syllabus Educational Platform

-- ============================================
-- 1. SYLLABUS HIERARCHY
-- ============================================

CREATE TABLE syllabus_boards (
    board_id SERIAL PRIMARY KEY,
    board_code VARCHAR(20) UNIQUE NOT NULL,
    board_name VARCHAR(100) NOT NULL,
    country VARCHAR(50) DEFAULT 'India',
    description TEXT,
    is_active BOOLEAN DEFAULT true,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE classes (
    class_id SERIAL PRIMARY KEY,
    board_id INT REFERENCES syllabus_boards(board_id),
    class_number INT NOT NULL,
    class_name VARCHAR(50) NOT NULL,
    description TEXT,
    is_active BOOLEAN DEFAULT true,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE subjects (
    subject_id SERIAL PRIMARY KEY,
    class_id INT REFERENCES classes(class_id),
    subject_code VARCHAR(20) NOT NULL,
    subject_name VARCHAR(100) NOT NULL,
    description TEXT,
    icon_url VARCHAR(255),
    is_active BOOLEAN DEFAULT true,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE chapters (
    chapter_id SERIAL PRIMARY KEY,
    subject_id INT REFERENCES subjects(subject_id),
    chapter_number INT NOT NULL,
    chapter_name VARCHAR(200) NOT NULL,
    description TEXT,
    estimated_hours DECIMAL(4,2),
    is_active BOOLEAN DEFAULT true,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE topics (
    topic_id SERIAL PRIMARY KEY,
    chapter_id INT REFERENCES chapters(chapter_id),
    topic_name VARCHAR(200) NOT NULL,
    topic_order INT,
    definition TEXT,
    explanation TEXT,
    extended_understanding TEXT,
    keywords TEXT[],
    difficulty_level VARCHAR(20) CHECK (difficulty_level IN ('Easy', 'Medium', 'Hard')),
    is_active BOOLEAN DEFAULT true,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- ============================================
-- 2. USER MANAGEMENT
-- ============================================

CREATE TABLE users (
    user_id SERIAL PRIMARY KEY,
    firebase_uid VARCHAR(128) UNIQUE,
    full_name VARCHAR(100) NOT NULL,
    email VARCHAR(100) UNIQUE,
    mobile VARCHAR(15),
    class_id INT REFERENCES classes(class_id),
    school_name VARCHAR(200),
    city VARCHAR(100),
    photo_url VARCHAR(255),
    parent_email VARCHAR(100),
    parent_mobile VARCHAR(15),
    auth_provider VARCHAR(20) CHECK (auth_provider IN ('Google', 'Facebook', 'Email')),
    is_active BOOLEAN DEFAULT true,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    last_login TIMESTAMP
);

-- ============================================
-- 3. LEARNING CONTENT
-- ============================================

CREATE TABLE flashcards (
    flashcard_id SERIAL PRIMARY KEY,
    topic_id INT REFERENCES topics(topic_id),
    question TEXT NOT NULL,
    answer TEXT NOT NULL,
    hint TEXT,
    difficulty_level VARCHAR(20),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE quizzes (
    quiz_id SERIAL PRIMARY KEY,
    chapter_id INT REFERENCES chapters(chapter_id),
    quiz_name VARCHAR(200) NOT NULL,
    quiz_type VARCHAR(50) CHECK (quiz_type IN ('Chapter-wise', 'Past-Year', 'Challenge')),
    duration_minutes INT,
    total_marks INT,
    passing_marks INT,
    is_active BOOLEAN DEFAULT true,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE quiz_questions (
    question_id SERIAL PRIMARY KEY,
    quiz_id INT REFERENCES quizzes(quiz_id),
    topic_id INT REFERENCES topics(topic_id),
    question_text TEXT NOT NULL,
    question_type VARCHAR(20) CHECK (question_type IN ('MCQ', 'True/False', 'Fill-in-blank')),
    option_a TEXT,
    option_b TEXT,
    option_c TEXT,
    option_d TEXT,
    correct_answer VARCHAR(10) NOT NULL,
    explanation TEXT,
    marks INT DEFAULT 1,
    difficulty_level VARCHAR(20),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE learning_resources (
    resource_id SERIAL PRIMARY KEY,
    topic_id INT REFERENCES topics(topic_id),
    resource_type VARCHAR(50) CHECK (resource_type IN ('Video', 'PDF', 'Animation', 'Article')),
    title VARCHAR(200) NOT NULL,
    url VARCHAR(500),
    description TEXT,
    duration_minutes INT,
    thumbnail_url VARCHAR(255),
    is_active BOOLEAN DEFAULT true,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- ============================================
-- 4. USER ACTIVITY & PROGRESS
-- ============================================

CREATE TABLE user_progress (
    progress_id SERIAL PRIMARY KEY,
    user_id INT REFERENCES users(user_id),
    topic_id INT REFERENCES topics(topic_id),
    status VARCHAR(20) CHECK (status IN ('Not Started', 'In Progress', 'Completed')),
    completion_percentage DECIMAL(5,2) DEFAULT 0,
    time_spent_minutes INT DEFAULT 0,
    last_accessed TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE user_quiz_attempts (
    attempt_id SERIAL PRIMARY KEY,
    user_id INT REFERENCES users(user_id),
    quiz_id INT REFERENCES quizzes(quiz_id),
    score INT,
    total_marks INT,
    percentage DECIMAL(5,2),
    time_taken_minutes INT,
    attempted_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE user_bookmarks (
    bookmark_id SERIAL PRIMARY KEY,
    user_id INT REFERENCES users(user_id),
    topic_id INT REFERENCES topics(topic_id),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UNIQUE(user_id, topic_id)
);

CREATE TABLE user_flashcard_progress (
    id SERIAL PRIMARY KEY,
    user_id INT REFERENCES users(user_id),
    flashcard_id INT REFERENCES flashcards(flashcard_id),
    is_learned BOOLEAN DEFAULT false,
    review_count INT DEFAULT 0,
    last_reviewed TIMESTAMP,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- ============================================
-- 5. FORUM & COMMUNITY
-- ============================================

CREATE TABLE forum_posts (
    post_id SERIAL PRIMARY KEY,
    topic_id INT REFERENCES topics(topic_id),
    user_id INT REFERENCES users(user_id),
    title VARCHAR(200) NOT NULL,
    content TEXT NOT NULL,
    image_url VARCHAR(255),
    is_verified BOOLEAN DEFAULT false,
    is_reported BOOLEAN DEFAULT false,
    likes_count INT DEFAULT 0,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE forum_comments (
    comment_id SERIAL PRIMARY KEY,
    post_id INT REFERENCES forum_posts(post_id),
    user_id INT REFERENCES users(user_id),
    content TEXT NOT NULL,
    likes_count INT DEFAULT 0,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- ============================================
-- 6. SEARCH & ANALYTICS
-- ============================================

CREATE TABLE search_logs (
    search_id SERIAL PRIMARY KEY,
    user_id INT REFERENCES users(user_id),
    search_query VARCHAR(500) NOT NULL,
    results_count INT,
    clicked_topic_id INT REFERENCES topics(topic_id),
    searched_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- ============================================
-- 7. INDEXES FOR PERFORMANCE
-- ============================================

CREATE INDEX idx_topics_keywords ON topics USING GIN(keywords);
CREATE INDEX idx_topics_chapter ON topics(chapter_id);
CREATE INDEX idx_chapters_subject ON chapters(subject_id);
CREATE INDEX idx_subjects_class ON subjects(class_id);
CREATE INDEX idx_classes_board ON classes(board_id);
CREATE INDEX idx_users_email ON users(email);
CREATE INDEX idx_users_firebase ON users(firebase_uid);
CREATE INDEX idx_user_progress_user ON user_progress(user_id);
CREATE INDEX idx_forum_posts_topic ON forum_posts(topic_id);
CREATE INDEX idx_search_logs_user ON search_logs(user_id);

-- Full-text search index
CREATE INDEX idx_topics_search ON topics USING GIN(to_tsvector('english', topic_name || ' ' || COALESCE(definition, '') || ' ' || COALESCE(explanation, '')));
