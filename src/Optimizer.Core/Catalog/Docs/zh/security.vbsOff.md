# 关闭基于虚拟化的安全性和内存完整性

## 摘要
专家模式（安全性权衡）：关闭基于虚拟化的安全性（VBS）和内存完整性（HVCI）。在受 CPU 限制的游戏中实测平均帧率提升 6%，1% 低帧率提升 8%，在不支持 MBEC/GMET 的处理器上提升更多。部分反作弊系统要求开启此功能。

## 工作原理
VBS 利用 Windows 虚拟机监控程序在隔离环境中运行部分 Windows 组件；内存完整性则在其中运行内核代码完整性检查 [1]。本应用将 DeviceGuard 下的 EnableVirtualizationBasedSecurity = 0 以及 Scenarios\HypervisorEnforcedCodeIntegrity 下的 Enabled = 0 设为关闭，这也是 Microsoft 用于关闭内存完整性的值 [1]。此更改在重启后生效。如果组策略或 Intune 开启了 VBS、VBS 开启了 UEFI 锁定 [1]，或正在运行 Credential Guard（Windows 自 22H2 起在加入域的企业版和教育版电脑上默认开启）[2]，则 VBS 仍会保持开启。

## 为什么可能有帮助
虚拟机监控程序会为部分内核操作增加开销。在支持 MBEC（Intel 第 7 代及更新处理器）或 GMET（AMD Zen 2 及更新处理器）的 CPU 上，内存完整性的性能开销较小；较旧的 CPU 需要模拟这些功能，因此性能损失更大 [1]。

## 依据
ComputerBase 于 2023 年在 Ryzen 7 5800X 上以 720p 分辨率测试了 14 款游戏中的内存完整性表现：开启后平均帧率降低 6%，1% 低帧率降低 8%，在 Diablo II Resurrected 中分别高达 12% 和 26% [7]。在不支持 GMET 的 Ryzen 7 1800X 上，ComputerBase 测得接近 10% 的性能损失 [8]。Tom's Hardware 于 2021 年在早期 Windows 11 版本上，使用四款支持 MBEC 或 GMET 的 CPU 搭配 RTX 3090 在 1080p 下测试，测得开启 VBS 或内存完整性后平均帧率约降低 3% 到 6% [3]。至于仅开启 VBS 而不开启内存完整性是否会带来性能开销，目前测试结果存在分歧：ComputerBase 测得无差异 [8]，而 Tom's Hardware 测得其开销与开启内存完整性相近 [3]。具体差异取决于分辨率和显卡 [3]。FACEIT 将其性能开销描述为在部分情况下影响较小，主要出现在较旧的系统上 [4]。

## 权衡与风险
这会削弱针对攻击 Windows 内核的恶意软件的防护，且在内存完整性关闭期间，Windows 安全中心会显示警告 [1]。Microsoft 将内存完整性称为“热修补更新”（无需重启的安全更新）的基础，因此关闭它可能会影响适用的热修补更新 [9]。自 2026 年 10 月起，Windows 更新会为更多电脑开启内存完整性，但不会为曾手动关闭它的电脑开启 [9]。Riot Vanguard 可能会要求你在游戏启动前重新开启安全功能 [5]。FACEIT 要求部分玩家开启内存完整性，并需要 VBS 以进行正在分批推出的 IOMMU 检查 [4][6]。执行“撤销”会重新开启内存完整性：如果在此期间安装了不兼容的驱动程序，该驱动程序可能无法加载，或在极少数情况下导致 Windows 无法启动 [1]。这也是此项被归类为启动关键更改的原因。Microsoft 的恢复步骤提供了从恢复环境中再次关闭内存完整性的方法 [1]。

## 何时不应使用
如果你玩需要 Riot Vanguard 或 FACEIT 的游戏、在工作或学校电脑上使用，或者无法评估其中的安全性权衡，请勿使用。如果 VBS 已经关闭（可通过“系统信息 > 系统摘要 > 基于虚拟化的安全性”查看），则开启此项没有任何收益。

## 来源
1. https://learn.microsoft.com/en-us/windows/security/hardware-security/enable-virtualization-based-protection-of-code-integrity
2. https://learn.microsoft.com/en-us/windows/security/identity-protection/credential-guard/
3. https://www.tomshardware.com/news/windows-11-gaming-benchmarks-performance-vbs-hvci-security
4. https://support.faceit.com/hc/en-us/articles/23117181142556-Windows-Security-Requirements-FAQ
5. https://support.riotgames.com/riot/performance/vanguard-security-requirements
6. https://support.faceit.com/hc/en-us/articles/8546882512284-Enabling-Memory-Integrity-HVCI
7. https://www.computerbase.de/2023-03/windows-11-vbs-hvci-spiele-benchmarks/
8. https://www.computerbase.de/artikel/betriebssysteme/windows-11-ul-benchmarks-weist-auf-leistungsverlust-durch-vbs-hin.78126/
9. https://techcommunity.microsoft.com/blog/windows-itpro-blog/expanding-memory-integrity-protection-across-windows-devices/4551984
