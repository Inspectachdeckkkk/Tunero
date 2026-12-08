# Windows 与应用使用深色模式

## 摘要
将 Windows 及遵循系统设置的应用切换为深色模式，效果等同于“设置 > 个性化 > 颜色 > 选择模式 > 深色”。

## 工作原理
Windows 为系统和应用程序提供了浅色和深色两种颜色模式 [1]。应用会将 AppsUseLightTheme 和 SystemUsesLightTheme 设置为 0，并通知正在运行的程序设置已更改。Microsoft 说明了该开关的作用 [1]，但未公开其背后的注册表值；本应用写入的正是 Windows 自身用于保存该开关状态的值。在真实 Windows 11 26H2 环境中的测试已确认其效果，且撤销操作可将其恢复。

## 为什么可能有帮助
在较暗的环境中对眼睛更友好，也更契合深色风格的游戏启动器。

## 依据
这是一项个人偏好设置，对帧率或延迟没有影响。

## 权衡与风险
部分较旧的程序仍会保持浅色外观。

## 何时不应使用
如果你更喜欢浅色模式。

## 来源
1. https://support.microsoft.com/en-us/windows/experience/personalization/personalize-your-colors-in-windows
