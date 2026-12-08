# Microsoft Edge：关闭历史记录和收藏夹建议

## 摘要
地址栏不再根据你的历史记录和收藏夹推荐网页。在登录了个人 Microsoft 账户的配置文件中，Edge 会忽略此项设置。

## 工作原理
将策略 LocalProvidersEnabled 设为关闭后，地址栏将关闭来自本地提供程序（例如历史记录和收藏夹）的建议 [1]。Edge 会在重启后应用此更改 [1]。自 Edge 116 起，Microsoft 将此策略列为不适用于已登录个人 Microsoft 账户的配置文件 [2]：在这类配置文件中，即使应用显示更改已生效，Edge 仍会保留你自己的设置。

## 为什么可能有帮助
共用你电脑的其他人在输入网址时，不会再看到你之前访问过的网页。

## 依据
一项有文档记录的 Edge 策略 [1]。这些建议来自这台电脑上的本地数据，因此改变的是别人在屏幕上能看到的内容，而不是离开电脑的数据。这属于隐私或使用体验设置，既不会改变帧率，也不会影响延迟。

## 权衡与风险
你将无法通过输入几个字母快速访问以前浏览过的网页。由于这是一项策略，Edge 会在菜单和设置中提示“由你的组织管理”，且 Edge 设置中的对应开关会被锁定。点击“撤销”即可移除此策略。

## 何时不应使用
如果你习惯通过输入网站名称的几个字母来打开常用网页。

## 来源
1. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies/localprovidersenabled
2. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies
