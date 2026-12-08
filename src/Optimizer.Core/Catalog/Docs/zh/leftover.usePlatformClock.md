# 移除强制平台时钟 (useplatformclock)

## 摘要
专家模式，启动配置：移除较旧指南常设置的调试选项 useplatformclock。该选项会强制使用较慢的平台计时器；移除后可让 Windows 重新自主选择计时器。

## 工作原理
启动选项 useplatformclock 会强制 Windows 使用平台时钟作为其性能计数器；Microsoft 表示该选项仅应用于调试 [1]。平台时钟指的是 HPET 或 ACPI PM 计时器。通常情况下，当 CPU 的时间戳计数器 (TSC) 适用时，Windows 会使用 TSC [2]。本应用会在导出启动配置后删除该选项。

## 为什么可能有帮助
读取 TSC 只需数十到几百个 CPU 周期，而读取平台计时器大约需要 0.8 到 1.0 微秒，并且需要一次系统调用 [2]。游戏查询时间的频率因游戏而异；查询越频繁，这种差异的影响就越大。

## 依据
该开销差异由 Microsoft 官方文档说明 [2]。它对帧率的具体影响取决于游戏查询时间的频率。

## 权衡与风险
属于启动配置更改。如果开启了 BitLocker，请提前准备好恢复密钥：Microsoft 指出，在更改启动选项前可能需要先挂起 BitLocker [1]。如果电脑无法正常启动，系统还原无法解决此问题，因为系统还原不会恢复启动配置。请进入恢复环境（Shift + 重启 > 疑难解答 > 高级选项 > 命令提示符），运行 `bcdedit /set {default} useplatformclock yes` 以恢复该设置 [1][3]。此外，本应用在更改前也会将完整启动配置导出到其数据文件夹中；可通过 `bcdedit /import <file>` 从中还原 [3]。

## 何时不应使用
如果未设置该选项，则无需执行任何操作。仅在能够物理接触该电脑时更改启动设置。

## 来源
1. https://learn.microsoft.com/en-us/windows-hardware/drivers/devtest/bcdedit--set
2. https://learn.microsoft.com/en-us/windows/win32/sysinfo/acquiring-high-resolution-time-stamps
3. https://learn.microsoft.com/en-us/windows-hardware/manufacture/desktop/bcdedit-command-line-options
