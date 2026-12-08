# Microsoft Edge：关闭新标签页新闻与推广

## 摘要
新标签页不再显示 Microsoft 内容提要、预设热门站点和 Bing 聊天入口。在登录了个人 Microsoft 账户的配置文件中，Edge 会忽略此项设置。

## 工作原理
将 NewTabPageContentEnabled 设为关闭会移除新标签页上的 Microsoft 内容 [1]；NewTabPageHideDefaultTopSites 会隐藏默认的热门站点磁贴 [2]；将 NewTabPageBingChatEnabled 设为关闭会移除搜索框内部及下方的三个 Bing 聊天入口 [3]。自 Edge 116 起，Microsoft 将这些策略列为不适用于已登录个人 Microsoft 账户的配置文件 [4]：在这类配置文件中，即使应用显示更改已生效，Edge 仍会保留你自己的设置。

## 为什么可能有帮助
让新标签页更加简洁，并减少从 Microsoft 服务器加载的内容。这属于隐私或使用体验设置，既不会改变帧率，也不会影响延迟。

## 依据
有文档记录的 Edge 策略 [1][2][3]。

## 权衡与风险
新标签页上将不再显示新闻或天气。由于这些是策略，Edge 会在菜单和设置中提示“由你的组织管理”，且 Edge 设置中的对应开关会被锁定。点击“撤销”即可移除这些策略。

## 何时不应使用
如果你会在 Edge 新标签页上浏览新闻资讯。

## 来源
1. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies/newtabpagecontentenabled
2. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies/newtabpagehidedefaulttopsites
3. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies/newtabpagebingchatenabled
4. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies
