# 禁用摇晃窗口最小化

## 摘要
按住窗口标题栏摇晃时，不再将其他所有窗口最小化。

## 工作原理
“关闭 Aero Shake 窗口最小化鼠标手势”策略（NoWindowMinimizingShortcuts = 1）会阻止在使用鼠标摇晃活动窗口时最小化或还原其他窗口 [1]。该设置会在注销并重新登录后生效。

## 为什么可能有帮助
快速拖动窗口时，不会再误触发导致其他所有窗口突然消失。

## 依据
有明确文档说明的 Windows 策略 [1]。属于个人偏好设置，对帧率或延迟没有影响。

## 权衡与风险
除了失去该手势功能外，没有其他风险。

## 何时不应使用
如果你平时会使用摇晃窗口手势，不建议使用。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-admx-desktop
