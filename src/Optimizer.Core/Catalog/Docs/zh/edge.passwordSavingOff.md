# Microsoft Edge：关闭保存密码功能

## 摘要
Edge 不再提示保存密码。之前已保存的密码仍可正常使用。在登录了个人 Microsoft 账户的配置文件中，Edge 会忽略此项设置。

## 工作原理
将策略 PasswordManagerEnabled 设为关闭后，用户无法在 Edge 中保存或添加新密码，但仍可使用之前已保存的密码 [1]。自 Edge 116 起，Microsoft 将此策略列为不适用于已登录个人 Microsoft 账户的配置文件 [2]：在这类配置文件中，即使应用显示更改已生效，Edge 仍会保留你自己的设置。

## 为什么可能有帮助
如果你使用独立的密码管理器来保存密码，不希望 Edge 反复弹出提示，这会很有用。

## 依据
一项有文档记录的 Edge 策略 [1]。这属于隐私或使用体验设置，既不会改变帧率，也不会影响延迟。

## 权衡与风险
新密码不会保存到 Edge 中，因此你需要使用其他密码管理器。由于这是一项策略，Edge 会在菜单和设置中提示“由你的组织管理”，且 Edge 设置中的对应开关会被锁定。点击“撤销”即可移除此策略。

## 何时不应使用
如果你把 Edge 作为日常密码管理器。

## 来源
1. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies/passwordmanagerenabled
2. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies
