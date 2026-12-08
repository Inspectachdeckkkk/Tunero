# 锁屏界面：不显示花絮和提示

## 摘要
关闭“在锁屏界面上获取花絮、提示、技巧等”。同时也会将使用“Windows 聚焦”的锁屏界面切换为“图片”。

## 工作原理
将图片或幻灯片放映用作锁屏背景时，“在锁屏界面上获取花絮、提示、技巧等”选项会显示来自 Microsoft 的内容 [1]。该选项仅在设为图片或幻灯片放映时提供 [2]。本应用会将 RotatingLockScreenOverlayEnabled 和 SubscribedContent-338387Enabled 设为 0。Microsoft 未公开记录该开关背后的注册表值；教程 [2] 展示了该开关写入的值。在 Windows 11 26H2 实机上的测试显示存在下方所述的副作用，因此该优化项仍保留为预览状态。

## 为什么可能有帮助
让锁屏界面更简洁，不显示 Microsoft 推送的内容。

## 依据
属于个人偏好设置，对帧率或延迟没有影响。

## 权衡与风险
在 Windows 11 26H2 的测试中，此更改还会将锁屏界面从“Windows 聚焦”切换为“图片”；撤销操作会重新开启“Windows 聚焦”。

## 何时不应使用
如果你喜欢锁屏界面上的提示，或者你正在使用“Windows 聚焦”。

## 来源
1. https://support.microsoft.com/en-us/windows/experience/personalization/customize-the-lock-screen-in-windows
2. https://www.elevenforum.com/t/enable-or-disable-facts-tips-and-tricks-on-lock-screen-in-windows-11.7079/
