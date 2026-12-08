# Microsoft Edge：禁止网站查询已保存的付款方式

## 摘要
网站无法再向 Edge 查询你是否保存了付款方式。在登录了个人 Microsoft 账户的配置文件中，Edge 会忽略此项设置。

## 工作原理
将策略 PaymentMethodQueryEnabled 设为关闭后，使用 PaymentRequest.canMakePayment 或 hasEnrolledInstrument 的网站将收到“没有可用的付款方式”的答复 [1]。自 Edge 116 起，Microsoft 将此策略列为不适用于已登录个人 Microsoft 账户的配置文件 [2]：在这类配置文件中，即使应用显示更改已生效，Edge 仍会保留你自己的设置。

## 为什么可能有帮助
减少网站可以获取的关于你的信息。这属于隐私或使用体验设置，既不会改变帧率，也不会影响延迟。

## 依据
一项有文档记录的 Edge 策略 [1]。

## 权衡与风险
部分结账页面可能不会再提供使用已保存银行卡进行快捷付款的选项。由于这是一项策略，Edge 会在菜单和设置中提示“由你的组织管理”，且 Edge 设置中的对应开关会被锁定。点击“撤销”即可移除此策略。

## 何时不应使用
如果你会使用保存在 Edge 中的银行卡进行付款。

## 来源
1. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies/paymentmethodqueryenabled
2. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies
