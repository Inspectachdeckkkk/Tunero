# Microsoft Edge：禁止收集浏览数据用于个性化

## 摘要
阻止 Microsoft 收集你的 Edge 浏览历史、收藏夹、集锦和使用情况，用于个性化广告、搜索、新闻及其他 Microsoft 服务。

## 工作原理
将策略 PersonalizationReportingEnabled 设为关闭，可防止 Microsoft 收集 Edge 浏览历史、收藏夹、集锦、使用情况及其他浏览数据，用于个性化广告、搜索、新闻、Edge 及其他 Microsoft 服务 [1]。Edge 设置中的对应开关随后将无法再打开 [1]。

## 为什么可能有帮助
减少你的浏览行为被用于广告投放和个性化内容推荐。这属于隐私或使用体验设置，既不会改变帧率，也不会影响延迟。

## 依据
一项有文档记录的 Edge 策略，该策略同样适用于已登录 Microsoft 账户的配置文件 [1]。

## 权衡与风险
Microsoft 服务中的新闻、搜索和建议对你的个性化程度会降低。由于这是一项策略，Edge 会在菜单和设置中提示“由你的组织管理”，且 Edge 设置中的对应开关会被锁定。点击“撤销”即可移除此策略。

## 何时不应使用
如果你喜欢在 Edge 和其他 Microsoft 服务中看到个性化的新闻与建议。

## 来源
1. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies/personalizationreportingenabled
