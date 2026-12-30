![ZenSwipe](banner.svg)

[Русский](../README.md)　·　**English**　·　[简体中文](README.zh-CN.md)

### Hold a NumPad digit to launch an app. Tap to type as usual.

**[↓ Download for Windows 11 x64](https://github.com/bit-mp3/ZenSwipe/releases/latest/download/ZenSwipeSetup.exe)**　·　[Source (.zip)](https://github.com/bit-mp3/ZenSwipe/archive/refs/heads/main.zip)

![ZenSwipe NumPad](panel.en.png)

Use the language menu at the top right of the panel or installer. ZenSwipe remembers your choice.

## Quick start

1. Run **ZenSwipeSetup.exe** and select **Install and open**. This installs for your account and adds a Start menu shortcut. No administrator rights required.
2. Select a digit, click **Choose**, then search by name or browse with **Browse**. The app icon appears on the key. Changes save immediately.
3. With NumPad enabled, hold for **600 ms** to launch once. A tap types the digit on release. **Pause** temporarily restores normal input.

**Swipe without NumberPad** · On the ASUS ASUF1415 touchpad, select an app with **Change**, tick the bottom checkbox and approve the administrator prompt. The touchpad restarts briefly. You can leave CALCULATOR unchanged in this mode. This disables the native calculator gesture for all users. Keep ZenSwipe running in the tray to recognize the same swipe locally. Turn the option off before uninstalling to restore the original gesture.

**Standard ASUS swipe with NumberPad** · Click **Change** to choose an app. Choose **Close** or **Minimize** for the next swipe. Click **Settings**, assign ZenSwipe to **CALCULATOR**, and swipe from the top-left icon.

**Restore ASUS mode** · Swipe to open Calculator and light up NumberPad again. Digit shortcuts are suspended. Select **Resume ZenSwipe** to use your saved bindings again. If Windows still sends CALCULATOR links to ZenSwipe, it forwards them to Calculator. Restore the Windows default before uninstalling.

<details>
<summary>Compatibility and limits</summary>

The picker finds local EXEs from open windows, Start shortcuts and registered app paths. Some Store apps are unavailable.

Bindings apply to all numeric keypads. Elevated windows and raw-input games may behave differently. A tap is dropped if focus changes before release. Disable sign-in startup with the checkbox at the bottom.

The standard swipe requires drivers that open `calculator:` links. All such links in your account will open the chosen app. Choose trusted apps only. Closing a window can exit the app.

</details>

<details>
<summary>Update, uninstall and build</summary>

Exit via **Exit** in the tray before updating. Run setup again to keep your bindings.

To uninstall, restore Calculator for CALCULATOR, exit ZenSwipe and run `%LOCALAPPDATA%\ZenSwipe\Remove.cmd`. This removes your bindings.

Build from source with **Build.cmd** and the .NET Framework 4.x compiler. The installer is unsigned.

SHA-256 · ZenSwipeSetup.exe

```
0b422e420395b4e9f8923520289abfffb8523e646ff8c1b53ece6f334f4a56d9
```

</details>
