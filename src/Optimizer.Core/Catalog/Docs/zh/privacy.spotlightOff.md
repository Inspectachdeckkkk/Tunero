# 关闭 Windows 聚焦

## 摘要
一次性关闭所有 Windows 聚焦功能，包括锁屏界面聚焦、Windows 提示和消费者功能。Microsoft 仅在企业版和教育版上支持此项。

## 工作原理
用户策略“关闭所有 Windows 聚焦功能”(DisableWindowsSpotlightFeatures = 1) 会一次性关闭锁屏界面上的聚焦、Windows 提示、Microsoft 消费者功能及相关功能；Microsoft 建议使用此策略以保持较低的网络流量 [1][2]。Microsoft 仅在企业版和教育版上支持聚焦策略，因此本应用也仅在这些版本上提供该优化项 [1]。

## 为什么可能有帮助
不再为锁屏界面和桌面下载图片、提示或推广内容。这是一项隐私设置，对帧率或延迟没有影响。

## 依据
这是一项有文档记录的 Windows 策略 [1][2]。

## 权衡与风险
你需要自行选择锁屏图片，而不是使用每日聚焦图片。

## 何时不应使用
如果你喜欢每日更新的聚焦图片。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-experience
2. https://learn.microsoft.com/en-us/windows/privacy/manage-connections-from-windows-operating-system-components-to-microsoft-services
