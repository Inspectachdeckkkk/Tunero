# 保持你设置的默认打印机

## 摘要
Windows 不再将你上次使用的打印机更改为默认打印机。

## 工作原理
策略“关闭 Windows 默认打印机管理”（LegacyDefaultPrinterMode = 1）表示 Windows 不会自动管理默认打印机 [1]。

## 为什么可能有帮助
打印任务会始终发送给你设定的默认打印机，而不会因为你偶尔用过一次 PDF 打印机就切过去。

## 依据
这是一项有文档记录的 Windows 策略 [1]。对帧率或延迟没有影响。

## 权衡与风险
当你带着设备在不同打印机之间移动时，需要手动切换默认打印机。

## 何时不应使用
如果你希望 Windows 自动为你切换默认打印机。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-admx-printing
