# 禁止 Store 应用访问个人数据

## 摘要
拒绝 Store 应用访问账户信息、联系人、日历、通话记录、电子邮件、消息、任务以及其他应用的诊断信息。

## 工作原理
针对这些数据类型的应用隐私策略（例如“允许 Windows 应用访问联系人”）会被设为“强制拒绝”[1][2]。桌面程序（Discord、Steam、浏览器）不受影响；摄像头和麦克风权限保持原样。

## 为什么可能有帮助
减少离开此电脑的数据。对性能没有可测量的影响。

## 依据
隐私设置；不会改变帧率或延迟。

## 权衡与风险
使用这些数据类型的 Store 应用将无法读取它们，且“设置”中的相关开关将被锁定。已打开的应用需要重启才能识别该更改 [1]。Windows 邮件、日历和人脉应用已不再受支持 [3]。

## 何时不应使用
如果你使用的 Store 应用需要访问你的联系人、日历、电子邮件或消息。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-privacy
2. https://learn.microsoft.com/en-us/windows/privacy/manage-connections-from-windows-operating-system-components-to-microsoft-services
3. https://support.microsoft.com/en-us/office/windows-mail-calendar-and-people-become-outlook-773ecb94-5b16-4155-96e1-bc9afdc08e31
