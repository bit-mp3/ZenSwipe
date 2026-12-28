@echo off
setlocal
set "dir=%LOCALAPPDATA%\ZenSwipe"
if not exist "%dir%" mkdir "%dir%"
"%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /out:"%dir%\ZenSwipe.exe" "%~dp0ZenSwipe.cs" || (pause & exit /b 1)
"%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /out:"%dir%\ZenSwipePad.exe" "%~dp0Pad.cs" || (pause & exit /b 1)
start "" "%dir%\ZenSwipePad.exe"
if not exist "%dir%\target.txt" start "" /wait "%dir%\ZenSwipe.exe" /configure
if not exist "%dir%\target.txt" exit /b 1
reg add "HKCU\Software\ZenSwipe\Capabilities" /v ApplicationName /d ZenSwipe /f
reg add "HKCU\Software\ZenSwipe\Capabilities" /v ApplicationDescription /d "Toggle a desktop application" /f
reg add "HKCU\Software\ZenSwipe\Capabilities\URLAssociations" /v calculator /d ZenSwipe.App /f
reg add "HKCU\Software\Classes\ZenSwipe.App" /ve /d ZenSwipe /f
reg add "HKCU\Software\Classes\ZenSwipe.App" /v "URL Protocol" /d "" /f
reg add "HKCU\Software\Classes\ZenSwipe.App\shell\open\command" /ve /d "\"%dir%\ZenSwipe.exe\"" /f
reg add "HKCU\Software\RegisteredApplications" /v ZenSwipe /d "Software\ZenSwipe\Capabilities" /f
start "" "ms-settings:defaultapps?registeredAppUser=ZenSwipe"

