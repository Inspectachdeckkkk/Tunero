# 关闭 Click to Do

## 摘要
关闭 Click to Do（它会截取屏幕并针对屏幕上的内容提供操作建议）。这是适用于专业版、企业版和教育版的已记录 Windows 策略。

## 工作原理
启动 Click to Do 时，它会截取屏幕截图并在电脑本地进行分析，从而针对屏幕上的文本或图像提供操作建议 [1]。将策略 DisableClickToDo 设为 1 会移除 Click to Do 及其入口点 [1]。Microsoft 列明此策略适用于专业版、企业版和教育版 [1]。

## 为什么可能有帮助
Click to Do 不会再捕获和分析屏幕上的任何内容，其入口点也不会再出现。

## 依据
已记录的 Windows 策略 [1]。Click to Do 仅存在于 Copilot+ PC 上；在其他设备上，此策略不会带来你能察觉到的变化。没有已发布的游戏性能测试数据。

## 权衡与风险
在撤销此更改之前，Click to Do 及其快捷操作将不可用。

## 何时不应使用
如果你日常会使用 Click to Do。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-windowsai
