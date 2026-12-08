# Microsoft Edge：关闭错误页面的 Web 服务

## 摘要
对于加载失败的页面，Edge 不再向 Microsoft Web 服务请求相似页面或执行连接检查。在登录了个人 Microsoft 账户的配置文件中，Edge 会忽略此设置。

## 工作原理
将 AlternateErrorPagesEnabled 设为关闭可阻止 Edge 在找不到网页时建议相似页面 [1]。将 ResolveNavigationErrorsUseWebService 设为关闭会使 Edge 使用原生 Windows API 而不是向 Web 服务发起无数据连接来检查连通性（例如在酒店和机场 Wi-Fi 下）[2]。自 Edge 116 起，Microsoft 将这些策略列为不适用于已登录个人 Microsoft 账户的配置文件 [3]：在此类配置文件中，即使本应用显示更改已应用，Edge 仍会保留你自己的设置。

## 为什么可能有帮助
减少向 Microsoft 发送关于加载失败网址的请求。这是一项隐私或使用体验设置，既不改变帧率，也不改变延迟。

## 依据
有文档记录的 Edge 策略 [1][2]。

## 权衡与风险
Edge 在酒店或机场检测 Wi-Fi 登录页面的可靠性可能会降低，且在输错网址时不再提供替代建议。由于这些属于策略设置，Edge 会在菜单和设置中显示“由你的组织管理”，且 Edge 设置中的对应开关会被锁定。“撤销”可移除这些策略。

## 何时不应使用
如果你经常使用带有认证登录页面的公共 Wi-Fi。

## 来源
1. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies/alternateerrorpagesenabled
2. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies/resolvenavigationerrorsusewebservice
3. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies
