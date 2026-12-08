# 关闭应用弹窗通知

## 摘要
应用将无法再显示弹窗通知（toast），因此聊天应用的消息不会再弹出。Windows 系统通知不受影响。

## 工作原理
策略“关闭 toast 通知”（NoToastApplicationNotification = 1）会阻止应用程序发起 toast 通知 [1]。Windows 系统功能和任务栏通知气球不受影响，且无需重启 [1]。

## 为什么可能有帮助
在游戏、视频或演示文稿上方不会出现弹窗，即便是不遵循勿扰模式的应用也是如此。

## 依据
这是一项有文档记录的 Windows 策略 [1]。Windows 在全屏游戏中已经会拦截许多通知；此策略会在所有场景下将其彻底关闭。

## 权衡与风险
在主动查看之前，你会错过消息、提醒和下载通知。设置 > 系统 > 通知 中的开关会被锁定。

## 何时不应使用
如果你依赖聊天、邮件或日历应用的通知；使用勿扰模式是更温和的选择。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-admx-wpn
