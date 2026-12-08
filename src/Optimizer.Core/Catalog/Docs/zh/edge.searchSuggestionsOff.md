# Microsoft Edge：关闭输入时的搜索和网站建议

## 摘要
Edge 不再将你在地址栏中输入的内容发送给搜索引擎以获取建议。在登录了个人 Microsoft 账户的配置文件中，Edge 会忽略此项设置。

## 工作原理
将策略 SearchSuggestEnabled 设为关闭后，你在地址栏输入内容时，Edge 不会显示网页搜索和网站建议 [1]。自 Edge 116 起，Microsoft 将此策略列为不适用于已登录个人 Microsoft 账户的配置文件 [2]：在这类配置文件中，即使应用显示更改已生效，Edge 仍会保留你自己的设置。

## 为什么可能有帮助
在你按下 Enter 键之前，所输入的内容都会保留在本地电脑上。这属于隐私或使用体验设置，既不会改变帧率，也不会影响延迟。

## 依据
一项有文档记录的 Edge 策略 [1]。

## 权衡与风险
你需要完整输入网址和搜索词。由于这是一项策略，Edge 会在菜单和设置中提示“由你的组织管理”，且 Edge 设置中的对应开关会被锁定。点击“撤销”即可移除此策略。

## 何时不应使用
如果你依赖输入时显示的建议。

## 来源
1. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies/searchsuggestenabled
2. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies
