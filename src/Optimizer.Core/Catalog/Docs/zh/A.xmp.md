# 内存运行低于额定速度（XMP / EXPO）

## 摘要
::: status Problem
你的内存额定速度为 {{rated}} MT/s，但当前运行在 {{configured}} MT/s。在 BIOS 中开启 {{profileName}} 通常可使其按额定速度运行。
:::
::: status Ok
你的内存正按 {{rated}} MT/s 的额定速度运行。{{profileName}}（或等效设置）已启用。
:::
::: status Info
::: variant fourDimms
四条 DDR5 模组当前运行在 {{configured}} MT/s，低于套装的 {{rated}} MT/s。AMD 对 Ryzen 上使用四条模组规定了 DDR5-3600 规格，因此这是正常现象。
:::
::: variant fourDimmsIntel
四条 DDR5 模组当前运行在 {{configured}} MT/s，低于套装的 {{rated}} MT/s。Intel 对此处理器使用四条模组规定了 {{fourDimmMts}} MT/s 或更低的规格，因此这是正常现象。
:::
::: variant laptop
你的内存额定速度为 {{rated}} MT/s，但当前运行在 {{configured}} MT/s。大多数笔记本电脑会固定内存速度，因此可能没有对应的调节选项。
:::
::: variant intelLocked
你的内存运行在 {{configured}} MT/s，这是 Intel 为你处理器指定的规格速度。这一代不支持内存超频的主板芯片组（B 系列和 H 系列型号）无法通过 XMP 提高速度。
:::
::: variant default
检查内存是否按其型号标签所标的额定速度运行，这通常需要在 BIOS 中开启 XMP 或 EXPO。
:::
:::
::: status Unknown,Unsupported
检查内存是否按其型号标签所标的额定速度运行，这通常需要在 BIOS 中开启 XMP 或 EXPO。
:::

## 为什么重要
内存模组在初次启动时会以安全的标准速度（JEDEC）运行 [1]。包装上标注的更高速度存储在配置文件（Intel XMP、AMD EXPO）中，必须在 BIOS 中手动开启 [1][2]。当内存套装包含另一厂商的配置文件时（例如在 AMD 主板上使用 XMP 内存套装），ASUS 主板会显示为 **DOCP** [3]。Intel 和 AMD 都将这些配置文件视为内存超频，且 Intel 指出更改频率或电压可能会影响保修并降低稳定性 [1][2]。若未开启配置文件，内存将以低于额定值的速度运行，依赖内存带宽和延迟的游戏帧率会下降。TechSpot 对 DDR5 基础速度与开启配置文件后的 13 款游戏进行了测试：Ryzen 7 7700X 平均帧率提升 12 %，Core i7-12700K 提升 11 %，在《Hogwarts Legacy》中平均帧率分别提升高达 17 % 和 20 %，1 % low 帧率分别提升 29 % 和 31 %；而对于配备大容量缓存以掩盖内存速度差异的 Ryzen 7 7800X3D 以及 Core i7-14700K，平均提升仅为 4 % [18]。
::: variant laptop
大多数笔记本电脑不提供 XMP；其内存速度由制造商固定。
:::
::: variant fourDimms
在安装四条 DDR5 模组时，AMD 为 Ryzen 7000 和 9000 系列处理器规定的规格为 DDR5-3600 [4][5]。因此运行速度低于套装额定值是正常现象，并非遗漏了设置。
:::
::: variant fourDimmsIntel
在每通道安装两条 DDR5 模组（共四条模组）时，Intel 数据手册对第 13 代和第 14 代 Core 处理器的规定为单面（single-rank）4000 MT/s、双面（dual-rank）3600 MT/s [16]，对 Core Ultra 200S 处理器则为 4800 和 4400 MT/s [17]。因此速度低于套装额定值属于正常情况；开启 XMP 会使模组运行超出 Intel 官方规格。
:::
::: variant intelLocked
对于第 8 至第 10 代 Intel Core 处理器，Intel 列明 B360、H370、B460 和 H470 等芯片组不支持内存超频，而 Z370、Z390、Z490 以及同样支持第 10 代处理器的 Z590 则支持 [9][10][11][12][13][19][20][21][22]。在此类主板上，无论内存套装的 XMP 配置文件标称多少，内存都只会按处理器规定的速度运行，例如 Core i5-9400F 为 DDR4-2666，Core i7-10700 为 DDR4-2933 [14][15]。你的主板（{{board}}）未被识别为 Z370、Z390、Z490 或 Z590 型号。
:::

## 我们如何检测
我们从 Windows（WMI）读取每条内存模组的型号以及当前运行速度（`ConfiguredClockSpeed`）。额定速度来自模组型号，并使用目录中针对 Corsair、G.Skill、Kingston、Crucial、TeamGroup 和 Patriot 的对照表进行解码。此处不使用 `Win32_PhysicalMemory.Speed`，因为它通常只报告标准速度。未知型号会显示为“未知”：请自行将内存标签上的速度与当前速度进行对比。在 Ryzen 处理器上安装四条 DDR5 模组且运行速度低于套装额定值时，由于受 AMD 规格限制，会显示为信息提示而非问题；在 Intel 第 13/14 代 Core 或 Core Ultra 200S 处理器上也是如此，因为 Intel 对四模组配置同样规定了较低的速度。第 8 至第 10 代 Intel 桌面处理器若安装在名称中不包含 Z370、Z390、Z490 或 Z590 芯片组的主板上，且内存正以处理器规定速度运行时，也会显示为信息提示（品牌整机通常仅报告部件代码；ASUS ROG Maximus X 至 XIII 计为 Z 系列主板）。

## 如何修复
::: variant fourDimms,fourDimmsIntel
无需操作。如果希望内存按套装全速运行，需要仅安装两条模组，而不是四条。
:::
::: variant intelLocked
在搭载 B 或 H 系列芯片组的主板上无需操作。如果你的主板确实采用 Z370、Z390、Z490 或 Z590 芯片组，请在 BIOS 的超频或“Tweaker”页面中查找 **XMP**，选择第一个配置文件并保存。更高频率的内存套装只有搭配 Z 系列主板才能发挥作用。
:::
::: status Ok
无需操作。
:::
::: status Problem,Info,Unknown
::: variant default,laptop
1. **BitLocker：** 在更改 BIOS 设置前，请先检查是否开启了 BitLocker 或设备加密。如果已开启，请先暂停保护（开始 > **管理 BitLocker** > **暂停保护**），或提前准备好恢复密钥（通常保存在你的 Microsoft 账户中）。更新 BIOS 或更改 TPM、启动配置都可能导致 Windows 在下次启动时要求输入恢复密钥 [7][8]。
2. 重启进入 BIOS：**设置 > 系统 > 恢复 > 高级启动 > 立即重新启动**，然后选择**疑难解答 > 高级选项 > UEFI 固件设置**（部分版本显示为“UEFI 设置”）[6]。许多电脑也可以在开机时按 **Del** 或 **F2** 进入。
::: if menuPath
3. 在你的 {{board}} 主板上：**{{menuPath}}**。
::: if menuUnverified
   此路径尚未对照你主板的说明书进行核实。不同主板和 BIOS 版本的菜单名称可能有所差异，如路径不符，请按名称搜索该设置。
:::
:::
::: ifnot menuPath
3. 查找内存配置文件设置：**XMP**、**EXPO**、**DOCP** 或 **A-XMP**，通常位于超频或“Tweaker”页面中。
:::
4. 选择第一个配置文件，保存并退出（通常按 **F10**）。
5. 首次启动可能会因为主板进行内存训练而耗时较长。如果电脑无法启动或发生崩溃，请先更新 BIOS，或尝试第二个配置文件。如果依然不稳定，请重新关闭该配置文件：在标准速度下稳定运行的电脑远胜过不稳定但高速的电脑。
:::
:::

## 如何验证修复
重新运行扫描。当前速度应等于额定速度。任务管理器 > 性能 > 内存 > **速度** 会显示相同的数值。

## 来源
1. https://www.intel.com/content/www/us/en/gaming/extreme-memory-profile-xmp.html
2. https://www.amd.com/en/products/processors/technologies/expo.html
3. https://www.asus.com/support/faq/1042256/
4. https://www.amd.com/en/products/processors/desktops/ryzen/7000-series/amd-ryzen-7-7800x3d.html
5. https://www.amd.com/en/products/processors/desktops/ryzen/9000-series/amd-ryzen-7-9800x3d.html
6. https://support.microsoft.com/en-us/windows/experience/enable-virtualization-on-windows
7. https://learn.microsoft.com/en-us/windows/security/operating-system-security/data-protection/bitlocker/recovery-overview
8. https://learn.microsoft.com/en-us/windows/security/operating-system-security/data-protection/bitlocker/operations-guide
9. https://www.intel.com/content/www/us/en/products/sku/133332/intel-b360-chipset/specifications.html
10. https://www.intel.com/content/www/us/en/products/sku/133284/intel-h370-chipset/specifications.html
11. https://www.intel.com/content/www/us/en/products/sku/201841/intel-b460-chipset/specifications.html
12. https://www.intel.com/content/www/us/en/products/sku/201835/intel-h470-chipset/specifications.html
13. https://www.intel.com/content/www/us/en/products/sku/201834/intel-z490-chipset/specifications.html
14. https://www.intel.com/content/www/us/en/products/sku/190883/intel-core-i59400f-processor-9m-cache-up-to-4-10-ghz/specifications.html
15. https://www.intel.com/content/www/us/en/products/sku/199316/intel-core-i710700-processor-16m-cache-up-to-4-80-ghz/specifications.html
16. https://edc.intel.com/content/www/us/en/design/products/platforms/details/raptor-lake-s/13th-generation-core-processors-datasheet-volume-1-of-2/005/processor-sku-support-matrix/
17. https://edc.intel.com/content/www/us/en/design/products/platforms/details/arrow-lake-s/core-ultra-200s-series-processors-datasheet-volume-1-of-2/processor-sku-support-matrix/
18. https://www.techspot.com/review/2866-ddr5-ram-stock-vs-xmp-expo/
19. https://www.intel.com/content/www/us/en/products/sku/196612/intel-z590-chipset/specifications.html
20. https://www.intel.com/content/www/us/en/products/sku/196612/intel-z590-chipset/compatible.html
21. https://www.intel.com/content/www/us/en/products/sku/125903/intel-z370-chipset/specifications.html
22. https://www.intel.com/content/www/us/en/products/sku/133293/intel-z390-chipset/specifications.html
