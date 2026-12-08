# 禁止从 OneSettings 下载配置

## 摘要
Windows 停止从 OneSettings 服务下载配置设置。Microsoft 警告使用此服务的应用可能会停止工作。适用于专业版、企业版和教育版。

## 工作原理
未启用此策略时，Windows 会定期连接到 OneSettings 服务以下载配置设置 [1]。设置 DisableOneSettingsDownloads = 1 后则会停止连接 [1]。遥测服务等 Windows 组件和应用会使用此服务来更新其配置 [2]。

## 为什么可能有帮助
减少一条 Windows 与 Microsoft 之间的定期连接。

## 依据
Microsoft 官方文档记录的 Windows 策略 [1][2]。对性能没有可测量的影响。

## 权衡与风险
Microsoft 警告使用此服务的应用可能会停止工作 [2]，且 Microsoft 通过配置更改推送的修复可能无法送达此电脑。

## 何时不应使用
如果这台电脑需要尽可能稳定可靠地运行、避免意外问题，请勿使用；此设置适合希望在 Microsoft 允许的范围内最大限度限制连接的用户。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-system
2. https://learn.microsoft.com/en-us/windows/privacy/manage-connections-from-windows-operating-system-components-to-microsoft-services
