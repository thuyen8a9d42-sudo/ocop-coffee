@echo off
echo Tat cac process dotnet cu...
taskkill /f /im dotnet.exe >nul 2>&1
timeout /t 2 /nobreak >nul

echo Dang khoi dong OCOP COFFEE (chia se LAN)...
cd /d %~dp0
dotnet run --launch-profile lan
pause
