# 关闭 Windows Ink 工作区

## 摘要
关闭 Windows Ink 工作区（用于便笺和屏幕草图的手写笔面板）。适用于专业版、企业版和教育版。

## 工作原理
策略 AllowWindowsInkWorkspace 有三个取值：0 表示禁用 Ink 工作区访问，1 表示启用但不在锁屏界面上显示，2 表示在所有位置启用（默认）[1]。本应用将其设置为 0 [1]。

## 为什么可能有帮助
在没有手写笔的电脑上并不需要此功能；在支持手写笔的电脑上，可以避免误触笔身按钮时意外打开该面板。

## 依据
这是一项有文档记录的 Windows 策略 [1]。对帧率或延迟没有影响。

## 权衡与风险
用于打开 Ink 工作区的手写笔快捷方式将停止工作。

## 何时不应使用
如果你需要配合手写笔使用 Ink 工作区。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-windowsinkworkspace
