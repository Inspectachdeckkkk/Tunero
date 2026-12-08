# Microsoft Edge：关闭网络预测

## 摘要
Edge 不再预先解析、连接或预加载你接下来可能会打开的网页。网页打开速度可能会略微变慢。在登录了个人 Microsoft 账户的配置文件中，Edge 会忽略此项设置。

## 工作原理
策略 NetworkPredictionOptions 控制网页的 DNS 预取、TCP 和 SSL 预连接以及预呈现 [1]。本应用会将其设为 2，即在任何连接上都不预测网络操作 [1]。自 Edge 116 起，Microsoft 将此策略列为不适用于已登录个人 Microsoft 账户的配置文件 [2]：在这类配置文件中，即使应用显示更改已生效，Edge 仍会保留你自己的设置。

## 为什么可能有帮助
Edge 不会仅仅因为当前页面包含某个链接，就主动向对应网站发起连接。这属于隐私或使用体验设置，既不会改变帧率，也不会影响延迟。

## 依据
一项有文档记录的 Edge 策略 [1]。

## 权衡与风险
从链接或搜索结果打开网页时，页面开始加载的时间可能会略微延迟。由于这是一项策略，Edge 会在菜单和设置中提示“由你的组织管理”，且 Edge 设置中的对应开关会被锁定。点击“撤销”即可移除此策略。

## 何时不应使用
如果相比这些额外的网络连接，你更看重网页加载速度。

## 来源
1. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies/networkpredictionoptions
2. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies
