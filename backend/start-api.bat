@echo off
echo ========================================
echo Conceptify API - Starting...
echo ========================================
echo.

REM Kill any existing instance
taskkill /F /IM ConceptifyAPI.exe 2>nul
timeout /t 2 /nobreak >nul

echo API will start on: http://localhost:5000
echo Swagger UI: http://localhost:5000/swagger
echo Health Check: http://localhost:5000/health
echo.
echo Press Ctrl+C to stop
echo ========================================
echo.

cd published
ConceptifyAPI.exe --urls "http://localhost:5000"
