# 开启游戏模式

## 摘要
确保 Windows 游戏模式已开启。它会为正在运行的游戏提供优先权，并在你游玩时阻止 Windows Update 安装驱动程序和弹出重启提示。

## 工作原理
当游戏模式检测到游戏时，Windows 会优先为其分配硬件资源访问权 [2]，并暂缓 Windows Update 的驱动程序安装和重启通知 [1]。自 2018 年 10 月更新起，它默认对所有游戏开启，并在“设置”中提供一个开关 [1]。如果它曾被关闭，本应用会使用该开关背后的注册表值将其重新开启；Microsoft 未单独公开这些数值。当游戏模式开启且有游戏运行时，Windows 还会切换到“GameMode”处理器电源配置方案，PC 厂商可对其调优 [3]。

## 为什么可能有帮助
减少游玩期间后台任务和更新提示带来的干扰。Microsoft 表示这可能带来更稳定的帧率（FPS 波动更小） [1]。在配备双 CCD 的 Ryzen 9 X3D 处理器（7900X3D、7950X3D、9900X3D、9950X3D）上，AMD 要求开启游戏模式并安装 Xbox Game Bar，因为其驱动程序需要依赖它们将游戏保留在带有额外缓存的 CCD 上 [4]。

## 依据
Microsoft 指出，玩家可能会看到游戏性能提升且帧率波动减小，具体取决于游戏和系统，并未给出具体数字 [1]。对于双 CCD X3D 处理器，TechSpot 展示了该调度失效时的表现：未安装所需更新的 7950X3D 在所有测试游戏中都慢于 7950X，而在 Factorio 中一旦游戏运行在缓存 CCD 上，性能提升了近 80% [5]。这测量的是整条链路（BIOS、芯片组驱动程序、游戏模式、Game Bar），而非单独的游戏模式，因此在这类处理器上的效果评级为视情况而定。

## 权衡与风险
极少数情况下，某些游戏在开启游戏模式时表现更差；届时可以再次将其关闭。

## 何时不应使用
建议保持开启。仅当某款游戏开启后运行表现变差时再将其关闭。

## 来源
1. https://news.xbox.com/en-us/2018/10/02/latest-october-2018-windows-update-gaming-features-3/
2. https://learn.microsoft.com/en-us/previous-versions/windows/desktop/gamemode/game-mode-portal
3. https://learn.microsoft.com/en-us/windows-hardware/customize/power-settings/configure-processor-power-management-options
4. https://www.tomshardware.com/news/amd-ryzen-7000x3d-install-guide
5. https://www.techspot.com/review/2636-amd-ryzen-9-7950x3d/
