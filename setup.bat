@echo off
chcp 65001 >nul
title ASA Institute — Setup

echo.
echo  ASA Institute - First Setup
echo  ============================
echo.

:: شغّل Python script يتعامل مع المسارات العربية صح
python "%~dp0setup_db.py"

if %errorlevel% neq 0 (
    echo.
    echo [ERROR] فشل الـ Setup - اقرأ الرسالة فوق
    pause
    exit /b 1
)

echo.
echo  Setup اكتمل - شغّل start.bat دلوقتي
echo.
pause
