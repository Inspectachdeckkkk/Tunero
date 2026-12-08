# Microsoft Edge：关闭启动增强和后台模式

## 摘要
阻止 Microsoft Edge 在登录时启动，以及在最后一个窗口关闭后继续在后台运行。在你不使用 Edge 时释放内存和处理器时间。

## 工作原理
两项已记录的 Edge 策略 [1][2]：启动增强（StartupBoostEnabled）会在登录时启动 Edge 进程，并在最后一个窗口关闭后于后台重新启动它们；后台模式（BackgroundModeEnabled）会让 Edge 在关闭后继续运行。本应用会将这两项都设为关闭。Edge 会在运行期间应用这些策略更改。

## 为什么可能有帮助
在没有打开任何窗口时运行的 Edge 进程会占用内存和部分处理器时间，在玩游戏和使用电池期间也是如此。在内存较小的电脑上，这样能为你正在使用的应用留出更多内存。

## 依据
这两项策略均由 Microsoft 官方记录 [1][2]。在未设置这些策略时，启动增强可能处于开启或关闭状态（取决于配置），而后台模式默认关闭（除非你手动开启）[1][2]。空闲进程占用多少内存取决于已安装的扩展程序和打开的会话。

## 权衡与风险
登录后首次打开 Edge 窗口的速度会略微变慢。Edge 关闭后，扩展程序和 Web 应用将不再继续运行。由于这些设置通过策略生效，Edge 会在其菜单和设置中提示“由你的组织管理”；“撤销”即可移除这些策略。

## 何时不应使用
如果你每次登录后都会立刻打开 Edge 并希望它尽可能快地启动，或者你依赖在 Edge 关闭后仍需运行的扩展程序。

## 来源
1. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies/startupboostenabled
2. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies/backgroundmodeenabled
