@echo off
setlocal
cd /d "%~dp0"
set "cc=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist build mkdir build
"%cc%" /nologo /optimize+ /target:winexe /win32icon:ZenSwipe.ico /out:build\ZenSwipe.exe ZenSwipe.cs Theme.cs Language.cs Version.cs AppPicker.cs || exit /b 1
"%cc%" /nologo /optimize+ /target:winexe /win32icon:ZenSwipe.ico /out:build\ZenSwipePad.exe Pad.cs Touch.cs Theme.cs Language.cs Version.cs AppPicker.cs || exit /b 1
"%cc%" /nologo /optimize+ /target:winexe /win32icon:ZenSwipe.ico /win32manifest:app.manifest /out:ZenSwipeSetup.exe /resource:build\ZenSwipe.exe,ZenSwipe.exe /resource:build\ZenSwipePad.exe,ZenSwipePad.exe /resource:Remove.cmd,Remove.cmd Setup.cs Theme.cs Language.cs Version.cs || exit /b 1
