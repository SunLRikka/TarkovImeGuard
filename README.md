# TarkovImeGuard

《逃离塔科夫》在 Windows 上操作时偶尔会弹出中文输入框。这个可选助手会尝试关闭游戏窗口的中文输入法，减少移动按键进入输入框的情况。

## 使用

1. 从 [发布页](https://github.com/SunLRikka/TarkovImeGuard/releases/latest) 下载 `TarkovImeGuard.exe`。需要 Windows x64 和 .NET Framework 4.5 或以上版本。程序未签名，可用 `Get-FileHash .\TarkovImeGuard.exe` 与同一版本的 `SHA256SUMS.txt` 核对。
2. 双击运行，保留控制台窗口。按 Ctrl+C 或关闭窗口即可退出。通过林瞳阳地图下载并启用时，由地图启动和停止助手，无需再手动打开。
3. 需要在隐藏指针的游戏界面输入中文时，请先关闭助手。退出只会停止后续检查，已切换的输入状态可用自己的输入法快捷键切回。

## 工作范围

每隔约 350 毫秒检查一次前台进程、指针可见性和键盘布局。前台为 `EscapeFromTarkov.exe`、指针隐藏、布局为中文且输入法处于打开状态时，助手向该进程的默认 IME 窗口发送关闭请求。助手不读游戏内存、不注入、不模拟按键，不记录输入内容，也不联网。

部分输入法不支持 Windows 的 IME 控制消息，游戏与助手权限不同时请求也可能无效。项目与游戏开发商无关联。发布前的自动测试使用模拟条件，未在真实战局验证不同输入法的兼容性。

## 构建与检查

在项目目录运行 `powershell -NoProfile -File .\build.ps1`，产物位于 `dist`。构建脚本使用 Windows 自带的 .NET Framework C# 编译器。

- `--self-test` 检查模拟条件，不访问窗口。
- `--license` 显示嵌入的许可文本。
- `--stdio` 用于桌面应用接入。启动时输出 `ready`，收到一行 `check` 执行一次检查并再次输出 `ready`。输入结束或收到其他命令即退出。

## 许可

[MIT + NO CLAUDE（MITNC-1.0）](LICENSE)，标识符为 `LicenseRef-MITNC-1.0`。
