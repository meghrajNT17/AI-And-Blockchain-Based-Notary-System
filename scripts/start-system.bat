@echo off
echo ========================================
echo   AI Blockchain Notary System (Hybrid)
echo ========================================
echo.

echo [1/3] Starting .NET API Backend...
cd backend\NotaryAPI
start "NotaryAPI" dotnet run --urls="https://localhost:7001;http://localhost:5001"

echo [2/3] Waiting for API to initialize...
timeout /t 5 /nobreak > nul

echo [3/3] Starting React Frontend...
cd ..\..\frontend
start "ReactApp" npm start

echo.
echo ✅ System Started Successfully!
echo.
echo 🌐 Services:
echo   - .NET API: https://localhost:7001
echo   - React App: http://localhost:3000
echo   - Swagger UI: https://localhost:7001/swagger
echo.
echo 📋 To stop all services, close this window or press Ctrl+C
echo.
pause