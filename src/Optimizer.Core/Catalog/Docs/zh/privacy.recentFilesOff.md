# 不在“开始”菜单、跳转列表和文件资源管理器中显示最近打开的文件

## 摘要
关闭“在“开始”菜单、跳转列表和文件资源管理器中显示最近打开的项目”设置，使其不再显示最近打开的文件。

## 工作原理
Microsoft 指出，在 HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced 下设置 Start_TrackDocs = 0 是通过注册表关闭“开始”菜单中推荐文件的做法；它对应“设置 > 个性化 > 开始”中的“在“开始”菜单、跳转列表和文件资源管理器中显示最近打开的项目”开关 [1]。

## 为什么可能有帮助
与你共享屏幕或观看你屏幕的人不会看到你最近打开过哪些文件。

## 依据
由 Microsoft 官方文档记录 [1]。该列表仅存储在此电脑本地，因此此设置主要控制他人能看到的内容。属于隐私设置，对帧率或延迟没有影响。

## 权衡与风险
无法再从“开始”菜单、任务栏跳转列表或文件资源管理器主页快速访问最近使用的文件。

## 何时不应使用
如果你习惯从“最近”列表中重新打开文件。

## 来源
1. https://learn.microsoft.com/en-us/windows/privacy/manage-connections-from-windows-operating-system-components-to-microsoft-services
