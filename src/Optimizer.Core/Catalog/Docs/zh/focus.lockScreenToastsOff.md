# 不在锁屏界面上显示应用通知

## 摘要
应用将无法再在锁屏界面上显示通知，从而避免电脑锁定时被他人看到消息预览。

## 工作原理
策略“关闭锁屏界面上的 Toast 通知”（NoToastApplicationNotificationOnLockScreen = 1）会阻止应用程序在锁屏界面上弹出 Toast 通知 [1]。

## 为什么可能有帮助
处于你锁屏电脑旁的人无法看到消息预览。

## 依据
属于有文档记录的 Windows 策略 [1]。对帧率或延迟没有影响。

## 权衡与风险
只有在登录后才能看到新消息。

## 何时不应使用
如果你希望在不解锁的情况下查看通知。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-admx-wpn
