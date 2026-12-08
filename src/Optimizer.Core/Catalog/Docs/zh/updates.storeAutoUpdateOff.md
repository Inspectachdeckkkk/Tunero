# Microsoft Store：关闭应用自动更新

## 摘要
来自 Microsoft Store 的应用（包括商店游戏）将不再自动更新，你可以自行在 Microsoft Store 中手动更新。适用于专业版、企业版和教育版。

## 工作原理
针对 Microsoft Store 应用自动更新的策略（SOFTWARE\Policies\Microsoft\WindowsStore 下的 AutoDownload = 2）会关闭应用更新的自动下载和安装 [1][2]。

## 为什么可能有帮助
在你玩游戏或使用按流量计费的网络连接时，不会在后台突然启动 Microsoft Store 下载。

## 依据
经文档记录的 Windows 策略 [1][2]。Microsoft Store 下载仅在运行时占用带宽和磁盘。

## 权衡与风险
在手动更新之前，Microsoft Store 应用会停留在旧版本，包括安全问题的修复。

## 何时不应使用
如果你希望 Microsoft Store 应用无需操心即可自动保持最新状态。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-applicationmanagement
2. https://learn.microsoft.com/en-us/windows/privacy/manage-connections-from-windows-operating-system-components-to-microsoft-services
