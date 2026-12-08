# Windows 安装在机械硬盘上

## 摘要
::: status Problem
Windows 正运行在机械硬盘 {{disk}} 上。与固态硬盘（SSD）相比，系统启动、更新以及游戏加载速度会慢得多。
:::
::: status Ok,Unknown,Info,Unsupported
检查 Windows 是否安装在 SSD 上。
:::

## 为什么重要
Windows 会持续读取大量小文件：包括开机启动、系统更新、页面文件、着色器缓存以及游戏加载时。机械硬盘每次随机读取前都必须等待盘片旋转到位：在 7200 rpm 下旋转一圈需要 8.3 ms，因此甚至在磁头移动之前，平均就需要等待约 4.2 ms [1]。SSD 没有机械运动部件，耗时仅为其零头。当 Windows 安装在机械硬盘上时，只要系统在后台读写磁盘，游戏就可能出现卡顿。

## 我们如何检测
我们定位存放 Windows 卷的磁盘，并从 Windows 存储管理接口读取其介质类型。

## 如何修复
1. 加装一块 SSD（如果主板有 M.2 插槽优先选择 NVMe，否则选择 SATA）。
2. 迁移 Windows：在 SSD 上全新安装系统（最干净），或使用 SSD 厂商提供的迁移工具克隆现有系统。
3. **BitLocker：** 如果开启了 BitLocker 或设备加密，在克隆或更换启动盘前请先暂停保护（开始 > **管理 BitLocker** > **暂停保护**），或提前准备好恢复密钥（通常保存在你的 Microsoft 账户中）。更改启动配置可能导致 Windows 在下次启动时要求输入恢复密钥 [2][3]。
4. 完成后，在 BIOS 中将 SSD 设为第一启动盘。原有的机械硬盘可保留用于存放文件和媒体资料。

## 如何验证修复
重新运行扫描。Windows 所在磁盘的介质类型应显示为“SSD”。

## 来源
1. https://www.seagate.com/files/www-content/product-content/barracuda-fam/barracuda-new/en-us/docs/100817550m.pdf
2. https://learn.microsoft.com/en-us/windows/security/operating-system-security/data-protection/bitlocker/recovery-overview
3. https://learn.microsoft.com/en-us/windows/security/operating-system-security/data-protection/bitlocker/operations-guide
