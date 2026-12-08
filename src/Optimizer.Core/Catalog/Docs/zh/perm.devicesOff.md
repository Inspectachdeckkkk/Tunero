# Windows 应用：禁止访问未配对或受信任设备

## 摘要
Windows 应用（来自应用商店的应用和其他打包应用）将无法再与未配对的无线设备通信或使用受信任的设备。桌面程序不受影响。适用于专业版、企业版和教育版。

## 工作原理
将策略 LetAppsSyncWithDevices 和 LetAppsAccessTrustedDevices 设为强制拒绝 (2) 后，Windows 应用将无法与未配对的无线设备通信，也无法访问受信任的设备，且“设置 > 隐私和安全性”下对应的开关会被锁定 [1][2]。桌面程序（例如大多数游戏、启动器和浏览器）不受此策略约束。策略变更时已经打开的应用，需要重启后才会生效 [1]。

## 为什么可能有帮助
你本不打算让其使用此功能的应用，无论在安装时请求了什么权限，都无法再使用该权限。

## 依据
属于 Microsoft 文档中记载的 Windows 策略 [1]；Microsoft 列明其适用于专业版、企业版和教育版 [1]，并在其 Windows 连接管理指南中提及了该策略 [2]。这是一项隐私设置，对帧率或延迟没有影响。

## 权衡与风险
需要配置无线设备的应用商店应用（例如部分智能家居或健身应用）将无法连接这些设备。在撤销此优化项之前，“设置”中的对应开关将保持锁定状态。

## 何时不应使用
如果你使用的某个 Windows 应用需要与未配对的无线设备通信或使用受信任的设备，请勿使用。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-privacy
2. https://learn.microsoft.com/en-us/windows/privacy/manage-connections-from-windows-operating-system-components-to-microsoft-services
