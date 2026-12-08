# 游戏访问：反作弊系统要求

## 摘要
::: status Problem
已安装的反作弊系统（{{antiCheats}}）需要一项在此电脑上处于关闭状态的安全功能。在开启该功能之前，其游戏将无法启动。
:::
::: status Info
::: variant sometimes
所有必需功能均已开启。{{antiCheats}} 在部分游戏、模式或账户中可能会要求更多功能，例如 UEFI 启动、安全启动、TPM 2.0、VBS、内存完整性或 IOMMU。详细信息中会列出每一项。
:::
::: variant baseline
缺少 UEFI 启动、安全启动或 TPM 2.0。使用严格反作弊系统的游戏（Valorant、FACEIT、Battlefield 6、Call of Duty）将无法启动。
:::
:::
::: status Ok
::: variant none
未发现内核级反作弊系统。UEFI 启动、安全启动和 TPM 2.0 均已开启，这是使用严格反作弊系统的游戏所需的最低要求。
:::
::: variant default
已安装的反作弊系统所需的每项安全功能均已开启。
:::
:::
::: status Unknown,Unsupported
显示内核级反作弊系统在游戏启动前会检查的安全功能。这关系到能否进入游戏，而不是帧率（FPS）。
:::

## 为什么重要
目前有多款反作弊系统仅允许在具有可信启动链的电脑上进行游戏。如果缺少必需的功能，游戏会报错并无法启动。因此，本应用绝不会为了提升性能而建议关闭这些功能，并且在已安装严格反作弊系统的情况下，如果某项更改会关闭这些功能，本应用会在执行前要求你确认。Call of Duty（Black Ops 7、Warzone、Modern Warfare 4）也要求开启 TPM 2.0 以及配合 UEFI 启动使用的安全启动 [11]。
::: if vanguard
**Riot Vanguard**（Riot 游戏）需要 TPM 2.0 和安全启动 [2][3]。根据电脑情况，它还可能在游戏启动前要求开启内存完整性（HVCI）和 IOMMU [1]。当 Vanguard 报告 VAN: RESTRICTION 时，它需要固件 TPM（Intel PTT 或 AMD fTPM）；独立的 TPM 模块在此时是不够的 [3]。
:::
::: if faceit
自 2025 年 11 月 25 日起，**FACEIT** 要求所有玩家均开启 UEFI 启动、TPM 2.0 和安全启动 [4]。IOMMU 与基于虚拟化的安全性（VBS）正在分批强制启用，目前已有许多玩家以及所有 Elo 分数高于 3,000 的玩家被要求开启 [4][5]。部分玩家还会被要求开启内存完整性 [6]。
:::
::: if javelin
**EA Javelin** 在部分 EA 游戏中可能会要求开启安全启动。EA 从 Battlefield 2042 开始引入可配置的安全启动要求，而 Battlefield 6 要求开启安全启动和 TPM 2.0 [7][8]。
::: if unverified_javelin
用于检测 Javelin 的服务名称尚未确认，因此该条目被标记为未验证。
:::
:::
::: if eac
**Easy Anti-Cheat** 没有固定要求。每款游戏的开发者都可以针对部分模式、部分账户或所有玩家要求开启安全启动、TPM 或 IOMMU [9]。在 Windows 预览体验版（Insider 和 Beta 版本）上，通过 Epic Online Services 使用该反作弊系统的游戏要求开启安全启动、TPM 和内存完整性 [10]。
:::

## 我们如何检测
我们会读取固件类型（UEFI 或传统 BIOS）、安全启动状态、TPM 版本、基于虚拟化的安全性与内存完整性状态（`Win32_DeviceGuard`）[14]、IOMMU 支持情况（Windows 为基于虚拟化的安全性所报告的 DMA 保护）[14]，以及系统磁盘的分区样式。已安装的反作弊系统通过其服务和驱动程序注册信息来识别，因此按需加载模式下的 Vanguard 也能被检测到。即使 Windows 未报告 DMA 保护，IOMMU 也可能处于开启状态，因此该项显示“未知”并不构成问题。当 Windows 无法报告基于虚拟化的安全性状态时，内存完整性会记为“未知”，而不是“关闭”。

