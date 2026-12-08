# 任务栏：关闭角落显示桌面

## 摘要
点击任务栏最右侧角落时不再最小化所有窗口。

## 工作原理
任务栏行为中包含“选择任务栏的远角以显示桌面”开关 [1]。本应用会将 TaskbarSd 设置为 0。Microsoft 说明了该开关的作用 [1]，但未公开其背后的注册表值；本应用写入的正是 Windows 自身用于保存该开关状态的值。在真实 Windows 11 26H2 环境中的测试已确认其效果，且撤销操作可将其恢复。

## 为什么可能有帮助
误点屏幕角落时不会再意外最小化你的游戏或工作窗口。

## 依据
这是一项个人偏好设置，对帧率或延迟没有影响。

## 权衡与风险
可以改用 Windows + D 快捷键来显示桌面。

## 何时不应使用
如果你习惯通过点击角落来回到桌面。

## 来源
1. https://support.microsoft.com/en-us/windows/experience/personalization/customize-the-taskbar-in-windows
