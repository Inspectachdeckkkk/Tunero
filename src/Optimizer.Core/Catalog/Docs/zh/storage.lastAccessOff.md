# 关闭 NTFS 最后访问时间戳

## 摘要
停止 NTFS 更新文件和文件夹的最后访问时间。重启后生效。对游戏没有可衡量的影响。

## 工作原理
NTFS 会记录文件或文件夹最后一次被访问的时间。它会先将该时间保存在内存中，随后再写入磁盘，最多延迟一小时写入 [1]。自 Windows 10 版本 1803 起，Windows 可以自行管理此设置（“系统管理”）。值 `0x80000001` 表示“用户管理，关闭更新” [2]，因此 Windows 会保留你的选择。重启后生效 [1]。

## 为什么可能有帮助
Microsoft 指出，关闭最后访问时间更新可以加快文件和目录的访问速度 [1]，因为 NTFS 写入的元数据更少。

## 依据
节省的仅为少量元数据写入。我们未找到任何显示其对游戏有影响的测试数据。

## 权衡与风险
依赖最后访问时间的程序（例如某些备份和归档工具）将无法获取该信息 [1]。

## 何时不应使用
大多数电脑无需开启。如果你使用的备份或清理工具依赖最后访问时间，请跳过此项。

## 来源
1. https://learn.microsoft.com/en-us/windows-server/administration/windows-commands/fsutil-behavior
2. https://support.citrix.com/external/article/CTX338425/pvs-and-mcs-devices-cache-disk-quickly-c.html
