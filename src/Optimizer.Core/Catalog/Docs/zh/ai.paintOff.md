# 画图：关闭 Cocreator、生成式填充和 Image Creator

## 摘要
关闭 Windows 画图中的生成式 AI 功能：Cocreator、生成式填充和 Image Creator。适用于专业版、企业版和教育版。

## 工作原理
位于 SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\Paint 下的三项 Windows 策略：将 DisableCocreator、DisableGenerativeFill 和 DisableImageCreator 设为 1，即可在画图中禁用这些功能 [1]。Microsoft 列明它们适用于专业版、企业版和教育版 [1]。

## 为什么可能有帮助
画图保持为纯粹的绘图应用，你在其中绘制或输入的内容都不会发送到 AI 服务。

## 依据
已记录的 Windows 策略 [1]。画图中的“生成式擦除”和“删除背景”没有已记录的策略，因此它们会保留。在画图 11.2605 的虚拟机测试中，部分工具为它们设置的值（DisableGenerativeErase、DisableRemoveBackground）未产生任何变化，而 Image Creator 则随此优化项一起消失。对帧率或延迟没有影响。

## 权衡与风险
画图中的 AI 按钮将会消失。

## 何时不应使用
如果你使用画图的 AI 功能来创作图像。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-windowsai
