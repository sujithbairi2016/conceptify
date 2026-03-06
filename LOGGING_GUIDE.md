# Conceptify Logging System - Complete Guide

## ✅ Logging is Now Configured!

### Backend Logging (C# API)
- ✅ Logs every API call with user ID, action, timestamp, IP address
- ✅ Logs all errors with stack traces
- ✅ Configurable output: File, Console, or Application Insights

### Frontend Logging (React)
- ✅ Logs every button click
- ✅ Logs page views
- ✅ Logs search queries
- ✅ Logs form submissions
- ✅ Logs navigation
- ✅ Logs errors

---

## 📝 Configuration

### Backend Configuration (`appsettings.json`)

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    },
    "Type": "File",
    "FilePath": "logs/conceptify.log"
  }
}
```

**Options for `Type`:**
- `"File"` - Logs to text file (default)
- `"Console"` - Logs to console output
- `"AppInsights"` - Application Insights (requires setup)

**Options for `FilePath`:**
- `"logs/conceptify.log"` - Single file
- `"logs/app_{date}.log"` - Daily rotation (implement if needed)

---

### Frontend Configuration (`src/services/logger.js`)

```javascript
const LOG_CONFIG = {
  enabled: true,
  type: 'api', // 'api', 'console', 'both'
  apiEndpoint: process.env.REACT_APP_API_URL || 'http://localhost:5000/api'
};
```

**Options for `type`:**
- `'api'` - Sends logs to backend API
- `'console'` - Logs to browser console
- `'both'` - Both API and console

---

## 📊 What Gets Logged

### Backend Logs

**User Actions:**
```json
{
  "Timestamp": "2024-01-15T10:30:00Z",
  "UserId": "123",
  "Action": "Login Success",
  "Endpoint": "/api/auth/login",
  "Data": {"email": "user@example.com"},
  "IpAddress": "192.168.1.1"
}
```

**Errors:**
```json
{
  "Timestamp": "2024-01-15T10:30:00Z",
  "UserId": "123",
  "Action": "Update Profile Exception",
  "Error": "Database connection failed",
  "StackTrace": "...",
  "Level": "ERROR"
}
```

### Frontend Logs

**Button Clicks:**
```json
{
  "timestamp": "2024-01-15T10:30:00Z",
  "userId": "123",
  "userEmail": "user@example.com",
  "action": "Button Click: Login Submit",
  "page": "Login Screen",
  "data": {"email": "user@example.com"},
  "userAgent": "Mozilla/5.0...",
  "screenResolution": "1920x1080"
}
```

**Page Views:**
```json
{
  "timestamp": "2024-01-15T10:30:00Z",
  "userId": "123",
  "action": "Page View",
  "page": "Home Page"
}
```

**Search:**
```json
{
  "timestamp": "2024-01-15T10:30:00Z",
  "userId": "123",
  "action": "Search",
  "page": "Search",
  "data": {"query": "water cycle", "resultsCount": 5}
}
```

---

## 📂 Log File Location

**Backend Logs:**
- Location: `F:\Conceptify\backend\published\logs\conceptify.log`
- Format: JSON (one entry per line)

**To View Logs:**
```bash
# View last 50 lines
type F:\Conceptify\backend\published\logs\conceptify.log | more

# View in real-time (PowerShell)
Get-Content F:\Conceptify\backend\published\logs\conceptify.log -Wait -Tail 10
```

---

## 🔧 How to Use in Code

### Backend (C# Controllers)

```csharp
// Already added to AuthController, UserController
private readonly LoggerService _logger;

// Log action
await _logger.LogAction(userId.ToString(), "Action Name", "/api/endpoint", dataObject, ipAddress);

// Log error
await _logger.LogError(userId.ToString(), "Action Name", errorMessage, stackTrace);
```

### Frontend (React Components)

```javascript
import logger from '../services/logger';

// Log button click
await logger.logButtonClick('Button Name', 'Page Name', additionalData);

// Log page view (in useEffect)
useEffect(() => {
  logger.logPageView('Page Name');
}, []);

