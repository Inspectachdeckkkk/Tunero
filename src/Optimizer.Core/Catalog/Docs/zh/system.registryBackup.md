# 将注册表备份到 RegBack 文件夹

## 摘要
Windows 会在每次重启后以及按计划重新将系统注册表复制到 RegBack 文件夹，恢复至 Windows 10 1803 之前的行为。会占用部分磁盘空间；对游戏没有影响。

## 工作原理
自 Windows 10 版本 1803 起，Windows 不再将注册表配置单元备份到 `\Windows\System32\config\RegBack`，其中的文件大小为 0 KB。Microsoft 记录了如何恢复原有行为：在 `Session Manager\Configuration Manager` 下设置 `EnablePeriodicBackup = 1`，然后重启 [1]。Windows 随后会在重启时备份注册表，并创建 `RegIdleBackup` 计划任务以进行后续备份 [1]。

## 为什么可能有帮助
除了还原点和本应用自身的备份之外，保存一份注册表配置单元副本可以在注册表受损时提供多一种恢复途径。

## 依据
Microsoft 官方记录了该设置及备份任务 [1]。相关文档针对 Windows 10 编写；其在 Windows 11 上是否以完全相同的方式运行尚未得到 Microsoft 确认，该项已列入本应用的虚拟机测试计划。Microsoft 建议使用还原点来恢复受损的注册表 [1]。

## 权衡与风险
备份副本会占用磁盘空间；Microsoft 当初关闭此备份正是为了减少 Windows 的磁盘占用 [1]。从 RegBack 还原需要进入 Windows 恢复环境执行手动恢复操作。撤销此优化项会移除该设置，但 `RegIdleBackup` 任务及已生成的备份副本可能会保留下来。

## 何时不应使用
如果磁盘空间紧张，或者你平时已依赖还原点和系统映像进行恢复。

## 来源
1. https://learn.microsoft.com/en-us/troubleshoot/windows-client/installing-updates-features-roles/system-registry-no-backed-up-regback-folder
