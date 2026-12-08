# 恢复处理器睿频

## 摘要
将当前活动电源计划中的最大处理器状态设为 100 %，并将处理器性能提升模式恢复为 Windows 默认值，使 CPU 能够重新达到睿频频率。

## 工作原理
活动电源计划中有两个值控制睿频：最大处理器状态（PROCTHROTTLEMAX），即最大处理器性能的百分比 [2]；以及处理器性能提升模式（PERFBOOSTMODE）。当提升模式设为“已禁用”时，处理器不会超过其标称性能水平 [1]；而低于 100 % 的最大状态也会限制 Windows 请求的性能上限。本应用将接通电源时的这两项分别设为 100 % 和提升模式 2，这正是内置 Windows 计划所用的默认值。根据处理器的不同，Windows 会将该值显示为“积极”或“已启用”[1]。

## 为什么可能有帮助
现代 CPU 在游戏中都会高于基础频率运行。若睿频被限制，受 CPU 瓶颈影响的游戏会掉帧；而受显卡瓶颈影响的游戏损失较少。

## 依据
具体损失多少取决于基础频率与睿频之间的差距，以及游戏是否受限于 CPU。你可以自行检查：若睿频被禁用，在负载下“任务管理器”中的频率不会升至基础速度以上。

## 权衡与风险
负载下的功耗和温度会升高，这属于 CPU 的正常行为。对于使用电池供电的笔记本电脑，电池对应的设置不会被改动。

## 何时不应使用
仅当扫描报告睿频被禁用时才需要。如果你是出于特定目的（例如控制噪音）有意限制了睿频，请保留你原有的设置。

## 来源
1. https://learn.microsoft.com/en-us/windows-hardware/customize/power-settings/options-for-perf-state-engine-perfboostmode
2. https://learn.microsoft.com/en-us/windows-hardware/customize/power-settings/options-for-perf-state-engine-maxperformance
