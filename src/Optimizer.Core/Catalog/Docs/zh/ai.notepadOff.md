# 记事本：关闭 AI 功能

## 摘要
关闭 Windows 记事本中的 AI 功能，例如重写和总结文本。

## 工作原理
记事本策略 DisableAIFeaturesInNotepad 会在 SOFTWARE\Policies\WindowsNotepad 下写入 DisableAIFeatures = 1；启用后，用户将无法访问记事本中的 AI 功能 [1]。该策略需要 Windows 11 22H2 或更高版本，以及记事本 11.2503.16.0 或更高版本 [1]。

## 为什么可能有帮助
记事本保持为纯文本编辑器，不会因误点击而将文本发送至 AI 服务。

## 依据
已记录的记事本策略 [1]。对帧率或延迟没有影响。

## 权衡与风险
记事本中的 AI 按钮将会消失。

## 何时不应使用
如果你会使用记事本的 AI 功能来重写或总结文本。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/manage-notepad
