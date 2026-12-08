# 禁用唤醒定时器

## 摘要
计划任务、维护和更新将不再能从睡眠状态唤醒电脑。适用于电脑在夜间自行开机的情况。对当前活动的电源计划生效。

## 工作原理
电源设置“允许使用唤醒定时器”决定了系统是否使用定时唤醒功能，例如唤醒以安装更新 [1]。该应用会在当前活动的电源计划中，将其在接通电源和使用电池时都设为 0（已禁用）[1]。否则，Windows 会在凌晨 3 点安排常规维护任务，并通过此类定时器唤醒电脑 [2]。

## 为什么可能有帮助
电脑在夜间会保持睡眠：没有风扇声，没有噪音，放在包里也不会耗尽电池。

## 依据
这是一项有文档记录的电源设置 [1][2]。对帧率或延迟没有影响。

## 权衡与风险
维护和更新会在你下次使用电脑时运行，这可能会导致唤醒后短暂的系统活动增多。你设置为唤醒电脑的任务（如录制或备份）将不再唤醒电脑。

## 何时不应使用
如果你依赖需要唤醒电脑的计划任务，例如用于备份或录制。

## 来源
1. https://learn.microsoft.com/en-us/windows-hardware/customize/power-settings/sleep-settings-automatically-wake-for-tasks
2. https://learn.microsoft.com/en-us/troubleshoot/windows-client/setup-upgrade-and-drivers/desktop-wakes-up-unexpectedly-from-sleep-hibernation
