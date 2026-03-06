-- Stored Procedures for Conceptify

-- ============================================
-- 1. USER AUTHENTICATION PROCEDURES
-- ============================================

-- Register new user
CREATE OR REPLACE FUNCTION sp_register_user(
    p_email VARCHAR,
    p_password_hash VARCHAR,
    p_full_name VARCHAR,
    p_auth_provider VARCHAR,
    p_firebase_uid VARCHAR DEFAULT NULL,
    p_google_id VARCHAR DEFAULT NULL,
    p_facebook_id VARCHAR DEFAULT NULL
)
RETURNS TABLE(user_id INT, email VARCHAR, full_name VARCHAR, created_at TIMESTAMP) AS $$
BEGIN
    RETURN QUERY
    INSERT INTO users (email, password_hash, full_name, auth_provider, firebase_uid, google_id, facebook_id)
    VALUES (p_email, p_password_hash, p_full_name, p_auth_provider, p_firebase_uid, p_google_id, p_facebook_id)
    RETURNING users.user_id, users.email, users.full_name, users.created_at;
END;
$$ LANGUAGE plpgsql;

-- Login user
CREATE OR REPLACE FUNCTION sp_login_user(p_email VARCHAR)
RETURNS TABLE(
    user_id INT, email VARCHAR, password_hash VARCHAR, full_name VARCHAR, 
    auth_provider VARCHAR, is_active BOOLEAN, profile_image BYTEA
) AS $$
BEGIN
    UPDATE users SET last_login = CURRENT_TIMESTAMP WHERE users.email = p_email;
    
    RETURN QUERY
    SELECT u.user_id, u.email, u.password_hash, u.full_name, u.auth_provider, u.is_active, u.profile_image
    FROM users u
    WHERE u.email = p_email AND u.is_active = true;
END;
$$ LANGUAGE plpgsql;

-- Update user profile
CREATE OR REPLACE FUNCTION sp_update_profile(
    p_user_id INT,
    p_full_name VARCHAR,
    p_class_id INT,
    p_school_name VARCHAR,
    p_city VARCHAR,
    p_mobile VARCHAR,
    p_parent_email VARCHAR,
    p_parent_mobile VARCHAR
)
RETURNS BOOLEAN AS $$
BEGIN
    UPDATE users 
    SET full_name = p_full_name,
        class_id = p_class_id,
        school_name = p_school_name,
        city = p_city,
        mobile = p_mobile,
        parent_email = p_parent_email,
        parent_mobile = p_parent_mobile,
        updated_at = CURRENT_TIMESTAMP
    WHERE user_id = p_user_id;
    
    RETURN FOUND;
END;
$$ LANGUAGE plpgsql;

-- Upload profile image
CREATE OR REPLACE FUNCTION sp_upload_profile_image(
    p_user_id INT,
    p_image_data BYTEA,
    p_image_type VARCHAR
)
RETURNS BOOLEAN AS $$
BEGIN
    UPDATE users 
    SET profile_image = p_image_data,
        profile_image_type = p_image_type,
        updated_at = CURRENT_TIMESTAMP
    WHERE user_id = p_user_id;
    
    RETURN FOUND;
END;
$$ LANGUAGE plpgsql;

-- Get user profile
CREATE OR REPLACE FUNCTION sp_get_user_profile(p_user_id INT)
RETURNS TABLE(
    user_id INT, email VARCHAR, full_name VARCHAR, mobile VARCHAR,
    class_id INT, class_name VARCHAR, school_name VARCHAR, city VARCHAR,
    parent_email VARCHAR, parent_mobile VARCHAR, profile_image BYTEA,
    profile_image_type VARCHAR, created_at TIMESTAMP
) AS $$
BEGIN
    RETURN QUERY
    SELECT u.user_id, u.email, u.full_name, u.mobile,
           u.class_id, c.class_name, u.school_name, u.city,
           u.parent_email, u.parent_mobile, u.profile_image,
           u.profile_image_type, u.created_at
    FROM users u
    LEFT JOIN classes c ON u.class_id = c.class_id
    WHERE u.user_id = p_user_id;
