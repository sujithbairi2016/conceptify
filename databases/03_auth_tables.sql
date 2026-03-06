-- Enhanced User Authentication and Profile Tables

-- Enhanced users table with all authentication methods
CREATE TABLE IF NOT EXISTS users (
    user_id SERIAL PRIMARY KEY,
    email VARCHAR(100) UNIQUE NOT NULL,
    password_hash VARCHAR(255),
    full_name VARCHAR(100) NOT NULL,
    mobile VARCHAR(15),
    class_id INT REFERENCES classes(class_id),
    school_name VARCHAR(200),
    city VARCHAR(100),
    parent_email VARCHAR(100),
    parent_mobile VARCHAR(15),
    
    -- Authentication providers
    auth_provider VARCHAR(20) CHECK (auth_provider IN ('Email', 'Google', 'Facebook', 'Forms')),
    firebase_uid VARCHAR(128) UNIQUE,
    google_id VARCHAR(128) UNIQUE,
    facebook_id VARCHAR(128) UNIQUE,
    
    -- Profile image stored as binary
    profile_image BYTEA,
    profile_image_type VARCHAR(50),
    
    -- Account status
    is_active BOOLEAN DEFAULT true,
    is_email_verified BOOLEAN DEFAULT false,
    email_verification_token VARCHAR(255),
    password_reset_token VARCHAR(255),
    password_reset_expires TIMESTAMP,
    
    -- Timestamps
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    last_login TIMESTAMP
);

-- User sessions table
CREATE TABLE IF NOT EXISTS user_sessions (
    session_id SERIAL PRIMARY KEY,
    user_id INT REFERENCES users(user_id) ON DELETE CASCADE,
    token VARCHAR(500) NOT NULL,
    refresh_token VARCHAR(500),
    ip_address VARCHAR(45),
    user_agent TEXT,
    expires_at TIMESTAMP NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Indexes
CREATE INDEX IF NOT EXISTS idx_users_email ON users(email);
CREATE INDEX IF NOT EXISTS idx_users_firebase ON users(firebase_uid);
CREATE INDEX IF NOT EXISTS idx_users_google ON users(google_id);
CREATE INDEX IF NOT EXISTS idx_users_facebook ON users(facebook_id);
CREATE INDEX IF NOT EXISTS idx_sessions_token ON user_sessions(token);
CREATE INDEX IF NOT EXISTS idx_sessions_user ON user_sessions(user_id);
