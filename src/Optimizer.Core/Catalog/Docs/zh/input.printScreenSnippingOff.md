# 恢复 Print Screen 键直接复制全屏

## 摘要
按下 Print Screen 键时会将整个屏幕复制到剪贴板，而不是像 Windows 11 内部版本 22621.1928 之后那样打开截图工具。

## 工作原理
自 Windows 11 内部版本 22621.1928 起，Print Screen 键默认打开截图工具 [1]。关闭“使用 Print Screen 键打开屏幕截图”开关后，该按键会将屏幕复制到剪贴板 [1]。本应用将 PrintScreenKeyForSnippingEnabled 设为 0。根据其他应用的情况，此更改可能需要注销或重启才能生效 [1]。Microsoft 未公开该开关背后的注册表值；教程 [1] 给出了该开关写入的值。在真实的 Windows 11 26H2 上的测试已确认其效果，且撤销操作可将其恢复。

## 为什么可能有帮助
按一次即可直接复制屏幕内容，无需框选步骤，例如可以直接粘贴到聊天窗口中。

## 依据
属于个人操作偏好，对帧率或延迟没有影响。

## 权衡与风险
如需截取屏幕的局部区域，请使用 Windows + Shift + S。

## 何时不应使用
如果你习惯使用 Print Screen 键框选屏幕区域，请勿使用。

## 来源
1. https://www.elevenforum.com/t/enable-or-disable-use-print-screen-key-to-open-screen-snipping-in-windows-11.520/
