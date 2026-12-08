# 禁用 Xbox 按钮打开 Game Bar

## 摘要
手柄上的 Xbox 按钮将不再打开 Game Bar，因此在游戏中按下它不会弹出悬浮窗。Microsoft 未公开该数值，但已经过测试。

## 工作原理
Game Bar 有一项设置允许手柄的 Xbox 按钮打开它。本应用设置 UseNexusForGameBarEnabled = 0，这是 Win11Debloat 为该设置写入的值 [1]。它是 设置 > 游戏 > Game Bar 中“允许控制器打开 Game Bar”背后的注册表值。Microsoft 未公开此数值。

## 为什么可能有帮助
误按 Xbox 按钮时不会再打断游戏，且该按钮可留给 Steam Big Picture 等启动器使用。

## 依据
在 Windows 11 内部版本 26300 的虚拟机测试中，应用后“设置”中的“允许控制器打开 Game Bar”显示为关闭，撤销后恢复为开启。对帧率或延迟无影响。

## 权衡与风险
按 Windows + G 仍可打开 Game Bar。

## 何时不应使用
如果你习惯用手柄打开 Game Bar。

## 来源
1. https://github.com/Raphire/Win11Debloat/blob/master/Regfiles/Disable_Game_Bar_Integration.reg
