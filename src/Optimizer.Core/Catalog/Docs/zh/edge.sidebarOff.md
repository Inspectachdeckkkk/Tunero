# Microsoft Edge：隐藏边栏

## 摘要
永久隐藏 Edge 右侧的启动工具栏——边栏。在登录了个人 Microsoft 账户的配置文件中，Edge 会忽略此项设置。

## 工作原理
将策略 HubsSidebarEnabled 设为关闭意味着不再显示边栏 [1]。自 Edge 141 起，工具栏中的 Copilot 按钮对于工作账户有了独立策略，因此不受此策略控制 [1]。自 Edge 116 起，Microsoft 将此策略列为不适用于已登录个人 Microsoft 账户的配置文件 [2]：在这类配置文件中，即使应用显示更改已生效，Edge 仍会保留你自己的设置。

## 为什么可能有帮助
为网页留出更多显示空间，并减少一个在后台加载网页内容的面板。这属于隐私或使用体验设置，既不会改变帧率，也不会影响延迟。

## 依据
一项有文档记录的 Edge 策略 [1]；Edge 无需重启即可应用该更改 [1]。

## 权衡与风险
你固定在边栏上的应用和工具将无法继续从该处打开。由于这是一项策略，Edge 会在菜单和设置中提示“由你的组织管理”，且 Edge 设置中的对应开关会被锁定。点击“撤销”即可移除此策略。

## 何时不应使用
如果你会使用 Edge 边栏中的应用或工具。

## 来源
1. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies/hubssidebarenabled
2. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies
