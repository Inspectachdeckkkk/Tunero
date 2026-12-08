# 为所有功能关闭定位服务

## 摘要
为所有应用、搜索和 Windows 关闭定位服务，并锁定相关设置。此为较早的条目，所使用的策略与“关闭位置访问权限”相同。适用于专业版、企业版和教育版。

## 工作原理
“关闭位置”（DisableLocation = 1）策略即强制关闭位置服务：所有位置隐私设置均会被关闭并变灰，包括搜索在内的任何应用都无法使用定位服务 [1][2]。切换回由用户控制后，将恢复每个应用先前的设置 [1]。

## 为什么可能有帮助
没有任何应用或 Windows 功能可以读取此电脑所在的位置，且“设置”中也无法覆盖此限制。优化项“关闭位置访问权限”现在会设置相同的策略；保留此条目是为了可以撤销此前通过它做出的更改。

## 依据
Microsoft 官方文档记录的 Windows 策略 [1][2]。属于隐私设置，对帧率或延迟没有影响。

## 权衡与风险
使用你位置信息的应用和 Windows 功能（例如地图、天气和“查找我的设备”）将无法再获取位置。点击“撤销”可将控制权交还给“设置”[1]。

## 何时不应使用
如果你需要在地图、天气或“查找我的设备”中使用定位功能。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-system
2. https://learn.microsoft.com/en-us/windows/privacy/manage-connections-from-windows-operating-system-components-to-microsoft-services
