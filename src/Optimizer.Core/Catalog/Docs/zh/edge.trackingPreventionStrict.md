# Microsoft Edge：严格跟踪防护

## 摘要
将 Edge 的跟踪防护设为“严格”，以拦截跨网站的大多数跟踪器。部分网站可能无法按预期正常运行。在已登录个人 Microsoft 账户的配置文件中，Edge 会忽略此策略。

## 工作原理
TrackingPrevention 策略包含四个级别：0 关闭、1 基本、2 平衡和 3 严格 [1]。“平衡”会拦截有害跟踪器以及来自你未访问过网站的跟踪器；“严格”会拦截有害跟踪器以及来自所有网站的大多数跟踪器，Microsoft 指出这可能导致部分网站的部分功能无法正常工作 [1]。自 Edge 116 起，Microsoft 将此策略列为不适用于已登录个人 Microsoft 账户的配置文件 [2]：在这类配置文件中，即使本应用显示更改已生效，Edge 仍会保留你自己的设置。

## 为什么可能有帮助
更少的跟踪器能够在不同网站间跟踪你。这属于隐私或使用偏好设置，不会改变帧率或延迟。

## 依据
基于 Microsoft Edge 官方文档化的策略 [1]。

## 权衡与风险
来自其他网站的嵌入式视频、登录按钮或评论区可能会无法正常加载；你也将无法再在 Edge 设置中为单个网站降低防护级别。由于这是策略设置，Edge 会在菜单和设置中显示“由你的组织管理”，且 Edge 设置中的对应开关会被锁定。“撤销”可移除此策略。

## 何时不应使用
如果你需要访问的网站在严格拦截下出现异常；“平衡”是更稳妥的选择。

## 来源
1. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies/trackingprevention
2. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies
