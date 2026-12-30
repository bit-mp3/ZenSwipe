![ZenSwipe](banner.svg)

[Русский](../README.md)　·　[English](README.en.md)　·　**简体中文**

### 长按数字小键盘上的数字键启动应用，轻按仍可输入数字。

**[↓ 下载 Windows 11 x64 安装程序](https://github.com/bit-mp3/ZenSwipe/releases/latest/download/ZenSwipeSetup.exe)**　·　[源代码 (.zip)](https://github.com/bit-mp3/ZenSwipe/archive/refs/heads/main.zip)

![ZenSwipe NumPad](panel.zh-CN.png)

可在主面板或安装程序右上角切换语言。ZenSwipe 会记住你的选择。

## 快速上手

1. 运行 **ZenSwipeSetup.exe**，点击 **安装并打开**。仅为当前用户安装，无需管理员权限。开始菜单中会出现 ZenSwipe 快捷方式。
2. 选中数字键，点击 **选择**。按名称搜索应用，或通过 **浏览**选择本地 EXE 文件。按键上会显示应用图标，设置自动保存。
3. 启用数字小键盘后，长按 **0.6 秒**即可启动一次应用。轻按并松开可输入数字。点击 **暂停**可暂时恢复普通输入。

**滑动时不启用数字小键盘** · 在华硕 ASUF1415 触控板上，点击 **更改** 选择应用，勾选底部选项并确认管理员权限请求。触控板将短暂重启，所有用户的原生计算器手势都会关闭。此模式无需更改 CALCULATOR 的默认应用。请让 ZenSwipe 在系统托盘中运行以识别滑动手势。卸载前取消勾选以恢复原有手势。

**启用数字小键盘的华硕原生滑动手势** · 点击 **更改**选择应用。选择“关闭”或“最小化”作为再次滑动时的操作。点击 **设置**，将 **CALCULATOR** 链接的默认应用设为 ZenSwipe，然后从触控板左上角图标处滑动。

**恢复华硕默认模式** · 滑动会再次打开计算器并点亮数字小键盘，长按快捷键将暂停。点击 **恢复 ZenSwipe** 即可重新启用已保存的绑定。如果 Windows 仍将 CALCULATOR 链接发送给 ZenSwipe，程序会将其转交给计算器。卸载前请在 Windows 设置中恢复默认应用。

<details>
<summary>兼容性与限制</summary>

选择器从已打开的窗口、开始菜单快捷方式和已注册应用路径中查找本地 EXE。部分 Microsoft Store 应用可能无法使用。

绑定对所有数字小键盘生效。以管理员身份运行的窗口或使用原始输入的游戏可能表现不同。松开按键前切换窗口会取消本次数字输入。可在面板底部取消勾选登录时自动启动。

原生滑动手势需要驱动程序通过 `calculator:` 链接启动计算器。当前用户的所有此类链接都会启动所选应用。请仅选择可信应用。关闭窗口可能会退出程序。

</details>

<details>
<summary>更新、卸载与构建</summary>

更新前，请从系统托盘菜单选择 **退出**。重新运行安装程序即可保留原有绑定。

卸载前，请将 CALCULATOR 的默认应用恢复为计算器，退出 ZenSwipe，然后运行 `%LOCALAPPDATA%\ZenSwipe\Remove.cmd`。这会删除已保存的绑定。

使用 **Build.cmd** 和 .NET Framework 4.x 编译器从源代码构建。安装程序未进行数字签名。

SHA-256 · ZenSwipeSetup.exe

```
0b422e420395b4e9f8923520289abfffb8523e646ff8c1b53ece6f334f4a56d9
```

</details>
