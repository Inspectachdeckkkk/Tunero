# 通过策略关闭 Game Bar 录制

## 摘要
通过有文档记录的策略关闭 Windows 游戏录制和广播，从而停止后台录制。适用于 Pro、Enterprise 和 Education。

## 工作原理
SOFTWARE\Policies\Microsoft\Windows\GameDVR 下的策略 AllowGameDVR = 0 会关闭 Windows 游戏录制和广播功能 [1]。Microsoft 将其列为适用于 Pro、Enterprise 和 Education [1]。它是使用有文档记录的策略来实现“关闭 Game Bar 捕获”借助设置开关背后数值所做之事的方式。

## 为什么可能有帮助
开启后台录制时，Game Bar 会持续录制游戏的最后几分钟，这会使用显卡的视频编码器和驱动器。启用该策略后，Game Bar 不会录制任何内容。

## 依据
这是有文档记录的策略 [1]。只有当后台录制原本处于开启状态时，才可能对游戏产生影响，且具体情况因场景而异。

## 权衡与风险
Game Bar 将无法再录制剪辑或进行广播。使用 NVIDIA App 或 OBS 等其他程序进行录制仍可正常使用。

## 何时不应使用
如果你使用 Game Bar 录制剪辑或推流。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-applicationmanagement
