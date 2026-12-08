# 任务栏：隐藏应用徽章

## 摘要
隐藏任务栏应用图标上的小数字和状态徽章，效果等同于“在任务栏应用上显示徽章”开关。

## 工作原理
任务栏行为包括在任务栏按钮上显示徽章 [1]。本应用将 TaskbarBadges 设为 0。Microsoft 说明了该开关 [1]，但未公开其背后的注册表值；本应用写入的是 Windows 本身用于该开关的数值。在真实 Windows 11 26H2 上的测试已确认效果，且撤销后即可还原。

## 为什么可能有帮助
减少未读计数带来的干扰。

## 依据
这属于个人偏好设置，不会影响帧率或延迟。

## 权衡与风险
你无法一眼看到未读数量。

## 何时不应使用
如果你通过这些计数来留意未读消息。

## 来源
1. https://support.microsoft.com/en-us/windows/experience/personalization/customize-the-taskbar-in-windows