## 如何修复
1. **BitLocker：** 如果已开启 BitLocker 或设备加密，请先暂停保护（开始 > **管理 BitLocker** > **暂停保护**），或提前准备好恢复密钥（通常保存在你的 Microsoft 账户中）。更新 BIOS 或更改 TPM 或启动配置可能会导致 Windows 在下次启动时要求输入恢复密钥 [15][16]。
::: if mbr
2. **UEFI 与 GPT：** 系统磁盘当前使用 MBR。请以管理员身份运行命令提示符，先使用 `mbr2gpt /validate /allowFullOS` 进行检查，再使用 `mbr2gpt /convert /allowFullOS` 进行转换。执行此操作前必须先暂停 BitLocker 保护。转换完成后，请在 BIOS 中切换为仅限 UEFI（关闭 CSM），否则 Windows 将无法启动 [12]。请先备份你的数据。
:::
::: ifnot mbr
2. **UEFI：** 在 BIOS 中禁用 **CSM**（传统启动），使电脑以纯 UEFI 模式启动。
:::
3. **安全启动：** 在 BIOS 的启动或安全页面中，将安全启动（Secure Boot）设为 **Enabled**（在华硕主板上：OS Type 设为 **Windows UEFI mode**）。部分主板需要先执行“Install default Secure Boot keys”（安装默认安全启动密钥）。
4. **TPM 2.0：** 在 BIOS 中启用 **Intel PTT** 或 **AMD fTPM**，通常位于“Security”或“Trusted Computing”菜单下 [5]。
5. **虚拟化：** 在 BIOS 中启用 **Intel Virtualization Technology (VT-x)** 或 **SVM Mode**（AMD）。内存完整性和 VBS 需要此功能 [6][13]。
6. **内存完整性与 VBS：** 打开 Windows 安全中心 > 设备安全性 > **内核隔离详细信息** > **内存完整性**，然后重启 [13][14]。内存完整性是 VBS 的一项功能，因此开启它也会同时开启 VBS [14]。部分驱动程序与内存完整性不兼容，可能会导致错误，或在极少数情况下引发蓝屏 [14]。
7. **IOMMU：** 在 BIOS 中启用 **VT-d**（Intel）或 **IOMMU** / **AMD-Vi**（AMD）[5]。

## 如何验证修复
再次运行扫描。每项必需的项目都应显示“是”或“正在运行”。各反作弊系统自己的错误代码页面会列出它具体检查的要求。

## 来源
1. https://support.riotgames.com/riot/performance/vanguard-security-requirements
2. https://support.riotgames.com/en-us/riot/client/error-van-9003/
3. https://support.riotgames.com/en-us/riot/client/enable-tpm-20
4. https://support.faceit.com/hc/en-us/articles/23117375791772-How-can-I-check-if-I-need-to-make-any-changes-to-my-PC-before-using-the-FACEIT-Anti-Cheat
5. https://support.faceit.com/hc/en-us/articles/23117181142556-Windows-Security-Requirements-FAQ
6. https://support.faceit.com/hc/en-us/articles/22851956652956-Known-issues-with-Anti-Cheat-Requirements
7. https://www.ea.com/games/battlefield/battlefield-6/news/secure-boot-information
8. https://www.ea.com/news/ea-javelin-anticheat-2026-update
9. https://www.easy.ac/support/articles/additional-security-requirements
10. https://dev.epicgames.com/docs/epic-online-services/trust-and-safety/anti-cheat-interfaces/anti-cheat-interfaces
11. https://support.activision.com/articles/trusted-platform-module-and-secure-boot
12. https://learn.microsoft.com/en-us/windows/deployment/mbr-to-gpt
13. https://support.microsoft.com/en-us/windows/security/windows-security/device-security-in-the-windows-security-app
14. https://learn.microsoft.com/en-us/windows/security/hardware-security/enable-virtualization-based-protection-of-code-integrity
15. https://learn.microsoft.com/en-us/windows/security/operating-system-security/data-protection/bitlocker/recovery-overview
16. https://learn.microsoft.com/en-us/windows/security/operating-system-security/data-protection/bitlocker/operations-guide
