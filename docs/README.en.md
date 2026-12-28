![ZenSwipe](banner.svg)

[Русский](../README.md)　·　**English**　·　[简体中文](README.zh-CN.md)

### Hold a NumPad digit to launch an app. Tap to type as usual.

**[↓ Download for Windows 11 x64](https://github.com/bit-mp3/ZenSwipe/raw/refs/heads/main/ZenSwipeSetup.exe)**　·　[Source (.zip)](https://github.com/bit-mp3/ZenSwipe/archive/refs/heads/main.zip)

![ZenSwipe NumPad](panel.png)

## Quick start

1. Run **ZenSwipeSetup.exe** and select **Установить и открыть**. This installs for your account and adds a Start menu shortcut. No administrator rights required.
2. Select a digit, click **Выбрать**, then search by name or browse with **Обзор**. The app icon appears on the key. Changes save immediately.
3. With NumPad enabled, hold for **600 ms** to launch once. A tap types the digit on release. **Пауза** temporarily restores normal input.

**ASUS NumberPad swipe** · Click **Изменить** to choose an app. Select Yes to close on the next swipe or No to minimize. Click **Параметры**, assign ZenSwipe to **CALCULATOR**, and swipe from the top-left icon.

<details>
<summary>Compatibility and limits</summary>

The app UI is in Russian. The picker finds local EXEs from open windows, Start shortcuts and registered app paths. Some Store apps are unavailable.

Bindings apply to all numeric keypads. Elevated windows and raw-input games may behave differently. A tap is dropped if focus changes before release. Disable sign-in startup with the checkbox at the bottom.

Swipe support requires drivers that open `calculator:` links. All such links in your account will open the chosen app. Choose trusted apps only. Closing a window can exit the app.

</details>

<details>
<summary>Update, uninstall and build</summary>

Exit via **Выход** in the tray before updating. Run setup again to keep your bindings.

To uninstall, restore Calculator for CALCULATOR, exit ZenSwipe and run `%LOCALAPPDATA%\ZenSwipe\Remove.cmd`. This removes your bindings.

Build from source with **Build.cmd** and the .NET Framework 4.x compiler. The installer is unsigned.

SHA-256 · ZenSwipeSetup.exe

```
e4a6999919844e5ceb4c3c1806229dc9bb5cbf1f885856c8ddf34a47f11279e2
```

</details>
