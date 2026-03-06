@echo off
echo ========================================
echo Conceptify API - Starting on Port 5001
echo ========================================
echo.

REM Kill any existing instance
taskkill /F /IM ConceptifyAPI.exe 2>nul
timeout /t 2 /nobreak >nul

echo API will start on: http://localhost:5001
echo Swagger UI: http://localhost:5001/swagger
echo Health Check: http://localhost:5001/health
echo.
echo Press Ctrl+C to stop
echo ========================================
echo.

cd published
ConceptifyAPI.exe --urls "http://localhost:5001"
