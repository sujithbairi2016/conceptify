@echo off
echo ========================================
echo Rebuilding Conceptify API with Logging
echo ========================================
echo.

echo Step 1: Stopping any running API...
taskkill /F /IM ConceptifyAPI.exe 2>nul
timeout /t 2 /nobreak >nul

echo Step 2: Building new version...
cd ConceptifyAPI
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o ..\published

echo.
echo ========================================
echo Rebuild Complete!
echo ========================================
echo.
echo To start the API:
echo   cd F:\Conceptify\backend
echo   START-API.bat
echo.
pause
