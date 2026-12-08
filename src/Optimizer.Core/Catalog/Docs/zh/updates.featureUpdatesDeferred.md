# 将功能更新推迟一年

## 摘要
Windows 仅在新功能更新（年度大版本）发布 365 天后才会提供该更新。每月安全更新仍会照常推送。适用于专业版、企业版和教育版。

## 工作原理
Windows 更新的功能更新策略允许电脑在正式发布频道上将下一个功能更新推迟最多 365 天 [1]。本应用会设置 DeferFeatureUpdates = 1 和 DeferFeatureUpdatesPeriodInDays = 365 [1]。包含安全修复程序的质量更新仍会按常规提供 [1]。

## 为什么可能有帮助
新的 Windows 版本在经过一年的修复后才会推送给你，游戏、驱动程序和反作弊程序厂商也已有充足的时间提供支持。

## 依据
经文档记录的 Windows 更新策略 [1]。对帧率或延迟没有影响。

## 权衡与风险
Windows 新功能会推迟一年到来。当你的 Windows 版本达到支持周期结束时，请自行更新。“撤销”会移除该策略。

## 何时不应使用
如果你希望尽早体验 Windows 新功能，或正在运行 Insider 预览版（预览频道仅允许推迟 14 天 [1]）。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-update
