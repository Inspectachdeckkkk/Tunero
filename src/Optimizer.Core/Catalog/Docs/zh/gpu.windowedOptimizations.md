# 窗口化游戏优化

## 摘要
让采用窗口化或无边框模式的较旧 DirectX 10 和 11 游戏使用翻转演示模式，从而通常能降低延迟。

## 工作原理
较旧的游戏使用“blt”模式呈现帧，桌面合成器会复制每一帧。开启此设置后，Windows 会将其升级为翻转模式，直接将帧交给显示器而无需额外复制 [1][2]。本应用会在你的 DirectX 设置中写入 SwapEffectUpgradeEnable=1，并保留你的其他值。Microsoft 对该开关进行了说明 [1][2]，但并未公开其背后的注册表值；本应用写入的是 Windows 本身用于该开关的值。两篇独立教程证实该值会开启此开关 [3][4]。

## 为什么可能有帮助
窗口化和无边框游戏可跳过额外复制步骤，从而降低帧延迟 [2]。

## 依据
Microsoft 记录了从 blt 模式切换到翻转模式的机制，并指出翻转模式通常能带来更低的延迟，但未给出具体数值 [1][2]。已经使用翻转模式的游戏（包括所有 DirectX 12 游戏）不会发生变化 [1]。

## 权衡与风险
Microsoft 指出，当帧率高于刷新率时，翻转模式可能导致画面撕裂；使用帧率限制、垂直同步或可变刷新率显示器可避免此问题 [1]。如果个别游戏出现问题，你可以在“设置 > 系统 > 屏幕 > 显示卡”中将其排除 [2]。

## 何时不应使用
当“自动 HDR”处于开启状态时，Windows 会强制开启此功能，此时无需再进行更改 [2]。

## 来源
1. https://devblogs.microsoft.com/directx/updates-in-graphics-and-gaming/
2. https://support.microsoft.com/en-us/topic/3f006843-2c7e-4ed0-9a5e-f9389e535952
3. https://www.elevenforum.com/t/turn-on-or-off-optimizations-for-windowed-games-in-windows-11.4943/
4. https://www.thewindowsclub.com/enable-optimizations-for-windowed-games-in-windows
