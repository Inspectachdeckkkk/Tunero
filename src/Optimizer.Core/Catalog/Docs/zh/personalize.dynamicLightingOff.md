# 关闭动态光效

## 摘要
关闭 Windows 动态光效，改由键盘、鼠标或电脑制造商的 RGB 软件单独控制灯效。

## 工作原理
“在我的设备上使用动态光效”用于开启或关闭动态光效；关闭后，设备将按无动态光效的方式运行 [1]。应用会将 AmbientLightingEnabled 设置为 0。Microsoft 说明了该开关的作用 [1]，但未公开其背后的注册表值；本应用写入的正是 Windows 自身用于保存该开关状态的值。在真实 Windows 11 26H2 环境中的测试已确认其效果，且撤销操作可将其恢复。

## 为什么可能有帮助
Windows 与硬件厂商的 RGB 控制软件不会再互相抢占灯效控制权。

## 依据
这是一项个人偏好设置，对帧率或延迟没有影响。

## 权衡与风险
你在“设置 > 个性化 > 动态光效”中配置的灯效将停止生效。

## 何时不应使用
如果你正使用 Windows 来控制设备灯光。

## 来源
1. https://support.microsoft.com/en-us/windows/hardware/input-devices/control-dynamic-lighting-devices-in-windows
