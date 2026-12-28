@echo off
echo Exit ZenSwipe from the system tray before uninstalling. Running apps cannot be removed. & echo First restore Calculator as the CALCULATOR default in Windows Settings.
choice /m "Remove ZenSwipe and its saved target"
if errorlevel 2 exit /b
reg delete "HKCU\Software\RegisteredApplications" /v ZenSwipe /f
reg delete "HKCU\Software\ZenSwipe\Capabilities" /f
reg delete "HKCU\Software\Classes\ZenSwipe.App" /f
del "%LOCALAPPDATA%\ZenSwipe\ZenSwipe.exe"
del "%LOCALAPPDATA%\ZenSwipe\target.txt"
reg delete "HKCU\Software\Microsoft\Windows\CurrentVersion\Run" /v ZenSwipePad /f
del "%LOCALAPPDATA%\ZenSwipe\ZenSwipePad.exe"
del "%LOCALAPPDATA%\ZenSwipe\digits.txt"
rmdir "%LOCALAPPDATA%\ZenSwipe"

