# 开始菜单：关闭账户通知

## 摘要
停止在“开始”菜单的个人头像上显示账户提示，例如备份设备、云存储或订阅提醒。适用于 Pro 及以上版本。

## 工作原理
策略“关闭‘开始’菜单中的账户通知”（Turn off account notifications in Start）可阻止 Windows 在“开始”菜单的用户磁贴上显示 Microsoft 账户和本地用户的通知 [1]。这些通知包括重新登录、备份设备、管理云存储，或管理 Microsoft 365 或 Xbox 订阅的提示 [1]。本应用会在用户策略键中将 DisableAccountNotifications 设为 1。

## 为什么可能有帮助
减少“开始”菜单中推广账户、备份或订阅的提示。

## 依据
Microsoft 为自 Windows 11 24H2 起的 Pro、Enterprise 和 Education 版本记录了此策略 [1]。它对帧率或延迟没有影响。

## 权衡与风险
你可能会错过重要提示，例如账户需要登录。你仍可通过“设置”和应用本身收到这些通知。

## 何时不应使用
如果你依赖这些提醒（例如用于备份提醒）。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-notifications
