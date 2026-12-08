# Intel Core Ultra 200S：需含微码 {{min}} 的 BIOS 更新

## 摘要
::: status Problem
当前 BIOS 提供的微码版本早于 {{min}}。Intel 后续为 Core Ultra 200S 发布的更新修复了游戏性能问题。
:::
::: status Ok
当前 BIOS 提供 {{min}} 或更高版本的微码，已包含 Intel 针对 Core Ultra 200S 的游戏性能修复。
:::
::: status Unknown,Info,Unsupported
检查 Core Ultra 200S 台式机处理器是否运行包含 Intel 游戏性能修复的 BIOS 微码。
:::

## 为什么重要
Intel Core Ultra 200S（Arrow Lake）处理器在首发时，在多款游戏中的性能表现低于预期。Intel 排查出五个原因，其中大部分已通过新版 BIOS 以及 Windows 11 内部版本 26100.2314 或更高版本的 Windows 更新得到修复。最后一个问题需要配备微码 {{min}} 及 Intel CSME Firmware Kit 19.0.0.1854v2.2 或更高版本的 BIOS；Intel 预计这能在约 35 款游戏中带来平均个位数百分比的进一步性能提升 [1]。使用较旧版本 BIOS 的主板将缺少这些修复。

## 我们如何检测
我们会读取处理器型号以及由 BIOS 加载的微码修订版本。处理器型号列表和最低微码版本要求均来自目录配置。

## 如何修复
1. 打开主板（{{board}}）的支持页面。
2. **BitLocker：**如果已开启 BitLocker 或设备加密，请先挂起保护（开始 > **管理 BitLocker** > **挂起保护**）或准备好恢复密钥；恢复密钥通常保存在你的 Microsoft 账户中。更新 BIOS 或更改 TPM、启动配置可能会导致 Windows 在下次启动时要求输入恢复密钥 [2][3]。
3. 按照厂商说明，安装列明包含微码 {{min}} 以及 CSME 固件 19.0.0.1854v2.2 或更高版本的最新 BIOS [1]。
4. 安装 Windows 更新，直至 Windows 11 报告内部版本为 26100.2314 或更高版本（设置 > 系统 > 系统信息）[1]。

## 如何验证修复
重新运行扫描。BIOS 提供的微码版本应为 {{min}} 或更高。

## 来源
1. https://community.intel.com/t5/Blogs/Tech-Innovation/Client/Field-Update-1-of-2-Intel-Core-Ultra-200S-Series-Performance/post/1650490
2. https://learn.microsoft.com/en-us/windows/security/operating-system-security/data-protection/bitlocker/recovery-overview
3. https://learn.microsoft.com/en-us/windows/security/operating-system-security/data-protection/bitlocker/operations-guide