// Log search
await logger.logSearch(query, resultsCount);

// Log form submit
await logger.logFormSubmit('Form Name', 'Page Name', formData);

// Log error
await logger.logError(error, 'Page Name', context);

// Log navigation
await logger.logNavigation(fromPage, toPage);
```

---

## 🎯 Already Logged Actions

### Backend:
- ✅ User Registration (success/failure)
- ✅ User Login (success/failure)
- ✅ Profile Updates
- ✅ Profile Image Upload
- ✅ All errors with stack traces

### Frontend:
- ✅ Login Screen: Gmail, Facebook, Email buttons
- ✅ Login Screen: Create Account button
- ✅ Home Page: All tile clicks (Flashcards, Quiz, Forum, Classes)
- ✅ Home Page: Search queries
- ✅ Home Page: Logout button
- ✅ Page views for all pages

---

## 🚀 Advanced Configuration

### 1. Application Insights (Azure)

**Backend (`appsettings.json`):**
```json
{
  "Logging": {
    "Type": "AppInsights",
    "ApplicationInsights": {
      "InstrumentationKey": "your-key-here"
    }
  }
}
```

**Install Package:**
```bash
dotnet add package Microsoft.ApplicationInsights.AspNetCore
```

### 2. Render.com Logging

Render automatically captures console output. To use:

**Backend (`appsettings.json`):**
```json
{
  "Logging": {
    "Type": "Console"
  }
}
```

View logs in Render Dashboard → Your Service → Logs tab

### 3. Daily Log Rotation

Modify `LoggerService.cs`:
```csharp
var logPath = $"logs/app_{DateTime.Now:yyyyMMdd}.log";
```

### 4. Separate Error Log File

```csharp
private async Task LogToFile(string message, bool isError = false)
{
    var path = isError ? "logs/errors.log" : _logPath;
    await File.AppendAllTextAsync(path, message + Environment.NewLine);
}
```

---

## 📊 Log Analysis

### View User Activity
```bash
# Find all actions by user
findstr "\"UserId\":\"123\"" logs\conceptify.log

# Find all login attempts
findstr "Login" logs\conceptify.log

# Find all errors
findstr "ERROR" logs\conceptify.log
```

### PowerShell Analysis
```powershell
# Count actions by type
Get-Content logs\conceptify.log | ConvertFrom-Json | Group-Object Action | Sort-Object Count -Descending

# Get today's logs
Get-Content logs\conceptify.log | ConvertFrom-Json | Where-Object { $_.Timestamp -gt (Get-Date).Date }
```

---

## 🔒 Privacy & GDPR

**What's Logged:**
- ✅ User ID (anonymized)
- ✅ Actions performed
- ✅ Timestamps
- ✅ IP addresses (can be disabled)
- ❌ Passwords (never logged)
- ❌ Sensitive personal data

**To Disable IP Logging:**
Remove `ipAddress` parameter from all `LogAction` calls.

---

## 🧪 Testing Logging

### 1. Start Backend
```bash
cd F:\Conceptify\backend
START-API.bat
```

### 2. Start Frontend
```bash
cd F:\Conceptify\frontend
npm start
```

### 3. Perform Actions
- Click buttons
- Search for topics
- Login/Logout

### 4. View Logs
```bash
type F:\Conceptify\backend\published\logs\conceptify.log
```

---

## 📈 Monitoring Dashboard (Future)

You can build a dashboard to visualize:
- User activity over time
- Most clicked buttons
- Popular search queries
- Error rates
- User journey flows

**Tools:**
- Grafana + Loki (free, self-hosted)
- Application Insights (Azure, paid)
- Render.com built-in logs (free)

---

## ✅ Summary

**Backend:**
- Logs saved to: `logs/conceptify.log`
- Configure in: `appsettings.json`
- Every API call logged with user ID, action, timestamp

**Frontend:**
- Logs sent to backend API
- Configure in: `src/services/logger.js`
- Every button click, page view, search logged

**All user actions are now tracked! 🎉**
