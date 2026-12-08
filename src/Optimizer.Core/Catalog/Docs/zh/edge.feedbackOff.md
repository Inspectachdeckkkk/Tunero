# Microsoft Edge：关闭反馈工具

## 摘要
移除 Edge 反馈功能，使 Edge 不再显示反馈提示或调查问卷，也无法发送反馈报告。

## 工作原理
Edge 使用其反馈功能来提交反馈、建议、客户调查和问题报告 [1]。将策略 UserFeedbackAllowed 设为关闭后，用户将无法打开 Edge 反馈 [1]。该策略在 Edge 重启后对所有配置文件生效，包括已登录 Microsoft 账户的配置文件 [1]。

## 为什么可能有帮助
不会出现调查问卷提示，也不会误发送包含屏幕截图或诊断数据的反馈。这是一项隐私或使用体验设置，既不改变帧率，也不改变延迟。

## 依据
这是一项有文档记录的 Edge 策略 [1]。

## 权衡与风险
你将无法再直接从浏览器向 Microsoft 报告 Edge 问题。由于这属于策略设置，Edge 会在菜单和设置中显示“由你的组织管理”，且 Edge 设置中的对应开关会被锁定。“撤销”可移除该策略。

## 何时不应使用
如果你需要向 Microsoft 发送关于 Edge 的反馈。

## 来源
1. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies/userfeedbackallowed
