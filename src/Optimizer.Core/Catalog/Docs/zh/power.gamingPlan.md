# 游戏电源计划（基于“高性能”）

## 摘要
创建名为 "Tunero Gaming" 的电源计划（复制自“高性能”）并将其激活。在负载突发间隙，处理器频率会保持在较高水平。

## 工作原理
本应用会复制内置的“高性能”计划，为其命名并设为当前活动计划。Microsoft 将“高性能”描述为以更高功耗为代价提供最大性能 [1]。在接通电源时，其 Windows 默认设置会将最小处理器状态保持在 100 %，而非“平衡”的 5 %，因此即使在轻负载下频率也会保持在高位 [2]。你的其他电源计划不会被修改。

## 为什么可能有帮助
在负载起伏较大的游戏中，处理器在每次突发负载到来时无需先花时间拉升频率，这可能让帧时间略微更平稳。

## 依据
在现代台式机上与“平衡”相比，差异通常很小，往往处于多次测试的正常波动范围内。如果是从“节能”切换过来，收益取决于具体处理器和游戏。

## 权衡与风险
空闲功耗和温度会升高。Windows 电源模式设置仅在“平衡”或基于其派生的计划下可用，因此启用此计划后该设置会消失 [3]。本项不提供给笔记本电脑、支持现代待机（Modern Standby）的电脑（它们仅允许“平衡”[1]）或采用双芯片（chiplet）设计的 Ryzen X3D 处理器。

## 何时不应使用
请勿在多芯片（chiplet）Ryzen X3D CPU 上使用。如果你已经在使用“卓越性能”，保留其中一个即可。

## 来源
1. https://learn.microsoft.com/en-us/windows/win32/power/power-policy-settings
2. https://learn.microsoft.com/en-us/windows-server/administration/performance-tuning/hardware/power/power-performance-tuning
3. https://learn.microsoft.com/en-us/windows-hardware/customize/desktop/customize-power-slider
