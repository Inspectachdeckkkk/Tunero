# Ryzen 内存速度

## 摘要
::: variant aboveSync
内存运行速度为 {{speed}} MT/s，高于 Ryzen 内存控制器通常保持同步的范围。请检查是否已切换为半速运行。
:::
::: variant slowKit
内存运行速度为 {{speed}} MT/s，低于 Ryzen 通常的最佳运行范围（{{low}} 至 {{high}} MT/s）。
:::
::: variant default
检查内存速度是否适配 Ryzen 内存控制器。
:::

## 为什么重要
在 Ryzen 处理器上，内存控制器以及处理器芯粒之间的互联（Infinity Fabric）均以与内存频率挂钩的时钟运行，因此内存速度和内存延迟对游戏都很重要。
::: if am4
在 AM4 平台上，测试人员普遍报告 Infinity Fabric 时钟（FCLK）通常可与内存时钟保持 1:1 同步，最高约至 DDR4-3600，在许多 Zen 2 和 Zen 3 处理器上可最高约至 DDR4-3800。超过该频率后通常会切换为 2:1 分频，从而增加延迟。这些上限并非 AMD 官方规格，且因处理器个体而异。
:::
::: if am5
在 AM5 平台上，测试人员普遍报告内存控制器时钟（UCLK）默认可与内存时钟保持 1:1 运行，最高约至 DDR5-6000；超过该频率后 BIOS 通常会将其切换为半速（1:2），从而增加延迟。这并非 AMD 官方规格，具体取决于处理器和 BIOS。
:::
在安装两条内存模组时，AMD 官方规定的内存规格为：Ryzen 5000 为 DDR4-3200 [1]，Ryzen 7000 为 DDR5-5200 [2]，Ryzen 9000 为 DDR5-5600 [3]。更高速度需要使用 EXPO 或 XMP 配置文件，AMD 将其定义为内存超频 [4]。安装四条 DDR5 模组时，AMD 官方规格为 DDR5-3600 [2][3]。

## 我们如何检测
我们从模组型号中读取当前配置的内存速度以及额定速度。范围下限采用 AMD 官方双模组规格：Ryzen 5000 为 DDR4-3200 [1]，Ryzen 7000 为 DDR5-5200 [2]；对于其他 Ryzen 处理器则采用参考值（例如 Ryzen 9000 的官方规格为 DDR5-5600 [3]）。上限则是测试人员报告的常见 1:1 同步上限。如果当前速度低于该范围且内存套装的额定速度未知，结果会显示为“未知”，因为低速内存与未开启内存配置文件的表现看起来相同。安装四条 DDR5 模组时不会给出升级建议，因为 AMD 对四模组配置规定了较低的速度。Windows 无法直接读取实际的 FCLK 或 UCLK 分频比，因此此处仅为参考提示，而非实测结果。

## 如何修复
::: variant aboveSync
1. **BitLocker：** 在更改 BIOS 设置前，请先检查是否开启了 BitLocker 或设备加密。如果已开启，请先暂停保护（开始 > **管理 BitLocker** > **暂停保护**），或提前准备好恢复密钥（通常保存在你的 Microsoft 账户中）。更新 BIOS 或更改 TPM、启动配置都可能导致 Windows 在下次启动时要求输入恢复密钥 [5][6]。
::: if am4
2. 在 BIOS 中检查 **FCLK** 是否设置为内存速度的一半（例如 DDR4-4000 对应 2000 MHz）。如果系统在此设置下不稳定，选择能保持 1:1 同步的较低内存速度可能是更好的选择。
:::
::: if am5
2. 在 BIOS 中找到 **UCLK DIV1 MODE**（不同主板名称可能略有差异），将其设为 **UCLK = MEMCLK**。如果系统在此设置下不稳定，选择能保持 1:1 同步的较低内存速度可能是更好的选择。
:::
:::
::: variant slowKit
1. 如需升级，{{low}} 至 {{high}} MT/s 且具备较低 CL 时序的内存套装适合此平台。高于 AMD 官方规格的速度需要开启套装的 EXPO 或 XMP 配置文件 [4]。请按主板手册推荐的插槽安装两条模组。
:::
::: variant default
无需操作。
:::

## 如何验证修复
重新运行扫描。如需查看时钟分频比，可使用 ZenTimings 等工具或在 BIOS 中查看 FCLK、UCLK 和 MCLK。

## 来源
1. https://www.amd.com/en/products/processors/desktops/ryzen/5000-series/amd-ryzen-7-5800x3d.html
2. https://www.amd.com/en/products/processors/desktops/ryzen/7000-series/amd-ryzen-7-7800x3d.html
3. https://www.amd.com/en/products/processors/desktops/ryzen/9000-series/amd-ryzen-7-9800x3d.html
4. https://www.amd.com/en/products/processors/technologies/expo.html
5. https://learn.microsoft.com/en-us/windows/security/operating-system-security/data-protection/bitlocker/recovery-overview
6. https://learn.microsoft.com/en-us/windows/security/operating-system-security/data-protection/bitlocker/operations-guide
