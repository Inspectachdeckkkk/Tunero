# 关闭消费者功能

## 摘要
关闭 Microsoft 消费者体验，例如“开始”菜单中的推荐应用。Microsoft 仅在企业版和教育版上支持此策略，不支持家庭版或专业版。

## 工作原理
策略 DisableWindowsConsumerFeatures = 1 会关闭通常面向消费者的体验，例如“开始”菜单建议、成员资格通知、设置后自动安装应用以及重定向磁贴 [1]。Microsoft 也在其企业版限制 Windows 连接的指南中列出了此值 [2]。

## 为什么可能有帮助
在企业版和教育版上，它可以防止推广应用在后台安装和更新。

## 依据
对帧率没有直接影响。Microsoft 仅将该策略列为适用于企业版、教育版和 IoT 企业版 [1]。

## 权衡与风险
在家庭版和专业版上，Microsoft 不支持该设置且可能无效，因此本应用会在这些版本上将该优化项标记为不适用。请改用“设置”中的建议开关。

## 何时不应使用
在家庭版或专业版上无效，无需使用。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-experience
2. https://learn.microsoft.com/en-us/windows/privacy/manage-connections-from-windows-operating-system-components-to-microsoft-services