END;
$$ LANGUAGE plpgsql;

-- ============================================
-- 2. HOME PAGE / LAUNCH PAGE PROCEDURES
-- ============================================

-- Get user dashboard data
CREATE OR REPLACE FUNCTION sp_get_dashboard_data(p_user_id INT)
RETURNS TABLE(
    total_topics_completed INT,
    total_quizzes_taken INT,
    total_xp INT,
    continue_learning JSON,
    suggested_topics JSON
) AS $$
BEGIN
    RETURN QUERY
    SELECT 
        (SELECT COUNT(*) FROM user_progress WHERE user_id = p_user_id AND status = 'Completed')::INT,
        (SELECT COUNT(*) FROM user_quiz_attempts WHERE user_id = p_user_id)::INT,
        (SELECT COALESCE(SUM(score), 0) FROM user_quiz_attempts WHERE user_id = p_user_id)::INT,
        (SELECT json_agg(row_to_json(t)) FROM (
            SELECT t.topic_id, t.topic_name, up.completion_percentage, c.chapter_name
            FROM user_progress up
            JOIN topics t ON up.topic_id = t.topic_id
            JOIN chapters c ON t.chapter_id = c.chapter_id
            WHERE up.user_id = p_user_id AND up.status = 'In Progress'
            ORDER BY up.last_accessed DESC LIMIT 4
        ) t),
        (SELECT json_agg(row_to_json(s)) FROM (
            SELECT t.topic_id, t.topic_name, c.chapter_name, s.subject_name
            FROM topics t
            JOIN chapters c ON t.chapter_id = c.chapter_id
            JOIN subjects s ON c.subject_id = s.subject_id
            WHERE t.is_active = true
            ORDER BY RANDOM() LIMIT 4
        ) s);
END;
$$ LANGUAGE plpgsql;

-- ============================================
-- 3. SEARCH PROCEDURES
-- ============================================

-- Search topics
CREATE OR REPLACE FUNCTION sp_search_topics(p_query VARCHAR, p_limit INT DEFAULT 10)
RETURNS TABLE(
    topic_id INT, topic_name VARCHAR, definition TEXT,
    chapter_name VARCHAR, subject_name VARCHAR, class_name VARCHAR
) AS $$
BEGIN
    RETURN QUERY
    SELECT t.topic_id, t.topic_name, t.definition,
           ch.chapter_name, s.subject_name, cl.class_name
    FROM topics t
    JOIN chapters ch ON t.chapter_id = ch.chapter_id
    JOIN subjects s ON ch.subject_id = s.subject_id
    JOIN classes cl ON s.class_id = cl.class_id
    WHERE t.topic_name ILIKE '%' || p_query || '%'
       OR t.definition ILIKE '%' || p_query || '%'
       OR p_query = ANY(t.keywords)
    ORDER BY 
        CASE WHEN t.topic_name ILIKE p_query THEN 1
             WHEN t.topic_name ILIKE p_query || '%' THEN 2
             ELSE 3 END
    LIMIT p_limit;
END;
$$ LANGUAGE plpgsql;

-- ============================================
-- 4. TOPIC DETAILS PROCEDURES
-- ============================================

-- Get topic details
CREATE OR REPLACE FUNCTION sp_get_topic_details(p_topic_id INT)
RETURNS TABLE(
    topic_id INT, topic_name VARCHAR, definition TEXT, explanation TEXT,
    extended_understanding TEXT, keywords TEXT[], difficulty_level VARCHAR,
    chapter_id INT, chapter_name VARCHAR, subject_name VARCHAR
) AS $$
BEGIN
    RETURN QUERY
    SELECT t.topic_id, t.topic_name, t.definition, t.explanation,
           t.extended_understanding, t.keywords, t.difficulty_level,
           c.chapter_id, c.chapter_name, s.subject_name
    FROM topics t
    JOIN chapters c ON t.chapter_id = c.chapter_id
    JOIN subjects s ON c.subject_id = s.subject_id
    WHERE t.topic_id = p_topic_id;
