# 登录界面自动开启 Num Lock

## 摘要
在登录界面开启 Num Lock，以便立即使用数字小键盘输入 PIN 或密码。

## 工作原理
在登录界面时还没有任何用户登录，因此 Windows 会从登录前使用的设置（HKEY_USERS\.DEFAULT）中读取键盘指示灯状态。其中的 InitialKeyboardIndicators 默认值为 2147483648，表示关闭 Num Lock；设置为 2147483650 则会开启它 [1][2]。Microsoft 并未公开记录此数值。在 Windows 11 26H2 上的测试验证了该效果：重启后使用 2147483650 时可以通过数字小键盘在密码框中输入数字，而使用默认值时则不行，撤销后也会恢复为无法输入。

## 为什么可能有帮助
无需先按 Num Lock 键，即可直接用数字小键盘输入 PIN。

## 依据
这是一项便利性设置，对帧率或延迟没有影响。

## 权衡与风险
该设置会在下次进入登录界面时（重启或注销后）生效。有用户反馈，在开启“快速启动”时，Windows 在开机时并不总是读取该值 [2]。登录后，Num Lock 将遵循你个人账户的设置。

## 何时不应使用
如果笔记本电脑的部分字母键兼作数字小键盘，开启 Num Lock 会将部分字母变成数字。

## 来源
1. https://winaero.com/enable-numlock-logon-screen-windows-10
2. https://learn.microsoft.com/en-us/answers/a/7567804
