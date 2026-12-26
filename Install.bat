@echo off
setlocal EnableExtensions DisableDelayedExpansion
title Vice City Real Badges 2.4 - Complete Badge Edition
set "APP=%~dp0Vice City Real Badges.exe"
if not exist "%APP%" goto missing
if /i "%~1"=="--check" goto check
start "" "%APP%"
if errorlevel 1 goto failed
exit /b 0
:check
start "" /wait "%APP%" --check
if errorlevel 1 (
    echo Package or window verification failed. Extract the entire release ZIP again.
    exit /b 1
)
echo Package verified. Setup window verified.
exit /b 0
:missing
echo Vice City Real Badges.exe is missing.
:failed
echo Extract the entire ZIP. Keep the launcher and Data in the same folder.
if /i "%~1"=="--check" exit /b 1
pause
exit /b 1
