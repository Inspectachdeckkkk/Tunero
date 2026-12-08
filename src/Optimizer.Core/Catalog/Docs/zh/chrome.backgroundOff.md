# Google Chrome：关闭后台模式

## 摘要
Chrome 不再在登录时启动，并在你关闭最后一个窗口后停止运行。在不使用 Chrome 时释放内存。

## 工作原理
在后台模式下，Chrome 进程会在登录 Windows 时启动，并在最后一个窗口关闭后继续运行，以保持后台应用和会话处于活动状态 [1]。将策略 BackgroundModeEnabled 设为关闭后，后台模式即被禁用，且用户无法开启 [1]。即使在未加入域的电脑上，Chrome 也会从 HKLM\SOFTWARE\Policies\Google\Chrome 读取该策略 [2]。

## 为什么可能有帮助
没有窗口的 Chrome 进程仍会占用内存和部分处理器时间，在游戏期间和电池供电时也不例外。

## 依据
这是一项有文档记录的 Chrome 策略 [1]。未设置该策略时，后台模式默认关闭，但可在 Chrome 设置中开启 [1]；进程占用的内存量取决于应用和扩展程序。

## 权衡与风险
关闭 Chrome 后，Chrome 应用和扩展程序将不再运行。由于这些属于策略设置，Chrome 会显示“由你的组织管理”，且相应设置会被锁定。“撤销”可移除这些策略。

## 何时不应使用
如果你需要在关闭 Chrome 后继续依赖 Chrome 应用或通知。

## 来源
1. https://chromeenterprise.google/policies/#BackgroundModeEnabled
2. https://support.google.com/chrome/a/answer/9131254?hl=en
