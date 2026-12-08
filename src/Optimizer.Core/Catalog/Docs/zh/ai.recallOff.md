# 已移除 Recall

## 摘要
使 Recall 不可用，并在重启后移除其组件。Recall 已保存的快照会被删除；“撤销”无法将其恢复。适用于专业版、企业版和教育版。

## 工作原理
将策略 AllowRecallEnablement 设为 0 表示 Recall 不可用：Recall 组件会被禁用且其文件会从电脑中移除，此前保存的快照也会被删除 [1]。移除 Recall 需要重启电脑 [1]。Microsoft 列明此策略适用于安装 2025 年 4 月更新及更高版本的 Windows 11 24H2，且面向专业版、企业版和教育版 [1]。

## 为什么可能有帮助
避免 Recall 被意外重新开启，且其组件不再占用电脑空间。

## 依据
已记录的 Windows 策略 [1]。Recall 仅存在于 Copilot+ PC 上；在其他设备上，此策略没有任何可移除的内容。没有已发布的游戏性能测试数据。

## 权衡与风险
已保存的 Recall 快照会被删除，且“撤销”无法将其恢复 [1]。“撤销”之后，可从“Windows 功能”中重新添加 Recall。如果只想停止保存新快照，请改用优化项“关闭 Recall 快照”。

## 何时不应使用
如果你正在使用 Recall，或日后可能需要它。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-windowsai
