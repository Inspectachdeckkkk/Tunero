# 开启 TRIM

## 摘要
重新开启 TRIM，使 Windows 能通知 SSD 哪些数据块已空闲。Windows 默认已开启该功能；仅当它被关闭时才需要此项。

## 工作原理
当你删除文件时，Windows 只会将相应空间标记为可用。TRIM 会将该信息传递给 SSD，使其能够在后台擦除这些数据块。将 `DisableDeleteNotification = 0` 即可启用（与 `fsutil behavior set DisableDeleteNotify 0` 效果相同） [1]。

## 为什么可能有帮助
启用 TRIM 后，SSD 能在文件删除后立即获知哪些块已空闲，并在后台提前做好准备。若未启用，驱动器只能等到这些块被新数据覆写时才得知。

## 依据
除非管理员手动关闭，否则 NTFS 默认开启 TRIM [1]。更改此设置无需重启 [1]。

## 权衡与风险
Microsoft 指出，某些设备在开启删除通知后可能会变慢 [1]；这是唯一有文档记录的关闭 TRIM 的原因。如果组策略已为所有卷关闭了 TRIM [2]，则在移除该策略前此设置不会生效。

## 何时不应使用
仅当你的硬盘制造商明确要求对该硬盘关闭 TRIM 时才不要使用。

## 来源
1. https://learn.microsoft.com/en-us/windows-server/administration/windows-commands/fsutil-behavior
2. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-admx-filesys
