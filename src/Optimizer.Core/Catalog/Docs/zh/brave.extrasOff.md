# Brave：关闭 News、Talk 和 Playlist

## 摘要
从新标签页移除 Brave News 资讯流，同时移除 Brave Talk 视频通话以及用于保存媒体内容的 Playlist 功能。

## 工作原理
三项 Brave 策略 [1]：BraveNewsDisabled 会从新标签页移除 News 资讯流；BraveTalkDisabled 会移除小组件及发起 Brave Talk 通话的选项；将 BravePlaylistEnabled 设为 0 会关闭用于保存音视频以便离线播放的 Playlist 功能 [1]。这些策略需要 Brave 1.82 至 1.84 或更高版本 [1]。

## 为什么可能有帮助
获得更简洁的浏览器，且新标签页不再加载资讯流。此项既不会改变帧率，也不会改变延迟。

## 依据
这些均为 Brave 官方文档记录的策略 [1]。

## 权衡与风险
由于这是通过策略实现的，Brave 菜单中会显示“由您的组织管理”，且 brave://policy 页面会列出这些策略。“撤销”会移除这些策略。

## 何时不应使用
如果你浏览 Brave News、使用 Brave Talk 通话或使用 Playlist。

## 来源
1. https://support.brave.app/hc/en-us/articles/360039248271-Group-Policy
