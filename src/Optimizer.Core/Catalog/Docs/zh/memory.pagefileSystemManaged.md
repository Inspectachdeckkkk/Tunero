# 由 Windows 管理页面文件

## 摘要
将页面文件恢复为“自动管理所有驱动器的分页文件大小”。可修复因关闭页面文件或设置过小而导致的崩溃和内存不足错误。

## 工作原理
提交限制（程序可保留的最大内存量）等于物理内存加上所有页面文件之和 [1]。旧指南常建议关闭页面文件或设置较小的固定大小。本应用会将 PagingFiles 值设为 ?:\pagefile.sys。这是在 Windows 对话框中勾选“自动管理所有驱动器的分页文件大小”时写入的值；Microsoft 并未单独公开说明该值。之后 Windows 会自行调整页面文件大小，上限为内存的 3 倍或 4 GB（取较大值），且不超过驱动器容量的八分之一 [2]。重启后生效。

## 为什么可能有帮助
当程序达到提交限制时，Windows 可能会卡死、崩溃或弹出内存不足错误 [1]。由系统管理的页面文件会在提交内存接近限制时自动扩容 [2]。

## 依据
默认情况下，Windows 会自行管理页面文件 [2]。此外，系统崩溃后保存内存转储也需要页面文件或专用转储文件 [2]。

## 权衡与风险
会占用系统驱动器上的磁盘空间，最高不超过上述上限。

## 何时不应使用
仅当你是有意设置了自定义大小并了解工作负载的峰值提交内存时，才保留自定义大小。如果你在 C: 盘上已经使用“系统管理的大小”，实际不会有任何变化，不过本应用仍会将其显示为未应用。

## 来源
1. https://learn.microsoft.com/en-us/troubleshoot/windows-client/performance/introduction-to-the-page-file
2. https://learn.microsoft.com/en-us/troubleshoot/windows-client/performance/how-to-determine-the-appropriate-page-file-size-for-64-bit-versions-of-windows
