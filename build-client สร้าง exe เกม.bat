@echo off
setlocal
cd /d "%~dp0"

powershell.exe -NoProfile -Command "if (Get-Process -Name 'Night Camp' -ErrorAction SilentlyContinue) { exit 1 }"
if errorlevel 1 goto :client_running

powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0build-client.ps1"
if errorlevel 1 goto :build_failed

echo.
echo Build completed:
echo %~dp0Build\Night Camp\Night Camp.exe
pause
exit /b 0

:client_running
echo.
echo Close Night Camp before building so the EXE can be replaced.
pause
exit /b 1

:build_failed
set "BUILD_EXIT_CODE=%ERRORLEVEL%"
echo.
echo Build failed with exit code %BUILD_EXIT_CODE%.
pause
exit /b %BUILD_EXIT_CODE%
