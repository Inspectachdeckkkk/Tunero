# 关闭保留存储空间

## 摘要
释放 Windows 为更新、临时文件和缓存保留的空间。在容量较小的驱动器上，这可能会导致后续更新因空间不足而失败。

## 工作原理
Windows 会保留部分驱动器空间，以便在无需你手动清理空间的情况下下载并安装更新，同时将该空间用于存放临时文件和缓存 [1][2]。本应用使用 `DISM /Set-ReservedStorageState /State:Disabled` 将其关闭 [1]。如果当前有更新正在使用该空间，DISM 会拒绝执行，请稍后再试 [1]。“撤销”可将其重新开启。

## 为什么可能有帮助
在较小的系统盘上，释放出的保留空间可能正好决定一次游戏更新能否装下。

## 依据
由 Microsoft 官方记录 [1][2]。你可以在“设置 > 系统 > 存储 > 系统和保留空间”中查看其占用大小 [2]；该项不会改变任何性能。

## 权衡与风险
Windows 更新将重新需要可用的剩余空间：如果驱动器接近已满，更新可能会失败，直到你释放空间或撤销此优化项。Microsoft 对受管电脑的官方建议是仅在更新前后临时关闭它 [1]。

## 何时不应使用
如果驱动器有充足的可用空间，或者你不会在大型 Windows 更新前检查可用空间。

## 来源
1. https://learn.microsoft.com/en-us/windows-hardware/manufacture/desktop/dism-storage-reserve?view=windows-11
2. https://support.microsoft.com/en-us/windows/experience/storage-filemanagement/storage-settings-in-windows
