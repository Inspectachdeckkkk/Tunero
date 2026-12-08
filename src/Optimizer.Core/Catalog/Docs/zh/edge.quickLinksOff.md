# Microsoft Edge：隐藏新标签页快速链接

## 摘要
隐藏新标签页上的快速链接磁贴并锁定其开关。在登录了个人 Microsoft 账户的配置文件中，Edge 会忽略此项设置。

## 工作原理
将策略 NewTabPageQuickLinksEnabled 设为关闭，会隐藏新标签页上的快速链接并禁用其设置中的快速链接开关 [1]。自 Edge 116 起，Microsoft 将此策略列为不适用于已登录个人 Microsoft 账户的配置文件 [2]：在这类配置文件中，即使应用显示更改已生效，Edge 仍会保留你自己的设置。

## 为什么可能有帮助
让新标签页更整洁，例如在共用电脑上使用时。这属于隐私或使用体验设置，既不会改变帧率，也不会影响延迟。

## 依据
一项有文档记录的 Edge 策略 [1]。

## 权衡与风险
你自己添加的快速链接也会一并隐藏。由于这是一项策略，Edge 会在菜单和设置中提示“由你的组织管理”，且 Edge 设置中的对应开关会被锁定。点击“撤销”即可移除此策略。

## 何时不应使用
如果你习惯通过快速链接磁贴打开网站。

## 来源
1. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies/newtabpagequicklinksenabled
2. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies
