@echo off
chcp 65001 >nul
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0CONFIGURAR_OPENCODE.ps1"
echo.
pause
