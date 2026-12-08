# 硬件加速 GPU 计划 (HAGS)

## 摘要
让显卡自行调度工作，而不是交由 CPU 线程处理。启用 DLSS Frame Generation 需要此项；若不使用 Frame Generation，则没有文档记录的可测量收益。

## 工作原理
自 WDDM 2.7 起，Windows 可以将大部分 GPU 调度工作交给显卡上的专用处理器，而不是高优先级 CPU 线程 [1]。仅支持的 GPU 和驱动程序会使用它。值 HwSchMode = 2 会将其开启；它在重启后生效。它是 设置 > 系统 > 屏幕 > 显示卡 中“硬件加速 GPU 计划”开关背后的数值；Microsoft 未单独公开该数值。独立教程表明 2 会开启该开关，1 会将其关闭 [4][5]。

## 为什么可能有帮助
在 NVIDIA RTX 40 和 50 显卡上，DLSS Frame Generation 仅在开启此设置时才能工作 [2]。不使用 Frame Generation 时，Microsoft 将这一变化描述为用户应当几乎察觉不到 [1]。

## 依据
Microsoft 于 2020 年将该设置作为可选功能引入，并预计不会带来明显的可见变化 [1]。NVIDIA 的 Frame Generation 集成指南将其列为必要条件：如果关闭，Frame Generation 将不可用 [2]。我们未找到厂商发布的常规渲染性能提升测试数据。

## 权衡与风险
如果更改后出现卡顿、黑屏，或录制与悬浮窗软件问题，请将其重新关闭（在支持 Frame Generation 的 GPU 上会同时禁用 Frame Generation）。

## 何时不应使用
在支持 Frame Generation 的显卡上应保持开启。在其他显卡上没有文档记录的收益。Intel Arc A 系列显卡不支持此功能 [3]。

## 来源
1. https://devblogs.microsoft.com/directx/hardware-accelerated-gpu-scheduling/
2. https://github.com/NVIDIA-RTX/Streamline/blob/main/docs/ProgrammingGuideDLSS_G.md
3. https://www.intel.com/content/www/us/en/support/articles/000056788/graphics.html
4. https://winaero.com/turn-on-or-off-hardware-accelerated-gpu-scheduling-in-windows-10/
5. https://itechtics.com/hardware-accelerated-gpu/
