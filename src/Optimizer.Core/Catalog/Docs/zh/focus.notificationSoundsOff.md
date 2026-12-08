# 关闭通知声音

## 摘要
通知仍会显示，但所有应用都不会再播放提示音。

## 工作原理
在“设置”中可以开启或关闭通知声音 [1]。本应用将全局值 NOC_GLOBAL_SETTING_ALLOW_NOTIFICATION_SOUND 设为 0，从而覆盖所有应用。Microsoft 说明了该开关 [1]，但未公开其背后的注册表值；本应用写入的是 Windows 本身用于该开关的数值。在真实 Windows 11 26H2 上的测试已确认效果，且撤销后即可还原。

## 为什么可能有帮助
在游戏音频或语音聊天时不会被通知声音打断。

## 依据
这属于个人偏好设置，不会影响帧率或延迟。

## 权衡与风险
当你没有注视屏幕时，可能会错过通知。

## 何时不应使用
如果你依赖声音来接收提醒或消息。

## 来源
1. https://support.microsoft.com/en-us/windows/experience/notifications-and-do-not-disturb-in-windows
