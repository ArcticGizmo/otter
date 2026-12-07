@echo off
setlocal
cd /d "%~dp0"

:: Otter allows one instance at a time, so a running copy (installed or a previous dev run) would make
:: this one exit with "Otter is already running". Offer to close it first.
tasklist /fi "imagename eq Otter.exe" 2>nul | find /i "Otter.exe" >nul
if %ERRORLEVEL% equ 0 (
    choice /m "Otter is already running. Close it and start the dev build"
    if errorlevel 2 exit /b 0
    taskkill /im Otter.exe >nul 2>&1
    timeout /t 2 /nobreak >nul
    rem A tray app has no main window to receive the polite close request, so it usually needs forcing.
    tasklist /fi "imagename eq Otter.exe" 2>nul | find /i "Otter.exe" >nul && taskkill /f /im Otter.exe >nul
)

dotnet run --project src\Otter.csproj -c Debug %*
