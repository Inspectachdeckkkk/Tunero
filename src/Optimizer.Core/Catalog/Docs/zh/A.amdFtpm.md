# AMD fTPM 卡顿（AM4）

## 摘要
::: status Problem
这台 AM4 台式机正在使用 AMD 固件 TPM，但其 BIOS 版本早于 AMD 修复系统短暂卡顿问题的版本（AGESA 1.2.0.7）。请更新 BIOS。
:::
::: status Ok
当前 BIOS 已包含 AMD 针对固件 TPM 所致卡顿问题的修复。
:::
::: status Unknown,Info,Unsupported
检查使用 AMD fTPM 的 AM4 台式机是否已包含针对间歇性系统卡顿的 BIOS 修复。
:::

## 为什么重要
AMD 发现，在部分 Ryzen 系统上，固件 TPM（fTPM）有时访问主板闪存芯片耗时过长，会导致整个系统短暂无响应卡顿 [1]。AMD 在基于 AGESA 1.2.0.7 或更高版本的 BIOS 中提供了修复，自 2022 年 5 月初起由各主板厂商陆续发布 [1]。由于 Windows 11 要求 TPM 2.0 [2]，因此安装 Windows 11 的 AM4 电脑通常会开启 fTPM。

## 我们如何检测
我们会检查该电脑是否为配备 AM4 Ryzen 处理器的台式机，以及当前启用的 TPM 是否来自 AMD（固件 TPM）。配备移动版 Ryzen 处理器的笔记本电脑和迷你主机不会被检测，因为 AMD 的 AGESA 版本要求适用于桌面级 AM4 平台。
::: variant agesa
AGESA 版本直接读取自 BIOS 自身的信息表。
:::
::: variant date
由于该 BIOS 未报告桌面级 AM4 的 AGESA 版本，我们使用其发布日期进行判断：2022 年 5 月及之后的 BIOS 版本通常已包含该修复。
:::

## 如何修复
1. 前往主板厂商支持页面，为你的 {{board}} 下载最新 BIOS，并在更新说明中确认包含 AGESA 1.2.0.7 或更高版本 [1]。
::: if supportUrl
   支持页面：{{supportUrl}}
:::
2. **BitLocker：**如果已开启 BitLocker 或设备加密，请先挂起保护（开始 > **管理 BitLocker** > **挂起保护**）或准备好恢复密钥；恢复密钥通常保存在你的 Microsoft 账户中。更新 BIOS 或更改 TPM、启动配置可能会导致 Windows 在下次启动时要求输入恢复密钥 [3][4]。
3. 按照主板说明书的步骤更新 BIOS。更新过程中切勿关闭电脑电源。
4. 更新完成后，BIOS 设置通常会被重置：如有需要，请重新开启 fTPM、内存配置文件（XMP 或 DOCP）以及安全启动（Secure Boot）。
5. 如果你的主板没有提供已修复的 BIOS，AMD 建议使用独立 TPM 模块（dTPM）作为替代方案。切换 TPM 前请确认主板支持该模块，并先关闭 BitLocker 或设备加密，或备份你的数据 [1]。

## 如何验证修复
重新运行扫描。AGESA 版本或 BIOS 日期应已更新。

## 来源
1. https://www.amd.com/en/resources/support-articles/faqs/PA-410.html
2. https://support.microsoft.com/en-us/windows/windows-11-system-requirements-86c11283-ea52-4782-9efd-7674389a7ba3
3. https://learn.microsoft.com/en-us/windows/security/operating-system-security/data-protection/bitlocker/recovery-overview
4. https://learn.microsoft.com/en-us/windows/security/operating-system-security/data-protection/bitlocker/operations-guide
