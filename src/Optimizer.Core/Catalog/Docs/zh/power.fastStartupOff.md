# 关闭快速启动

## 摘要
让“关机”恢复为真正的完全关机。下次开机时驱动程序会全新初始化，而不再从休眠文件中还原。

## 工作原理
开启快速启动时，关机操作会关闭所有应用并注销所有用户，随后将系统内核和已加载的驱动程序保存到休眠文件中，并在下次启动时直接还原 [1]。本应用将 HiberbootEnabled 设为 0，这是关闭快速启动的官方注册表值 [2]。关闭后，Windows 会在每次启动时从头初始化所有驱动程序。如果你的组织通过策略强制启用了快速启动，则策略设置会优先生效 [3]。

## 为什么可能有帮助
驱动程序长期运行累积的问题（例如更新显卡驱动程序后）通过正常的“关机”即可清除，而不必依赖“重启”。双系统启动以及 BIOS 更改后的表现也会更加稳定可预期。

## 依据
对帧率没有影响。冷启动耗时比快速启动更长 [1]；具体增加多少取决于电脑配置。

## 权衡与风险
冷启动开机速度会变慢。

## 何时不应使用
如果你很少关机，或者更看重开机速度而非干净的驱动状态，则无需使用。

## 来源
1. https://learn.microsoft.com/en-us/windows-hardware/drivers/kernel/distinguishing-fast-startup-from-wake-from-hibernation
2. https://learn.microsoft.com/en-us/windows/configuration/unified-write-filter/hibernate-once-resume-many-horm
3. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-admx-wininit
