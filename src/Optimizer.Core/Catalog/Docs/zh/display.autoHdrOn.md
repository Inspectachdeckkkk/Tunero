# 开启自动 HDR

## 摘要
仅输出 SDR 的较旧 DirectX 11 和 12 游戏会在 HDR 显示器上以 HDR 效果显示。HDR 本身必须处于开启状态。

## 工作原理
自动 HDR 会在支持 HDR 的显示器上提高使用 DirectX 11 或 12 的 SDR 游戏的色彩范围和亮度；该设置位于“设置 > 系统 > 屏幕 > HDR”下 [1]。本应用会在 DirectXUserGlobalSettings 中紧邻窗口化游戏优化的位置设置 AutoHDREnable 令牌。Microsoft 描述了该开关 [1]，但未在文档中说明其背后的注册表值；本应用写入的是 Windows 本身为该开关保存的值。在真实 Windows 环境下测试确认效果之前，此优化项标记为预览状态。

## 为什么可能有帮助
让较旧的游戏在 HDR 显示器上的画面更接近原生 HDR 游戏。

## 依据
这属于视觉偏好选择。Microsoft 表示开启自动 HDR 也会同时开启窗口化游戏优化 [2]，后者会改变 DirectX 10 和 11 游戏在窗口模式下呈现帧的方式。自动 HDR 本身会消耗少量 GPU 计算能力，Microsoft 预计不会对游戏产生显著影响 [3]，且未公布帧率测量数据。

## 权衡与风险
效果因游戏而异；部分游戏可能显得发灰或过亮。如果没有 HDR 显示器或关闭了 HDR，则不会产生任何变化。

## 何时不应使用
如果你没有 HDR 显示器，或者更喜欢游戏原本的画面表现。

## 来源
1. https://support.microsoft.com/en-us/windows/hardware/display-graphics/use-auto-hdr-for-better-gaming-in-windows
2. https://support.microsoft.com/en-us/topic/3f006843-2c7e-4ed0-9a5e-f9389e535952
3. https://devblogs.microsoft.com/directx/auto-hdr-preview-for-pc-available-today/
