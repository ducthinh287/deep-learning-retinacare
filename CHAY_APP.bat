@echo off
title Khoi dong He thong Hospital Eye Care AI

echo ===================================================
echo   DANG KHOI DONG HE THONG HOSPITAL EYE CARE AI
echo ===================================================
echo.

echo [1/2] Dang bat AI Service (VGG-16 Model tren cong 8000)...
start "AI Service (FastAPI VGG-16)" cmd /k "cd /d "%~dp0ai_service" && python main.py"

echo [2/2] Dang nap Model VGG-16, vui long cho trong giay lat...
timeout /t 4 /nobreak >nul

echo Dang mo Giao dien Windows Forms...
cd /d "%~dp0HospitalApp\Hospital.GUI\bin\Debug"
start "" "Hospital.GUI.exe"

echo.
echo He thong da san sang!
timeout /t 2 /nobreak >nul
exit
