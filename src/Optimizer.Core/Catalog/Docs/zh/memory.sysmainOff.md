# 关闭 SysMain (Superfetch)

## 摘要
禁用将常用程序预加载到内存的 SysMain 服务。仅在全部使用 SSD 的电脑上提供。效果存在争议。

## 工作原理
SysMain（原名 Superfetch）是一项 Windows 服务，根据其描述，它用于随时间推移维护和提升系统性能 [2]。它会将常用程序的数据预加载到空闲内存中。Microsoft 在 2009 年曾表示，Superfetch 及相关预加载功能是针对机械硬盘设计的，Windows 7 会在高速 SSD 上将其关闭 [1]。本应用会将该服务的启动类型设为 Disabled。该服务将在下次重启时停止。

## 为什么可能有帮助
可减少预加载带来的后台磁盘和 CPU 活动。

## 依据
我们未找到来自 Microsoft 或硬件厂商的测试数据表明在纯 SSD 电脑上开启或关闭它会对游戏性能产生任何差异。

## 权衡与风险
开机后首次启动程序可能会稍微慢一点。Microsoft 未公开说明还有哪些其他内存功能依赖 SysMain。

## 何时不应使用
不要在装有机械硬盘的电脑上使用，预加载正是为了辅助机械硬盘而设计的 [1]。

## 来源
1. https://learn.microsoft.com/en-us/archive/blogs/e7/support-and-qa-for-solid-state-drives
2. https://learn.microsoft.com/en-us/windows-server/security/windows-services/security-guidelines-for-disabling-system-services-in-windows-server
