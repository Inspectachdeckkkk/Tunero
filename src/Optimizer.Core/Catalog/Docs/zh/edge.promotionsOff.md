# Microsoft Edge：关闭提示、推荐与 Acrobat 优惠

## 摘要
关闭 Edge 聚焦背景与 Microsoft 服务提示、浏览器内的功能推荐，以及 PDF 查看器中的 Adobe 订阅按钮。

## 工作原理
将 SpotlightExperiencesAndRecommendationsEnabled 设为关闭，可停止显示定制背景以及面向 Microsoft 服务的建议、通知和提示 [1]。将 ShowRecommendationsEnabled 设为关闭，可停止弹出推荐 Edge 功能的对话框、浮出控件和横幅 [2]。将 ShowAcrobatSubscriptionButton 设为关闭，可隐藏 PDF 查看器中提供 Adobe 订阅的按钮 [3]。第一项策略同样适用于已登录 Microsoft 账户的配置文件；另外两项自 Edge 116 起被 Microsoft 列为不适用于此类配置文件 [4]，因此在这些配置文件中 Edge 会保留你自己的设置。

## 为什么可能有帮助
减少浏览网页时的弹窗和推广提示。这属于隐私或使用体验设置，既不会改变帧率，也不会影响延迟。

## 依据
有文档记录的 Edge 策略 [1][2][3]。

## 权衡与风险
Edge 不再主动向你介绍新功能。由于这些是策略，Edge 会在菜单和设置中提示“由你的组织管理”，且 Edge 设置中的对应开关会被锁定。点击“撤销”即可移除这些策略。

## 何时不应使用
如果你喜欢 Edge 的功能提示。

## 来源
1. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies/spotlightexperiencesandrecommendationsenabled
2. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies/showrecommendationsenabled
3. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies/showacrobatsubscriptionbutton
4. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies
