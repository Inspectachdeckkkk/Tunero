# 任务栏时钟显示秒数

## 摘要
在任务栏时钟中显示秒数。Microsoft 指出这会消耗更多电量。

## 工作原理
“设置”中提供了“在系统托盘时钟中显示秒数”选项，并提示它会消耗更多电量 [1]。应用会将 ShowSecondsInSystemClock 设置为 1。Microsoft 说明了该开关的作用 [1]，但未公开其背后的注册表值；本应用写入的正是 Windows 自身用于保存该开关状态的值。在真实 Windows 11 26H2 环境中的测试已确认其效果，且撤销操作可将其恢复。

## 为什么可能有帮助
适合需要精确计时的场景，例如查看比赛或抢购何时开始。

## 依据
这是一项个人偏好设置，对帧率或延迟没有影响。

## 权衡与风险
会略微增加功耗，使用电池供电时需要留意 [1]。

## 何时不应使用
在续航至关重要的笔记本电脑上。

## 来源
1. https://support.microsoft.com/en-us/windows/experience/personalization/customize-the-taskbar-in-windows
