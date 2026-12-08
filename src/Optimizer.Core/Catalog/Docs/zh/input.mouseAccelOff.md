# 关闭鼠标加速

## 摘要
关闭“提高指针精确度”，使相同的手部移动距离始终对应相同的光标移动距离。

## 工作原理
开启此选项时，Windows 会应用指针加速：当鼠标移动速度超过两个阈值时，Windows 会放大移动距离 [2]。本应用在你的用户配置文件中将 MouseSpeed（加速级别）、MouseThreshold1 和 MouseThreshold2 设为 0，并将其应用到当前会话 [1]。该设置即“鼠标属性”对话框中的“提高指针精确度”（位于“设置 > 蓝牙和其他设备 > 鼠标 > 其他鼠标设置 > 指针选项”）。

## 为什么可能有帮助
恒定的移动比例可让使用 Windows 光标的游戏（许多策略游戏、较旧的游戏以及菜单界面）中的瞄准和定位更可预测。

## 依据
直接读取原始鼠标输入（WM_INPUT）的游戏获取的是未经指针加速的移动数据，因此该设置不会改变这些游戏中的瞄准表现 [3]。它主要影响使用 Windows 光标的游戏和菜单。

## 权衡与风险
在桌面上刚开始使用时，光标可能会感觉变慢；你可以根据喜好调整指针速度或鼠标 DPI。

## 何时不应使用
如果你更喜欢在桌面上使用带加速的光标移动，且只玩使用原始输入的游戏，请保持开启。

## 来源
1. https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-systemparametersinfow
2. https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-mouse_event
3. https://learn.microsoft.com/en-us/windows/win32/dxtecharts/taking-advantage-of-high-dpi-mouse-movement
