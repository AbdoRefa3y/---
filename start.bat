@echo off
title ASA Institute

echo.
echo  ASA Institute - Starting...
echo  ============================
echo.

:: شغّل الـ API
echo [1/3] Starting API on localhost:5000 ...
start "ASA API" cmd /k "dotnet run --project "%~dp0backend\ASAInstitute.API\ASAInstitute.API.csproj""

echo     Waiting for API to start (20 seconds)...
"%SystemRoot%\System32\timeout.exe" /t 20 /nobreak >nul

:: شغّل Frontend
echo [2/3] Starting Frontend on localhost:3000 ...
start "ASA Frontend" cmd /k "cd /d "%~dp0frontend" && python -m http.server 3000"

"%SystemRoot%\System32\timeout.exe" /t 2 /nobreak >nul

:: حط البيانات التجريبية تلقائياً (لو مش موجودة)
echo [3/3] Seeding database...
curl -s http://localhost:5000/api/seed > nul 2>&1

:: افتح المتصفح
start http://localhost:3000

echo.
echo  Done! System is running.
echo  Frontend : http://localhost:3000
echo  API      : http://localhost:5000
echo  Swagger  : http://localhost:5000/swagger
echo.
pause >nul
