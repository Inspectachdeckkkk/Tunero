# Microsoft Edge：关闭购物功能

## 摘要
关闭购物网站上的比价、优惠券、返利和快捷结账功能。在登录了个人 Microsoft 账户的配置文件中，Edge 会忽略此项设置。

## 工作原理
当策略 EdgeShoppingAssistantEnabled 开启（默认状态）时，Edge 会自动在零售网站上启用购物功能，并从服务器获取其他商家的优惠券和价格信息 [1]。将其设为关闭后，Edge 不再查找比价信息、优惠券、返利或快捷结账 [1]。自 Edge 116 起，Microsoft 将此策略列为不适用于已登录个人 Microsoft 账户的配置文件 [2]：在这类配置文件中，即使应用显示更改已生效，Edge 仍会保留你自己的设置。

## 为什么可能有帮助
Edge 不再将你访问的商店信息发送给购物服务，同时减少购物网站上的弹窗。这属于隐私或使用体验设置，既不会改变帧率，也不会影响延迟。

## 依据
一项有文档记录的 Edge 策略 [1]；Edge 无需重启即可应用该更改 [1]。

## 权衡与风险
你将无法再自动获取优惠券和比价信息。由于这是一项策略，Edge 会在菜单和设置中提示“由你的组织管理”，且 Edge 设置中的对应开关会被锁定。点击“撤销”即可移除此策略。

## 何时不应使用
如果你会使用 Edge 中的优惠券或比价功能。

## 来源
1. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies/edgeshoppingassistantenabled
2. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies
