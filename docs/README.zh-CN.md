![ZenSwipe](banner.svg)

[Русский](../README.md)　·　[English](README.en.md)　·　**简体中文**

### 长按数字小键盘上的数字键启动应用，轻按仍可输入数字。

**[↓ 下载 Windows 11 x64 安装程序](https://github.com/bit-mp3/ZenSwipe/raw/refs/heads/main/ZenSwipeSetup.exe)**　·　[源代码 (.zip)](https://github.com/bit-mp3/ZenSwipe/archive/refs/heads/main.zip)

![ZenSwipe NumPad](panel.png)

## 快速上手

1. 运行 **ZenSwipeSetup.exe**，点击 **Установить и открыть**（安装并打开）。仅为当前用户安装，无需管理员权限。开始菜单中会出现 ZenSwipe 快捷方式。
2. 选中数字键，点击 **Выбрать**（选择）。按名称搜索应用，或通过 **Обзор**（浏览）选择本地 EXE 文件。按键上会显示应用图标，设置自动保存。
3. 启用数字小键盘后，长按 **0.6 秒**即可启动一次应用。轻按并松开可输入数字。点击 **Пауза**（暂停）可暂时恢复普通输入。

**华硕 NumberPad 滑动手势** · 点击 **Изменить**（更改）选择应用。选择“是”可在再次滑动时关闭窗口，选择“否”则最小化。点击 **Параметры**（设置），将 **CALCULATOR** 链接的默认应用设为 ZenSwipe，然后从触控板左上角图标处滑动。

<details>
<summary>兼容性与限制</summary>

软件界面为俄语。选择器从已打开的窗口、开始菜单快捷方式和已注册应用路径中查找本地 EXE。部分 Microsoft Store 应用可能无法使用。

绑定对所有数字小键盘生效。以管理员身份运行的窗口或使用原始输入的游戏可能表现不同。松开按键前切换窗口会取消本次数字输入。可在面板底部取消勾选登录时自动启动。

滑动手势需要驱动程序通过 `calculator:` 链接启动计算器。当前用户的所有此类链接都会启动所选应用。请仅选择可信应用。关闭窗口可能会退出程序。

</details>

<details>
<summary>更新、卸载与构建</summary>

更新前，请从系统托盘菜单选择 **Выход**（退出）。重新运行安装程序即可保留原有绑定。

卸载前，请将 CALCULATOR 的默认应用恢复为计算器，退出 ZenSwipe，然后运行 `%LOCALAPPDATA%\ZenSwipe\Remove.cmd`。这会删除已保存的绑定。

使用 **Build.cmd** 和 .NET Framework 4.x 编译器从源代码构建。安装程序未进行数字签名。

SHA-256 · ZenSwipeSetup.exe

```
e4a6999919844e5ceb4c3c1806229dc9bb5cbf1f885856c8ddf34a47f11279e2
```

</details>
