# Windows 应用：禁用语音激活

## 摘要
Windows 应用（来自 Microsoft Store 的应用及其他打包应用）将无法再通过语音启动，在锁屏界面上也同样禁用。桌面程序不受影响。适用于专业版、企业版和教育版。

## 工作原理
将策略 LetAppsActivateWithVoice 和 LetAppsActivateWithVoiceAboveLock 设置为“强制拒绝”(2) 后，Windows 应用将无法通过语音激活（包括电脑处于锁定状态时），并且“设置 > 隐私和安全性”中对应的开关将被锁定 [1][2]。大多数游戏、启动器和浏览器等桌面程序不受此策略限制。策略更改时，已在运行的应用仅在重启后才会生效 [1]。

## 为什么可能有帮助
即使某些应用在安装时请求了语音激活权限，只要你不打算让它们使用该功能，它们也无法启用。

## 依据
这是一项有文档记录的 Windows 策略 [1]；Microsoft 将其列为适用于专业版、企业版和教育版 [1]，并在其 Windows 连接指南中提及了该策略 [2]。这是一项隐私设置，对帧率或延迟没有影响。

## 权衡与风险
来自 Microsoft Store 的语音助手将不再响应唤醒词。在撤销此优化项之前，“设置”中的相应开关将保持锁定状态。

## 何时不应使用
如果你使用的某个 Windows 应用需要通过语音启动（包括在锁屏界面上）。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-privacy
2. https://learn.microsoft.com/en-us/windows/privacy/manage-connections-from-windows-operating-system-components-to-microsoft-services
