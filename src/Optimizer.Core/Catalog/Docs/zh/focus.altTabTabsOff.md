# Alt+Tab：仅显示打开的窗口

## 摘要
Alt+Tab 仅显示打开的窗口，不再包含 Microsoft Edge 中的浏览器选项卡。适用于专业版及以上版本；Microsoft 将此策略标记为预览版。

## 工作原理
BrowserAltTabBlowout 策略控制应用选项卡是否出现在 Alt+Tab 中 [1]。设为“仅打开的窗口”即可关闭此功能 [1]。本应用会在用户策略项中将 MultiTaskingAltTabFilter 设为 4。Microsoft 指出该策略处于预览阶段，旨在用于测试 [1]；在 Windows 11 26H2 的测试中，应用后“设置 > 多任务”中该设置显示被锁定为“不显示选项卡”，撤销后恢复默认值。

## 为什么可能有帮助
当 Edge 选项卡不再占满列表时，使用 Alt+Tab 在游戏和其他窗口之间切换会更快捷。

## 依据
官方文档记录该策略自 Windows 11 21H2 起适用于专业版、企业版和教育版 [1]。对帧率或延迟没有影响。

## 权衡与风险
Edge 选项卡不再作为独立条目出现在 Alt+Tab 中；你需要在 Edge 内部切换选项卡。

## 何时不应使用
如果你习惯通过 Alt+Tab 在 Edge 选项卡之间跳转。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-multitasking
