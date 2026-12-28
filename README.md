# ZenSwipe

Toggle a Windows desktop app with the calculator swipe on a compatible ASUS NumberPad. ZenSwipe runs only when Windows opens a `calculator:` link. It does not monitor gestures or run at startup.

## Setup

1. Extract the source ZIP on Windows 11 x64 with the .NET Framework 4.x compiler installed.
2. Run **Install.cmd** as a normal user. It builds the launcher locally, then asks you to select a trusted desktop EXE.
3. Choose **No** to minimize on the second swipe, or **Yes** to request a normal window close. For Telegram Desktop enable minimize to tray on close in Telegram first.
4. Under **Settings → Apps → Default apps → ZenSwipe**, set **CALCULATOR** to ZenSwipe.
5. Swipe from the upper-left NumberPad icon. Repeat to hide the window. Run **Configure.cmd** anytime to change the target or behavior.

## Scope

All calculator: links in this Windows account use the selected app, including links from other programs. Incoming link contents are ignored. Choose an app that is safe to launch this way. Calculator is still available from Start. Drivers that launch Calculator directly are unsupported.

Tested with Telegram Desktop on a Zenbook UX3405CA. The first matching visible main window is used. Multi-window apps, elevated programs, Store apps and launchers may behave differently. For a hidden app, ZenSwipe starts its EXE again, which can create another instance. Close mode can exit the app.

## Restore

Select Calculator for CALCULATOR in Windows Default apps before removing ZenSwipe. Run **Remove.cmd** to remove this installer's per-user registration and local settings.

## По-русски

Распакуйте архив, запустите **Install.cmd**, выберите доверенный файл .exe. Для повторного свайпа «Нет» сворачивает окно, «Да» закрывает его как кнопка ×. Приложение может завершиться. В параметрах Windows назначьте ZenSwipe для ссылок CALCULATOR. Меняйте приложение через **Configure.cmd**. Чтобы вернуть исходное поведение, назначьте «Калькулятор» для CALCULATOR и запустите **Remove.cmd**.