END;
$$ LANGUAGE plpgsql;

-- ============================================
-- 5. FLASHCARD PROCEDURES
-- ============================================

-- Get flashcards by topic
CREATE OR REPLACE FUNCTION sp_get_flashcards(p_topic_id INT)
RETURNS TABLE(
    flashcard_id INT, question TEXT, answer TEXT, hint TEXT, difficulty_level VARCHAR
) AS $$
BEGIN
    RETURN QUERY
    SELECT f.flashcard_id, f.question, f.answer, f.hint, f.difficulty_level
    FROM flashcards f
    WHERE f.topic_id = p_topic_id
    ORDER BY f.flashcard_id;
END;
$$ LANGUAGE plpgsql;

-- Mark flashcard as learned
CREATE OR REPLACE FUNCTION sp_mark_flashcard_learned(
    p_user_id INT,
    p_flashcard_id INT,
    p_is_learned BOOLEAN
)
RETURNS BOOLEAN AS $$
BEGIN
    INSERT INTO user_flashcard_progress (user_id, flashcard_id, is_learned, review_count, last_reviewed)
    VALUES (p_user_id, p_flashcard_id, p_is_learned, 1, CURRENT_TIMESTAMP)
    ON CONFLICT (user_id, flashcard_id) 
    DO UPDATE SET 
        is_learned = p_is_learned,
        review_count = user_flashcard_progress.review_count + 1,
        last_reviewed = CURRENT_TIMESTAMP;
    
    RETURN true;
END;
$$ LANGUAGE plpgsql;

-- ============================================
-- 6. QUIZ PROCEDURES
-- ============================================

-- Get quiz by chapter
CREATE OR REPLACE FUNCTION sp_get_quiz(p_chapter_id INT)
RETURNS TABLE(
    quiz_id INT, quiz_name VARCHAR, quiz_type VARCHAR, 
    duration_minutes INT, total_marks INT
) AS $$
BEGIN
    RETURN QUERY
    SELECT q.quiz_id, q.quiz_name, q.quiz_type, q.duration_minutes, q.total_marks
    FROM quizzes q
    WHERE q.chapter_id = p_chapter_id AND q.is_active = true
    LIMIT 1;
END;
$$ LANGUAGE plpgsql;

-- Get quiz questions
CREATE OR REPLACE FUNCTION sp_get_quiz_questions(p_quiz_id INT)
RETURNS TABLE(
    question_id INT, question_text TEXT, question_type VARCHAR,
    option_a TEXT, option_b TEXT, option_c TEXT, option_d TEXT,
    correct_answer VARCHAR, marks INT
) AS $$
BEGIN
    RETURN QUERY
    SELECT qq.question_id, qq.question_text, qq.question_type,
           qq.option_a, qq.option_b, qq.option_c, qq.option_d,
           qq.correct_answer, qq.marks
    FROM quiz_questions qq
    WHERE qq.quiz_id = p_quiz_id
    ORDER BY qq.question_id;
END;
$$ LANGUAGE plpgsql;

-- Submit quiz attempt
CREATE OR REPLACE FUNCTION sp_submit_quiz(
    p_user_id INT,
    p_quiz_id INT,
    p_score INT,
    p_total_marks INT,
    p_time_taken INT
)
RETURNS INT AS $$
DECLARE
    v_attempt_id INT;
    v_percentage DECIMAL(5,2);
