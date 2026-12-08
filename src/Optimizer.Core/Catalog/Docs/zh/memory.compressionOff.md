# 关闭内存压缩

## 摘要
停止 Windows 在 RAM 中压缩未使用的内存页。仅在内存达到 16 GB 或以上时提供。效果存在争议：尚无公开的实测数据证明能提升游戏性能。

## 工作原理
当内存趋紧时，Windows 会压缩未使用的内存页并保留在 RAM 中，而不是将其写入磁盘 [2]。这些压缩页保存在 System 进程中，这也是该进程在任务管理器中看起来占用较大的原因 [2]。本应用通过 Disable-MMAgent -MemoryCompression 关闭此功能 [1]。重启后生效。

## 为什么可能有帮助
压缩和解压内存页会占用一定的 CPU 时间。当可用 RAM 充足时，被压缩的内容很少，因此可能节省的开销也很小。

## 依据
Microsoft 添加内存压缩是为了在 RAM 中保留更多数据并提升系统响应速度 [2]。我们未找到来自 Microsoft 或硬件厂商的测试数据表明关闭压缩能提高帧率或减少卡顿。16 GB 的限制是我们出于谨慎设定的阈值，并非官方公布的标准。

## 权衡与风险
当内存不足时，原本会被压缩的内存页将改写到页面文件中，从磁盘读回的速度比直接解压更慢。

## 何时不应使用
如果游戏或其他程序经常占满大部分 RAM，请勿使用。

## 来源
1. https://learn.microsoft.com/en-us/powershell/module/mmagent/disable-mmagent
2. https://blogs.windows.com/windows-insider/2015/08/18/announcing-windows-10-insider-preview-build-10525/
