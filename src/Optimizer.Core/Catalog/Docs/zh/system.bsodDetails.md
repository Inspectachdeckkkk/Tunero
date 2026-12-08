# 蓝屏显示技术详细信息

## 摘要
系统崩溃后，蓝屏还会显示终止代码的参数，方便你排查原因。需要重启。该值未见于 Microsoft 官方文档，已通过实测。

## 工作原理
在 `SYSTEM\CurrentControlSet\Control\CrashControl` 下设置 `DisplayParameters = 1` 可使蓝屏显示终止代码的参数 [1]。停止错误屏幕的其余部分保持不变。Microsoft 未对该值提供官方说明。

## 为什么可能有帮助
仅凭终止代码往往无法定位出问题的驱动程序；无需打开内存转储文件，这些参数即可帮助缩小排查范围。

## 依据
在 Windows 11 内部版本 26300 的虚拟机测试中，通过 Hyper-V 触发停止错误后，设置该值时停止屏幕左上角会以小字显示四个参数，撤销后则不再显示。对帧率或延迟没有影响，崩溃转储仍照常写入。

## 权衡与风险
暂无已知风险。

## 何时不应使用
如果你从不查看蓝屏信息。

## 来源
1. https://winaero.com/show-bsod-details-instead-of-the-sad-smiley-in-windows-10/
