# 为较旧的全屏游戏开启可变刷新率

## 摘要
让 G-SYNC、FreeSync 或 Adaptive-Sync 显示器在本身不支持该功能的 DirectX 11 全屏游戏中随帧率同步变化。默认关闭。

## 工作原理
可变刷新率（VRR）允许支持该技术的显示器（包括 AMD FreeSync、NVIDIA G-SYNC 和 VESA DisplayPort Adaptive-Sync）将其刷新率动态调整为匹配帧率 [1]。Windows 设置中的“可变刷新率”可为本身不原生支持 VRR 的 DirectX 11 全屏游戏启用此功能 [1]。该功能默认关闭，且仅在具备所需驱动程序和兼容 VRR 的显示器时才会显示 [2]。本应用会向 DirectXUserGlobalSettings 添加 VRROptimizeEnable=1，并保留该值中的其他条目。Microsoft 未在文档中说明该开关背后的注册表值；教程 [2] 展示了该开关实际写入的值。在真实 Windows 环境下测试确认效果之前，此优化项标记为预览状态。

## 为什么可能有帮助
当帧率低于刷新率时，显示器会等待下一帧，而不是显示撕裂或重复的画面。

## 依据
Microsoft 说明了该设置的作用 [1]；实际可测的收益取决于具体游戏和显示器，因此影响因情况而异。显示器和显卡驱动程序的 VRR 模式也必须同时开启。

## 权衡与风险
如果没有支持 VRR 的显示器和驱动程序，该设置不会产生任何变化 [2]。已经原生支持 VRR 的游戏不受影响 [1]。

## 何时不应使用
如果你的显示器不支持 VRR，或你只玩自身已支持 VRR 的游戏。

## 来源
1. https://devblogs.microsoft.com/directx/navigating-the-redesigned-graphics-settings-page/
2. https://www.elevenforum.com/t/enable-or-disable-variable-refresh-rate-for-games-in-windows-11.12052/
