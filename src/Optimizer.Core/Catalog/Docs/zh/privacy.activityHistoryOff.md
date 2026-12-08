# 关闭活动历史记录

## 摘要
阻止 Windows 在此电脑上记录你的活动历史记录（打开的应用、文件和网站）。

## 工作原理
System 下的三项策略会关闭活动源以及用户活动的发布和上传 [1]。随后，“设置 > 隐私和安全性 > 活动历史记录 > 在此设备上存储我的活动历史记录”开关将被关闭并锁定。

## 为什么可能有帮助
减少后台日志记录。预期或已知对性能没有影响。

## 依据
隐私设置；对帧率没有影响。

## 权衡与风险
在 Windows 11 上，活动历史记录仅存储在设备上；Microsoft 已于 2024 年 1 月移除了上传到云端的功能 [2]。读取本地历史记录的功能（例如 Windows 中的 Edge 活动记录）将无法使用该记录。

## 何时不应使用
如果你使用依赖本地活动历史记录的功能，请保持开启。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-privacy
2. https://support.microsoft.com/en-us/windows/windows-activity-history-and-your-privacy-2b279964-44ec-8c2f-e0c2-6779b07d2cbd
