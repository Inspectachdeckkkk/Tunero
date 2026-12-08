# 禁止自动安装推荐应用

## 摘要
在“消费者功能”策略不适用的家庭版和专业版上，阻止 Windows 为你的账户安装推荐和推广的应用。此项使用 Microsoft 未公开文档的值；属于预览功能。

## 工作原理
Windows 在初始化设置后会自动安装一些推荐应用；Microsoft 将其称为消费者体验 [1]。用于关闭这些体验的策略仅适用于企业版和教育版 [1]。在家庭版和专业版上，ContentDeliveryManager 下的 SilentInstalledAppsEnabled 值会为你的账户控制此行为，Win11Debloat 等工具会将其设为 0 [2]。Microsoft 未提供此值的公开文档，且尚无测试验证其具体效果，因此该优化项仍处于预览状态。部分工具还会设置 PreinstalledAppsEnabled、PreinstalledAppsEverEnabled 和 OemPreinstalledAppsEnabled，但本项未包含它们：我们查阅的资料均未说明它们在 Windows 11 上的具体作用。

## 为什么可能有帮助
减少非你主动要求安装的应用，并且不再在后台为它们进行下载。

## 依据
尚未得到证实。对帧率或延迟没有影响。

## 权衡与风险
已经安装的应用会保留；请前往“移除应用”页面将其移除。在企业版和教育版上，“关闭消费者功能”是有文档记录的方式。

## 何时不应使用
如果你希望 Windows 自动安装推荐应用。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-experience
2. https://github.com/Raphire/Win11Debloat/blob/master/Regfiles/Disable_Windows_Suggestions.reg
