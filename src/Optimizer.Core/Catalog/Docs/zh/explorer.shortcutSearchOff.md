# 损坏的快捷方式：禁止搜索驱动器

## 摘要
当快捷方式的目标文件不存在时，Windows 会立即提示找不到文件，而不再搜索各个驱动器来查找目标。

## 工作原理
如果没有这些策略，Windows 会尝试查找快捷方式丢失的目标：它会搜索快捷方式关联的所有路径，并使用 NTFS 文件跟踪 [1]。`NoResolveSearch = 1` 会跳过全盘驱动器搜索，`NoResolveTrack = 1` 会跳过文件 ID 跟踪 [1]。随后 Windows 会直接显示找不到该文件的提示 [1]。

## 为什么可能有帮助
点击旧快捷方式时，无需在慢速驱动器或网络驱动器上等待，也不会产生磁盘搜索活动。

## 依据
属于 Microsoft 官方文档记录的 Windows 策略 [1]。对帧率或延迟没有影响。

## 权衡与风险
指向已移动文件的快捷方式不会自动修复；你需要重新创建一个。

## 何时不应使用
如果你经常移动文件并依赖快捷方式自动找回它们。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-admx-startmenu
