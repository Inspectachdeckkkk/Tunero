# 关闭休眠

## 摘要
关闭休眠并删除占内存一定比例大小的 hiberfil.sys 文件，从而释放相应磁盘空间。同时也会禁用快速启动。

## 工作原理
本应用会运行 powercfg /hibernate off [1]。Windows 随后会删除休眠文件，并移除“休眠”和“快速启动”功能。撤销操作会运行 powercfg /hibernate on。

## 为什么可能有帮助
释放系统盘上休眠文件占用的空间，在磁盘空间紧张时很有帮助。对性能没有影响。

## 依据
对帧率没有影响。

## 权衡与风险
将无法再使用“休眠”选项和“快速启动”。支持现代待机（Modern Standby）的笔记本电脑在睡眠期间电量消耗达到设定阈值后会自动进入休眠，以避免你掀开屏幕时电量耗尽 [2]；因此该优化项在这类设备上会被阻止。撤销时会以 Windows 默认文件大小重新开启休眠；自定义的休眠文件大小不会被还原。

## 何时不应使用
请勿在支持现代待机（Modern Standby）的笔记本电脑上使用，或者如果你平时需要使用“休眠”功能，也不要使用。

## 来源
1. https://learn.microsoft.com/en-us/windows-hardware/design/device-experiences/powercfg-command-line-options
2. https://learn.microsoft.com/en-us/windows-hardware/customize/power-settings/adaptive-hibernate
