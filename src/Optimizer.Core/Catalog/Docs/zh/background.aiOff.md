# 关闭 Recall 快照

## 摘要
停止 Recall 在 Copilot+ PC 上保存屏幕快照，并删除已保存的快照。“撤销”无法恢复已删除的快照。

## 工作原理
策略 DisableAIDataAnalysis = 1（关闭保存用于 Recall 的快照）会阻止 Recall 继续保存快照；应用该策略时，电脑上已有的快照也会被删除 [1]。此策略需要安装 2025 年 4 月更新或更高版本的 Windows 11 24H2 [1]。

## 为什么可能有帮助
Recall 会在后台捕获并分析屏幕内容；设置该策略后，这些后台工作将停止。

## 依据
Recall 仅存在于 Copilot+ PC 上；在其他设备上，此策略不会产生任何作用。没有已发布的游戏性能测试数据。

## 权衡与风险
现有的 Recall 快照会被删除，且“撤销”无法将其恢复 [1]。你将无法再使用 Recall 搜索功能。此优化项不会影响 Copilot 应用；如果你不需要该应用，请在“设置 > 应用 > 安装的应用”中将其卸载。

## 何时不应使用
如果你使用 Recall，请保留开启。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-windowsai
