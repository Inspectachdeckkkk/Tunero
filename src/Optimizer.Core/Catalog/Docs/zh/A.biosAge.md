# BIOS 已超过一年未更新

## 摘要
::: status Info
{{board}} 的 BIOS 发布至今已超过一年。建议检查是否有新版本；更新通常可以修复稳定性与兼容性问题。
:::
::: status Ok,Unknown,Problem,Unsupported
检查 BIOS 的发布年限。
:::

## 为什么重要
BIOS 更新通常包含新的处理器微码、兼容性修复以及安全修复。例如，Intel 和 AMD 都会通过 BIOS 更新发布处理器稳定性修复和系统卡顿修复 [1][2]。部分更新还会增加对 Smart Access Memory（Resizable BAR）等功能的支持 [3]。并非每次更新都与游戏相关，而且如果厂商已停止为旧主板发布更新，也就没有新版本可用。因此本项仅作为提示信息，而非问题。

## 我们如何检测
我们从 Windows 中读取 BIOS 的发布日期和版本号。

## 如何修复
::: ifnot laptop
1. 打开 {{board}} 的支持页面，并将最新 BIOS 版本与你当前的版本进行对比。
::: if supportUrl
   支持页面：{{supportUrl}}
:::
2. 阅读更新说明。如果其中修复了与你相关的问题，请按说明书中的方法进行更新（通常使用 U 盘配合 BIOS 内置的刷写工具）。
3. **BitLocker：**如果已开启 BitLocker 或设备加密，请先挂起保护（开始 > **管理 BitLocker** > **挂起保护**）或准备好恢复密钥；恢复密钥通常保存在你的 Microsoft 账户中。更新 BIOS 或更改 TPM、启动配置可能会导致 Windows 在下次启动时要求输入恢复密钥 [4][5]。
4. 更新过程中切勿关闭电脑电源。更新后 BIOS 设置可能会被重置：如有需要，请重新开启 XMP 或 EXPO、安全启动（Secure Boot）和 TPM。
:::
::: if laptop
1. 笔记本电脑的 BIOS 更新通常来自厂商的支持应用或官网，有时也会通过 Windows 更新推送。更新前请接通电源适配器。
2. **BitLocker：**如果已开启 BitLocker 或设备加密，请先挂起保护（开始 > **管理 BitLocker** > **挂起保护**）或准备好恢复密钥；恢复密钥通常保存在你的 Microsoft 账户中。更新 BIOS 可能会导致 Windows 在下次启动时要求输入恢复密钥 [4][5]。
:::

## 如何验证修复
重新运行扫描。BIOS 日期应已更新。

## 来源
1. https://www.intel.com/content/www/us/en/support/articles/000102331/processors.html
2. https://www.amd.com/en/resources/support-articles/faqs/PA-410.html
3. https://www.amd.com/en/legal/claims/gaming-details.html
4. https://learn.microsoft.com/en-us/windows/security/operating-system-security/data-protection/bitlocker/recovery-overview
5. https://learn.microsoft.com/en-us/windows/security/operating-system-security/data-protection/bitlocker/operations-guide
