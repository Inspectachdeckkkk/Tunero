# 登录界面：清除背景模糊

## 摘要
显示不带磨砂模糊效果的登录界面背景。

## 工作原理
“系统 > 登录”下的“显示清晰的登录背景”策略（DisableAcrylicBackgroundOnLogon = 1）会关闭登录界面背景上的亚克力模糊效果 [1]。

## 为什么可能有帮助
你可以在登录界面看到清晰锐利的锁屏图片。

## 依据
这是一项有文档记录的 Windows 策略 [1]。属于视觉外观选择，对帧率或延迟没有影响。

## 权衡与风险
除了外观变化外没有其他影响。

## 何时不应使用
如果你更喜欢模糊背景效果。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-admx-logon
