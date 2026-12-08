# BIOS 中硬件虚拟化已关闭

## 摘要
::: variant antiCheat
BIOS 中的硬件虚拟化已关闭。内存完整性和 VBS 需要它，且已安装的反作弊系统可能会要求启用其中之一（{{antiCheats}}），因此游戏可能无法启动。
:::
::: variant off
BIOS 中的硬件虚拟化（Intel VT-x 或 AMD-V）已关闭。内存完整性以及在 Windows 上运行 Linux 或 Android 应用都需要开启它。
:::
::: variant default
检查 BIOS 中是否已开启硬件虚拟化（Intel VT-x 或 AMD-V）。内存完整性需要此功能。
:::

## 为什么重要
内存完整性（内核隔离）是基于虚拟化的安全性（VBS）的一项功能，运行在 Windows 利用硬件虚拟化创建的隔离环境中 [8]。要使用该功能，必须在 UEFI 或 BIOS 中启用虚拟化 [1]。部分反作弊系统会检查这些功能：Riot Vanguard 会根据电脑配置要求开启内存完整性 [2]，而 FACEIT 则要求同时启用 VBS 和 IOMMU（分批推送），并会要求部分玩家开启内存完整性 [3][7]。虚拟化还允许 Windows 运行其他操作系统，例如 Linux 或 Android 应用 [4]。

仅在 BIOS 中开启虚拟化本身不会改变游戏性能。之后是否开启内存完整性则是一个独立的选项。

## 我们如何检测
我们从 Windows（WMI）读取处理器是否支持虚拟化（`Win32_Processor.VMMonitorModeExtensions`）、固件是否已开启该功能（`VirtualizationFirmwareEnabled`）[5]，以及是否存在虚拟机监控程序（`Win32_ComputerSystem.HypervisorPresent`）[6]。在部分电脑上，当 Windows 虚拟机监控程序正在运行时处理器字段仍会读取为关闭，因此只要检测到虚拟机监控程序正在运行，即视为“已开启”。

## 如何修复
1. **BitLocker：** 在更改 BIOS 设置前，请先检查是否开启了 BitLocker 或设备加密。如果已开启，请先暂停保护（开始 > **管理 BitLocker** > **暂停保护**），或提前准备好恢复密钥（通常保存在你的 Microsoft 账户中）。更新 BIOS 或更改 TPM、启动配置都可能导致 Windows 在下次启动时要求输入恢复密钥 [9][10]。
2. 重启进入 UEFI：**设置 > 系统 > 恢复**，在**高级启动**旁选择**立即重新启动**，然后依次选择**疑难解答 > 高级选项 > UEFI 固件设置**（部分版本显示为“UEFI 设置”）**> 重启** [4]。许多电脑也可以在开机时按 **Del** 或 **F2** 进入。
::: if intel
3. 开启 **Intel Virtualization Technology (VT-x)**，在部分主板上称为 **Intel (VMX) Virtualization Technology**，通常位于 CPU 或 Advanced 页面 [4]。
:::
::: ifnot intel
3. 开启 **AMD Virtualization (AMD-V)** [4]。许多主板将其称为 **SVM Mode** [7]；如果菜单名称不同，请搜索“SVM”或“virtualization”。
:::
4. 保存并退出（通常按 **F10**）。

## 如何验证修复
重新运行扫描。“虚拟化（Intel VT-x 或 AMD-V）已开启”应显示为“是”。

## 来源
1. https://support.microsoft.com/en-us/windows/security/windows-security/device-security-in-the-windows-security-app
2. https://support.riotgames.com/riot/performance/vanguard-security-requirements
3. https://support.faceit.com/hc/en-us/articles/23117181142556-Windows-Security-Requirements-FAQ
4. https://support.microsoft.com/en-us/windows/experience/enable-virtualization-on-windows
5. https://learn.microsoft.com/en-us/windows/win32/cimwin32prov/win32-processor
6. https://learn.microsoft.com/en-us/windows/win32/cimwin32prov/win32-computersystem
7. https://support.faceit.com/hc/en-us/articles/22851956652956-Known-issues-with-Anti-Cheat-Requirements
8. https://learn.microsoft.com/en-us/windows/security/hardware-security/enable-virtualization-based-protection-of-code-integrity
9. https://learn.microsoft.com/en-us/windows/security/operating-system-security/data-protection/bitlocker/recovery-overview
10. https://learn.microsoft.com/en-us/windows/security/operating-system-security/data-protection/bitlocker/operations-guide