BEGIN
    v_percentage := (p_score::DECIMAL / p_total_marks::DECIMAL) * 100;
    
    INSERT INTO user_quiz_attempts (user_id, quiz_id, score, total_marks, percentage, time_taken_minutes)
    VALUES (p_user_id, p_quiz_id, p_score, p_total_marks, v_percentage, p_time_taken)
    RETURNING attempt_id INTO v_attempt_id;
    
    RETURN v_attempt_id;
END;
$$ LANGUAGE plpgsql;

-- ============================================
-- 7. FORUM PROCEDURES
-- ============================================

-- Get forum posts by topic
CREATE OR REPLACE FUNCTION sp_get_forum_posts(p_topic_id INT, p_limit INT DEFAULT 10)
RETURNS TABLE(
    post_id INT, title VARCHAR, content TEXT, user_name VARCHAR,
    likes_count INT, created_at TIMESTAMP
) AS $$
BEGIN
    RETURN QUERY
    SELECT fp.post_id, fp.title, fp.content, u.full_name,
           fp.likes_count, fp.created_at
    FROM forum_posts fp
    JOIN users u ON fp.user_id = u.user_id
    WHERE fp.topic_id = p_topic_id AND fp.is_reported = false
    ORDER BY fp.created_at DESC
    LIMIT p_limit;
END;
$$ LANGUAGE plpgsql;

-- Create forum post
CREATE OR REPLACE FUNCTION sp_create_forum_post(
    p_user_id INT,
    p_topic_id INT,
    p_title VARCHAR,
    p_content TEXT
)
RETURNS INT AS $$
DECLARE
    v_post_id INT;
BEGIN
    INSERT INTO forum_posts (user_id, topic_id, title, content)
    VALUES (p_user_id, p_topic_id, p_title, p_content)
    RETURNING post_id INTO v_post_id;
    
    RETURN v_post_id;
END;
$$ LANGUAGE plpgsql;

-- ============================================
-- 8. SYLLABUS DATA PROCEDURES
-- ============================================

-- Get all boards
CREATE OR REPLACE FUNCTION sp_get_boards()
RETURNS TABLE(board_id INT, board_code VARCHAR, board_name VARCHAR) AS $$
BEGIN
    RETURN QUERY
    SELECT sb.board_id, sb.board_code, sb.board_name
    FROM syllabus_boards sb
    WHERE sb.is_active = true
    ORDER BY sb.board_name;
END;
$$ LANGUAGE plpgsql;

-- Get classes by board
CREATE OR REPLACE FUNCTION sp_get_classes(p_board_id INT)
RETURNS TABLE(class_id INT, class_number INT, class_name VARCHAR) AS $$
BEGIN
    RETURN QUERY
    SELECT c.class_id, c.class_number, c.class_name
    FROM classes c
    WHERE c.board_id = p_board_id AND c.is_active = true
    ORDER BY c.class_number;
END;
$$ LANGUAGE plpgsql;

-- Get subjects by class
CREATE OR REPLACE FUNCTION sp_get_subjects(p_class_id INT)
RETURNS TABLE(subject_id INT, subject_code VARCHAR, subject_name VARCHAR) AS $$
BEGIN
    RETURN QUERY
    SELECT s.subject_id, s.subject_code, s.subject_name
    FROM subjects s
    WHERE s.class_id = p_class_id AND s.is_active = true
    ORDER BY s.subject_name;
END;
$$ LANGUAGE plpgsql;

-- Get chapters by subject
CREATE OR REPLACE FUNCTION sp_get_chapters(p_subject_id INT)
RETURNS TABLE(
    chapter_id INT, chapter_number INT, chapter_name VARCHAR, 
    description TEXT, estimated_hours DECIMAL
) AS $$
BEGIN
    RETURN QUERY
    SELECT c.chapter_id, c.chapter_number, c.chapter_name, c.description, c.estimated_hours
    FROM chapters c
    WHERE c.subject_id = p_subject_id AND c.is_active = true
    ORDER BY c.chapter_number;
END;
$$ LANGUAGE plpgsql;
