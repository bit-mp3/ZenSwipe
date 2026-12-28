@echo off
call "%~dp0Build.cmd" || (pause & exit /b 1)
start "" "%~dp0ZenSwipeSetup.exe"
