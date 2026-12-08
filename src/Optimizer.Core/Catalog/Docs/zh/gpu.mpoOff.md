# 关闭多平面叠加 (MPO)

## 摘要
仅用于故障排查：使用 NVIDIA 文档提供的注册表值关闭多平面叠加，以修复部分应用中的闪烁或黑屏问题。不会带来性能提升。

## 工作原理
多平面叠加（MPO）允许显示硬件合并多个图层（例如视频和桌面），而无需由桌面合成器来完成。NVIDIA 将其描述为一种提升性能并降低功耗的方式 [1]。但在部分驱动程序和显示器组合下，它会导致闪烁。本应用会在 HKLM\SOFTWARE\Microsoft\Windows\Dwm 下将 OverlayTestMode 设为 5，这与 NVIDIA 的 mpo_disable.reg 数值相同；撤销操作会将其删除，与 NVIDIA 的 mpo_restore.reg 一致 [1]。它在重启后生效。

## 为什么可能有帮助
当出现与 MPO 相关的闪烁和画面冻结时，消除其诱因。

## 依据
NVIDIA 为 Windows 11 记录了此数值 [1]。Microsoft 未公开该数值。如果没有遇到 MPO 问题，开启此项不会带来任何收益。

## 权衡与风险
桌面合成器需要承担更多工作，这可能会增加功耗，例如在视频播放期间 [1]。需要重启。

## 何时不应使用
仅当你遇到闪烁或黑屏闪动时使用。请先更新显卡驱动程序和 Windows：NVIDIA 指出自 Release 610 驱动程序配合 Windows 内部版本 26100.7705 或 26200.7705 及更高版本起，MPO 支持已得到改进 [1]。

## 来源
1. https://nvidia.custhelp.com/app/answers/detail/a_id/5157
