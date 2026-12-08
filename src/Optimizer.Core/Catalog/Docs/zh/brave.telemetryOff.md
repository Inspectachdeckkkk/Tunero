# Brave：关闭产品分析、使用情况 Ping 和 Web Discovery

## 摘要
Brave 将不再发送隐私保护产品分析数据、每日使用情况 Ping，以及用于 Brave Search 的 Web Discovery 数据。

## 工作原理
三项 Brave 策略 [1]：将 BraveP3AEnabled 设为 0 会停止匿名产品分析 (P3A)；将 BraveStatsPingEnabled 设为 0 会停止用于统计活跃用户数的轻量级 Ping；将 BraveWebDiscoveryEnabled 设为 0 会使向 Brave Search 索引贡献数据的 Web Discovery Project 保持关闭 [1]。这些策略需要 Brave 1.83 或更高版本 [1]。

## 为什么可能有帮助
即使 Brave 将其描述为匿名数据，此举仍能减少离开电脑的数据量。此项既不会改变帧率，也不会改变延迟。

## 依据
这些均为 Brave 官方文档记录的策略 [1]。

## 权衡与风险
Brave 用于改进浏览器的使用情况统计数据会减少。由于这是通过策略实现的，Brave 菜单中会显示“由您的组织管理”，且 brave://policy 页面会列出这些策略。“撤销”会移除这些策略。

## 何时不应使用
如果你希望通过匿名使用数据来支持 Brave。

## 来源
1. https://support.brave.app/hc/en-us/articles/360039248271-Group-Policy
