# 打开方式：关闭 Store 搜索与新应用通知

## 摘要
从“打开方式”对话框中移除“在 Microsoft Store 中查找应用”，并停止显示“有新应用可以打开此文件类型”的通知。

## 工作原理
`ShellNoUseStoreOpenWith`（`NoUseStoreOpenWith = 1`）会为没有关联应用的文件类型从“打开方式”对话框中移除“在 Microsoft Store 中查找应用”选项 [1]。`NoNewAppAlert = 1` 会关闭新安装的应用可处理某类文件或协议时的通知 [2]。

## 为什么可能有帮助
安装应用后提示更少，误打开未知文件时也不会跳转到 Store 页面。

## 依据
属于 Microsoft 官方文档记录的 Windows 策略 [1][2]。对帧率或延迟没有影响。

## 权衡与风险
对于未知文件类型，需要由你自行选择已安装的应用；新安装的应用也不会主动提示它可以打开你的文件。

## 何时不应使用
如果你会通过“打开方式”对话框在 Store 中查找应用。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-admx-icm
2. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-admx-windowsexplorer
