# 卓越性能电源计划

## 摘要
创建并激活隐藏的“卓越性能”电源计划的副本，在“高性能”的基础上更进一步。它相比“高性能”对游戏是否有提升存在争议。

## 工作原理
Windows 内置了一个面向工作站的隐藏电源计划——“卓越性能”。Microsoft 将其描述为在“高性能”的基础上进一步消除由精细电源管理引起的微延迟 [1]。本应用会将其复制并命名为 "Tunero Ultimate"，然后激活该副本。

## 为什么可能有帮助
它可以减少处理器和设备的微小唤醒延迟。Microsoft 最初是为高负载工作站任务而设计该计划的 [1]。

## 依据
我们未找到任何可靠的游戏实测表明它与“高性能”之间存在超出测试误差范围的差异。建议将其视为存在争议的选项。

## 权衡与风险
比“平衡”更耗电；Microsoft 也警告该计划可能会直接影响硬件 [1]。空闲发热量和风扇噪音会更高。本项不提供给笔记本电脑、支持现代待机（Modern Standby）的电脑 [2] 或采用双芯片（chiplet）设计的 Ryzen X3D 处理器。

## 何时不应使用
请勿在多芯片（chiplet）Ryzen X3D CPU 或笔记本电脑上使用；如果你重视低噪音和低温的空闲表现，也不要使用。

## 来源
1. https://blogs.windows.com/windows-insider/2018/02/14/announcing-windows-10-insider-preview-build-17101-fast-build-17604-skip-ahead/
2. https://learn.microsoft.com/en-us/windows/win32/power/power-policy-settings
