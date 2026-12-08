# Brave：关闭 Leo AI 助手

## 摘要
在侧边栏和地址栏中关闭 Brave 内置的 AI 助手 Leo。

## 工作原理
将 Brave 策略 BraveAIChatEnabled 设为 0 会禁用 Leo：侧边栏中的 AI 聊天按钮以及地址栏中的集成入口都会移除 [1]。

## 为什么可能有帮助
避免页面内容被意外发送给 AI 助手。此项既不会改变帧率，也不会改变延迟。

## 依据
这是 Brave 官方文档记录的策略 [1]。

## 权衡与风险
由于这是通过策略实现的，Brave 菜单中会显示“由您的组织管理”，且 brave://policy 页面会列出这些策略。“撤销”会移除这些策略。

## 何时不应使用
如果你需要使用 Leo。

## 来源
1. https://support.brave.app/hc/en-us/articles/360039248271-Group-Policy
