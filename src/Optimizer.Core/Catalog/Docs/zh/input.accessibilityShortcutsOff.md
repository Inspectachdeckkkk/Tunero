# 关闭粘滞键、筛选键和切换键快捷键

## 摘要
连按五次 Shift、长按右 Shift 或长按 Num Lock 将不再开启粘滞键、筛选键或切换键，也不会在游戏中弹出提示窗口。

## 工作原理
这些键盘辅助功能各自都有一个快捷键标志 [1][2][3]：粘滞键在连按五次 Shift 后开启，筛选键在长按右 Shift 八秒后开启，切换键在长按 Num Lock 八秒后开启。本应用通过 SystemParametersInfo 仅清除这些快捷键标志并将其保存到你的用户配置文件中 [4]；功能本身的开启状态保持不变。本应用仅在你的个人账户下运行时才会修改此设置（即通常通过 UAC 提示运行的场景）。

## 为什么可能有帮助
在需要频繁按 Shift 的游戏中，快速连按五次会弹出粘滞键提示，并可能使你切出游戏。

## 依据
基于公开的 Windows 接口 [1][2][3][4]。它可避免中断操作，但不会改变帧率或延迟。

## 权衡与风险
需要这些功能的用户可以通过“设置 > 辅助功能 > 键盘”开启，而不是使用快捷键。

## 何时不应使用
如果你或此电脑的其他使用者习惯通过键盘快捷键开启这些功能，请勿使用。

## 来源
1. https://learn.microsoft.com/en-us/windows/win32/api/winuser/ns-winuser-stickykeys
2. https://learn.microsoft.com/en-us/windows/win32/api/winuser/ns-winuser-filterkeys
3. https://learn.microsoft.com/en-us/windows/win32/api/winuser/ns-winuser-togglekeys
4. https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-systemparametersinfow
