# Conceptify Database Setup

## Prerequisites
- PostgreSQL 14+ installed
- pgAdmin or psql command line tool

## Setup Instructions

### 1. Create Database
```sql
CREATE DATABASE conceptify_db;
```

### 2. Connect to Database
```bash
psql -U postgres -d conceptify_db
```

### 3. Run Schema Script
```bash
psql -U postgres -d conceptify_db -f 01_schema.sql
```

### 4. Run Seed Data Script
```bash
psql -U postgres -d conceptify_db -f 02_seed_data.sql
```

## Database Structure

### Hierarchy
```
Syllabus Boards (CBSE, ICSE, IB, State Boards)
  └── Classes (5-10)
      └── Subjects (Math, Science, Social Science, etc.)
          └── Chapters
              └── Topics
```

### Key Tables
- **syllabus_boards**: Root level - CBSE, ICSE, IB, State boards
- **classes**: Class 5 to 10 for each board
- **subjects**: Subjects per class
- **chapters**: Chapters per subject
- **topics**: Individual topics with definitions, explanations
- **users**: Student profiles
- **flashcards**: Learning flashcards
- **quizzes**: Quiz management
- **forum_posts**: Community discussions
- **user_progress**: Track learning progress

## Search Functionality

Full-text search on topics:
```sql
SELECT * FROM topics 
WHERE to_tsvector('english', topic_name || ' ' || definition || ' ' || explanation) 
@@ to_tsquery('english', 'precipitation');
```

Simple keyword search:
```sql
SELECT * FROM topics 
WHERE topic_name ILIKE '%precipitation%' 
   OR definition ILIKE '%precipitation%'
   OR 'precipitation' = ANY(keywords);
```

## Connection String Format

For C# Backend:
```
Host=localhost;Database=conceptify_db;Username=postgres;Password=your_password
```

For Render.com (Production):
```
Host=your-db.render.com;Database=conceptify_db;Username=conceptify_user;Password=your_password;SSL Mode=Require
```
