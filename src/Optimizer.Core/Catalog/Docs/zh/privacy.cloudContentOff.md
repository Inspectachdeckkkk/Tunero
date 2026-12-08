# 关闭云内容、账户通知和 Windows 提示

## 摘要
Windows 将显示默认内容而非云内容，不再显示关于你 Microsoft 账户状态的通知，也不再显示 Windows 提示。Microsoft 仅在企业版和教育版上支持此项。

## 工作原理
三项设备策略 [1]：“关闭云优化内容”使 Windows 体验显示默认回退内容；“关闭云消费者账户状态内容”对消费者账户相关内容执行相同操作；“不显示 Windows 提示”（DisableSoftLanding）关闭 Windows 提示 [1]。Microsoft 仅在企业版和教育版上支持这些策略，因此该应用仅在这些版本中提供此优化项 [1]。

## 为什么可能有帮助
减少 Windows 中由云端推送的推广和提醒。这是一项隐私设置，对帧率或延迟没有影响。

## 依据
有文档记录的 Windows 策略 [1]。

## 权衡与风险
你也会错过介绍 Windows 新功能的提示。

## 何时不应使用
如果你希望 Windows 为你介绍新功能。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-experience
