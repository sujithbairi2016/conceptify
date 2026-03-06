@echo off
echo ========================================
echo Starting Conceptify Frontend
echo ========================================
echo.
echo Installing dependencies...
call npm install
echo.
echo Starting development server...
echo Browser will open at http://localhost:3000
echo.
call npm start
