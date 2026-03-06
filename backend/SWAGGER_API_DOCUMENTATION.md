# Conceptify API - Swagger Documentation & Testing Guide

## 🚀 Quick Start

### Start the API:
```bash
cd F:\Conceptify\backend
START-API.bat
```

### Access Swagger UI:
**Open in browser:** http://localhost:5000/swagger

---

## 📡 All API Endpoints with Sample Requests

### Base URL: `http://localhost:5000/api`

---

## 1️⃣ AUTHENTICATION APIs

### 1.1 Register User (Forms Authentication)
**Endpoint:** `POST /api/auth/register`

**Swagger:** http://localhost:5000/swagger/index.html#/Auth/post_api_Auth_register

**Request Body:**
```json
{
  "email": "student@example.com",
  "password": "Test@123",
  "fullName": "John Doe",
  "authProvider": "Forms"
}
```

**Postman:**
- Method: POST
- URL: http://localhost:5000/api/auth/register
- Headers: Content-Type: application/json
- Body (raw JSON): Use above JSON

**Response:**
```json
{
  "userId": 1,
  "email": "student@example.com",
  "fullName": "John Doe",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

---

### 1.2 Login with Email/Password
**Endpoint:** `POST /api/auth/login`

**Swagger:** http://localhost:5000/swagger/index.html#/Auth/post_api_Auth_login

**Request Body:**
```json
{
  "email": "student@example.com",
  "password": "Test@123"
}
```

**Postman:**
- Method: POST
- URL: http://localhost:5000/api/auth/login
- Headers: Content-Type: application/json
- Body (raw JSON): Use above JSON

**Response:**
```json
{
  "userId": 1,
  "email": "student@example.com",
  "fullName": "John Doe",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "profileImageBase64": null
}
```

---

### 1.3 Social Login (Google/Facebook)
**Endpoint:** `POST /api/auth/social-login`

**Swagger:** http://localhost:5000/swagger/index.html#/Auth/post_api_Auth_social_login

**Request Body:**
```json
{
  "email": "user@gmail.com",
  "fullName": "Jane Smith",
  "authProvider": "Google",
  "googleId": "google_user_id_12345"
}
```

**Postman:**
- Method: POST
- URL: http://localhost:5000/api/auth/social-login
- Headers: Content-Type: application/json
- Body (raw JSON): Use above JSON

---

## 2️⃣ USER PROFILE APIs (Requires Authentication)

### 2.1 Get User Profile
**Endpoint:** `GET /api/user/profile`

**Swagger:** http://localhost:5000/swagger/index.html#/User/get_api_User_profile

**Postman:**
- Method: GET
- URL: http://localhost:5000/api/user/profile
- Headers: 
  - Authorization: Bearer YOUR_TOKEN_HERE
  - Content-Type: application/json

**Response:**
```json
{
  "userId": 1,
  "email": "student@example.com",
  "fullName": "John Doe",
  "mobile": "9876543210",
  "classId": 2,
  "schoolName": "ABC School",
  "city": "Mumbai",
  "parentEmail": "parent@example.com",
  "profileImage": "base64_encoded_image_data",
  "profileImageType": "image/jpeg",
  "createdAt": "2024-01-15T10:30:00"
}
```

---

### 2.2 Update User Profile
**Endpoint:** `PUT /api/user/profile`

**Swagger:** http://localhost:5000/swagger/index.html#/User/put_api_User_profile

**Request Body:**
```json
{
  "fullName": "John Doe Updated",
  "classId": 2,
  "schoolName": "XYZ International School",
  "city": "Mumbai",
  "mobile": "9876543210",
  "parentEmail": "parent@example.com",
  "parentMobile": "9876543211"
}
```

**Postman:**
- Method: PUT
- URL: http://localhost:5000/api/user/profile
- Headers: 
  - Authorization: Bearer YOUR_TOKEN_HERE
  - Content-Type: application/json
- Body (raw JSON): Use above JSON

---

### 2.3 Upload Profile Image
**Endpoint:** `POST /api/user/profile/image`

**Swagger:** http://localhost:5000/swagger/index.html#/User/post_api_User_profile_image

**Postman:**
- Method: POST
- URL: http://localhost:5000/api/user/profile/image
- Headers: 
  - Authorization: Bearer YOUR_TOKEN_HERE
- Body: 
  - Type: form-data
  - Key: image (File type)
  - Value: Select an image file (JPG, PNG)

**Response:**
```json
{
  "message": "Image uploaded successfully",
  "imageBase64": "base64_encoded_image_data"
}
```

---

## 3️⃣ SEARCH & TOPIC APIs

### 3.1 Search Topics
**Endpoint:** `GET /api/topic/search?query={query}&limit={limit}`

**Swagger:** http://localhost:5000/swagger/index.html#/Topic/get_api_Topic_search

**Postman:**
- Method: GET
- URL: http://localhost:5000/api/topic/search?query=water&limit=10
- Headers: Content-Type: application/json

**Browser:** http://localhost:5000/api/topic/search?query=water

**Response:**
```json
[
  {
    "topicId": 1,
    "topicName": "Water Cycle",
    "definition": "The continuous movement of water...",
    "chapterName": "Water",
    "subjectName": "Science"
  }
]
```

---

### 3.2 Get Topic Details
**Endpoint:** `GET /api/topic/{id}`

**Swagger:** http://localhost:5000/swagger/index.html#/Topic/get_api_Topic__id_

**Postman:**
- Method: GET
- URL: http://localhost:5000/api/topic/1
- Headers: Content-Type: application/json

**Browser:** http://localhost:5000/api/topic/1

**Response:**
```json
{
  "topicId": 1,
  "topicName": "Water Cycle",
  "definition": "The continuous movement of water...",
  "explanation": "Water evaporates from water bodies...",
  "extendedUnderstanding": "The water cycle involves...",
  "keywords": ["evaporation", "condensation", "precipitation"],
  "difficultyLevel": "Medium",
  "chapterId": 14,
  "chapterName": "Water",
  "subjectName": "Science"
}
```

---

### 3.3 Get Flashcards by Topic
**Endpoint:** `GET /api/topic/{id}/flashcards`

**Swagger:** http://localhost:5000/swagger/index.html#/Topic/get_api_Topic__id__flashcards

**Postman:**
- Method: GET
- URL: http://localhost:5000/api/topic/1/flashcards

**Browser:** http://localhost:5000/api/topic/1/flashcards

**Response:**
```json
[
  {
    "flashcardId": 1,
    "question": "What is the water cycle?",
    "answer": "The continuous movement of water...",
    "hint": "Think about how water moves...",
    "difficultyLevel": "Easy"
  }
]
```

---

### 3.4 Get Forum Posts by Topic
**Endpoint:** `GET /api/topic/{id}/forum?limit={limit}`

**Swagger:** http://localhost:5000/swagger/index.html#/Topic/get_api_Topic__id__forum

**Postman:**
- Method: GET
- URL: http://localhost:5000/api/topic/1/forum?limit=10

**Browser:** http://localhost:5000/api/topic/1/forum?limit=10

---

## 4️⃣ QUIZ APIs

### 4.1 Get Quiz by Chapter
**Endpoint:** `GET /api/quiz/chapter/{chapterId}`

**Swagger:** http://localhost:5000/swagger/index.html#/Quiz/get_api_Quiz_chapter__chapterId_

**Postman:**
- Method: GET
- URL: http://localhost:5000/api/quiz/chapter/14

**Browser:** http://localhost:5000/api/quiz/chapter/14

**Response:**
```json
{
  "quizId": 1,
  "quizName": "Water - Chapter Quiz",
  "quizType": "Chapter-wise",
  "durationMinutes": 20,
  "totalMarks": 10
}
```

---

### 4.2 Get Quiz Questions
**Endpoint:** `GET /api/quiz/{quizId}/questions`

**Swagger:** http://localhost:5000/swagger/index.html#/Quiz/get_api_Quiz__quizId__questions

**Postman:**
- Method: GET
- URL: http://localhost:5000/api/quiz/1/questions

**Browser:** http://localhost:5000/api/quiz/1/questions

**Response:**
```json
[
  {
    "questionId": 1,
    "questionText": "What powers the water cycle?",
    "questionType": "MCQ",
    "optionA": "The Moon",
    "optionB": "The Sun",
    "optionC": "Wind",
    "optionD": "Ocean currents",
    "correctAnswer": "B",
    "marks": 1
  }
]
```

---

### 4.3 Submit Quiz (Requires Authentication)
**Endpoint:** `POST /api/quiz/submit`

**Swagger:** http://localhost:5000/swagger/index.html#/Quiz/post_api_Quiz_submit

**Request Body:**
```json
{
  "quizId": 1,
  "score": 8,
  "totalMarks": 10,
  "timeTaken": 15
}
```

**Postman:**
- Method: POST
- URL: http://localhost:5000/api/quiz/submit
- Headers: 
  - Authorization: Bearer YOUR_TOKEN_HERE
  - Content-Type: application/json
- Body (raw JSON): Use above JSON

**Response:**
```json
{
  "attemptId": 1,
  "message": "Quiz submitted successfully"
}
```

---

## 5️⃣ SYLLABUS APIs

### 5.1 Get All Boards
**Endpoint:** `GET /api/syllabus/boards`

**Swagger:** http://localhost:5000/swagger/index.html#/Syllabus/get_api_Syllabus_boards

**Postman:**
- Method: GET
- URL: http://localhost:5000/api/syllabus/boards

**Browser:** http://localhost:5000/api/syllabus/boards

**Response:**
```json
[
  {
    "boardId": 1,
    "boardCode": "CBSE",
    "boardName": "Central Board of Secondary Education"
  },
  {
    "boardId": 2,
    "boardCode": "ICSE",
    "boardName": "Indian Certificate of Secondary Education"
  }
]
```

---

### 5.2 Get Classes by Board
**Endpoint:** `GET /api/syllabus/boards/{boardId}/classes`

**Swagger:** http://localhost:5000/swagger/index.html#/Syllabus/get_api_Syllabus_boards__boardId__classes

**Postman:**
- Method: GET
- URL: http://localhost:5000/api/syllabus/boards/1/classes

**Browser:** http://localhost:5000/api/syllabus/boards/1/classes

**Response:**
```json
[
  {
    "classId": 1,
    "classNumber": 5,
    "className": "Class 5"
  },
  {
    "classId": 2,
    "classNumber": 6,
    "className": "Class 6"
  }
]
```

---

### 5.3 Get Subjects by Class
**Endpoint:** `GET /api/syllabus/classes/{classId}/subjects`

**Swagger:** http://localhost:5000/swagger/index.html#/Syllabus/get_api_Syllabus_classes__classId__subjects

**Postman:**
- Method: GET
- URL: http://localhost:5000/api/syllabus/classes/2/subjects

**Browser:** http://localhost:5000/api/syllabus/classes/2/subjects

**Response:**
```json
[
  {
    "subjectId": 1,
    "subjectCode": "MATH6",
    "subjectName": "Mathematics"
  },
  {
    "subjectId": 2,
    "subjectCode": "SCI6",
    "subjectName": "Science"
  }
]
```

---

### 5.4 Get Chapters by Subject
**Endpoint:** `GET /api/syllabus/subjects/{subjectId}/chapters`

**Swagger:** http://localhost:5000/swagger/index.html#/Syllabus/get_api_Syllabus_subjects__subjectId__chapters

**Postman:**
- Method: GET
- URL: http://localhost:5000/api/syllabus/subjects/2/chapters

**Browser:** http://localhost:5000/api/syllabus/subjects/2/chapters

**Response:**
```json
[
  {
    "chapterId": 1,
    "chapterNumber": 1,
    "chapterName": "Food: Where Does It Come From?",
    "description": "Sources of food and food materials",
    "estimatedHours": 4.0
  }
]
```

---

## 6️⃣ HEALTH CHECK

### Health Check
**Endpoint:** `GET /health`

**Browser:** http://localhost:5000/health

**Response:**
```json
{
  "status": "healthy",
  "timestamp": "2024-01-15T10:30:00Z"
}
```

---

## 🧪 Testing Workflow

### Step 1: Register a User
```bash
POST http://localhost:5000/api/auth/register
Body: {"email":"test@test.com","password":"Test@123","fullName":"Test User","authProvider":"Forms"}
```

### Step 2: Login
```bash
POST http://localhost:5000/api/auth/login
Body: {"email":"test@test.com","password":"Test@123"}
```
**Copy the token from response**

### Step 3: Update Profile (Use token)
```bash
PUT http://localhost:5000/api/user/profile
Headers: Authorization: Bearer YOUR_TOKEN
Body: {"fullName":"Test User Updated","classId":2,"city":"Mumbai"}
```

### Step 4: Search Topics
```bash
GET http://localhost:5000/api/topic/search?query=water
```

### Step 5: Get Topic Details
```bash
GET http://localhost:5000/api/topic/1
```

---

## 📋 Postman Collection Import

Create a new collection in Postman and import these:

**Environment Variables:**
- base_url: http://localhost:5000
- token: (set after login)

**Use:** {{base_url}}/api/auth/login

---

## 🔐 Authentication in Swagger

1. Click "Authorize" button (top right in Swagger UI)
2. Enter: `Bearer YOUR_TOKEN_HERE`
3. Click "Authorize"
4. Now you can test protected endpoints

---

All endpoints are now documented and ready to test! 🚀
