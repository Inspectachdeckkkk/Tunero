# 关闭离线地图更新

## 摘要
阻止 Windows 在后台下载和更新离线地图。

## 工作原理
通过两项策略关闭自动地图下载以及离线地图设置页面的网络流量 [1][2]。

## 为什么可能有帮助
离开此电脑的数据更少。对性能没有可测量的影响。

## 依据
属于隐私设置；不会改变帧率或延迟。

## 权衡与风险
你已下载的离线地图将不再自动更新。Windows 地图应用已被弃用，并于 2025 年 7 月从 Microsoft Store 移除 [3]，因此在大多数电脑上此更改几乎没有实际影响。

## 何时不应使用
如果你需要使用离线地图。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-maps
2. https://learn.microsoft.com/en-us/windows/privacy/manage-connections-from-windows-operating-system-components-to-microsoft-services
3. https://learn.microsoft.com/en-us/windows/whats-new/deprecated-features
