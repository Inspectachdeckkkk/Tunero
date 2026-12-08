# Google Chrome：关闭推广与价格追踪

## 摘要
Chrome 不再显示产品推广内容（例如提示你登录或将 Chrome 设为默认浏览器的页面），也不再提供商品价格追踪功能。

## 工作原理
将 PromotionsEnabled 设为关闭可阻止 Chrome 的产品推广内容，包括提示登录、将 Chrome 设为默认浏览器以及新功能介绍的欢迎页面 [1]。将 ShoppingListEnabled 设为关闭会移除追踪当前页面商品价格的选项 [2]。即使在未加入域的电脑上，Chrome 也会从 HKLM\SOFTWARE\Policies\Google\Chrome 读取这些策略 [3]。

## 为什么可能有帮助
浏览时减少弹窗提示和推广内容。它既不改变帧率，也不改变延迟。

## 依据
有文档记录的 Chrome 策略 [1][2]。

## 权衡与风险
无法接收商品降价提醒。由于这些属于策略设置，Chrome 会显示“由你的组织管理”，且相应设置会被锁定。“撤销”可移除这些策略。

## 何时不应使用
如果你在 Chrome 中使用价格追踪功能。

## 来源
1. https://chromeenterprise.google/policies/#PromotionsEnabled
2. https://chromeenterprise.google/policies/#ShoppingListEnabled
3. https://support.google.com/chrome/a/answer/9131254?hl=en
