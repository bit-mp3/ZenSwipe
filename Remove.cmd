@echo off
echo Exit ZenSwipe from the system tray before uninstalling. Running apps cannot be removed. & echo First restore Calculator as the CALCULATOR default in Windows Settings.
reg query "HKLM\SYSTEM\CurrentControlSet\Services\AsusNumpadPTP\Parameters\APSettingParameters" /v COMMONFEATURE_00 2>nul | findstr /i "0x0$" >nul
if not errorlevel 1 (
 echo Turn off swipe without NumberPad in ZenSwipe first to restore the ASUS gesture.
 pause
 exit /b 1
)
choice /m "Remove ZenSwipe and its saved target"
if errorlevel 2 exit /b
reg delete "HKCU\Software\RegisteredApplications" /v ZenSwipe /f
reg delete "HKCU\Software\ZenSwipe\Capabilities" /f
reg delete "HKCU\Software\Classes\ZenSwipe.App" /f
del "%LOCALAPPDATA%\ZenSwipe\ZenSwipe.exe"
if exist "%LOCALAPPDATA%\ZenSwipe\stock.txt" del "%LOCALAPPDATA%\ZenSwipe\stock.txt"
del "%LOCALAPPDATA%\ZenSwipe\target.txt"
reg delete "HKCU\Software\Microsoft\Windows\CurrentVersion\Run" /v ZenSwipePad /f
del "%LOCALAPPDATA%\ZenSwipe\ZenSwipePad.exe"
del "%LOCALAPPDATA%\ZenSwipe\digits.txt"
del "%APPDATA%\Microsoft\Windows\Start Menu\Programs\ZenSwipe.lnk"
if /i "%~dp0"=="%LOCALAPPDATA%\ZenSwipe\" (del "%~f0" & exit /b)
if exist "%LOCALAPPDATA%\ZenSwipe\Remove.cmd" del "%LOCALAPPDATA%\ZenSwipe\Remove.cmd"
rmdir "%LOCALAPPDATA%\ZenSwipe"
