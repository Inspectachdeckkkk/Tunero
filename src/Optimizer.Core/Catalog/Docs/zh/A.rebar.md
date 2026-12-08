# Resizable BAR

## 摘要
::: variant off
{{gpu}} 支持 Resizable BAR，但当前处于关闭状态。请在 BIOS 中开启 Above 4G Decoding 和 Resizable BAR。
:::
::: variant laptop
{{gpu}} 的 Resizable BAR 当前处于关闭状态。在笔记本电脑上，是否支持取决于具体机型并由厂商固件提供，没有可手动更改的设置。
:::
::: variant active
{{gpu}} 的 Resizable BAR 已启用：处理器可以一次性访问全部显存。
:::
::: variant unsupported
{{gpu}} 不支持 Resizable BAR。无需更改任何设置，BIOS 设置也无法为其添加该功能。
:::
::: variant platform
{{gpu}} 的 Resizable BAR 当前处于关闭状态。当前处理器早于 NVIDIA 和 AMD 官方支持该功能的平台（Intel Core 第 10 代、Ryzen 3000），或属于未知平台。
:::
::: variant unknownGpu,unknownState
检查显卡是否已启用 Resizable BAR（AMD 称为 Smart Access Memory）。
:::

## 为什么重要
未启用 Resizable BAR 时，处理器只能通过一个通常为 256 MB 的窗口来访问显存 [3]。启用后，Windows 会在启动时扩大该窗口，使其覆盖全部显存 [3]。NVIDIA 仅在测试表明有性能提升的游戏中启用该功能，提升幅度从几个百分点到最高 12 % 不等，而在部分游戏中开启反而会变慢 [1]。Intel 表示 Arc 显卡需要启用它才能获得良好体验：不开启虽然仍可运行，但帧时间波动会明显增大 [4][5]。实测收益因厂商而异：在 TechPowerUp 的测试中，未开启时 Intel Arc A770 在 1080p 下仅能发挥 77 % 的性能，1440p 下仅为 76 % [11]；在 AMD 平台上，Club386 在《原子之心》中测得最高 17.5 % 的提升，在五款近期游戏中测得 1 至 17 % 的提升 [12]，而 TechSpot 在 1440p 下测得平均提升 3 %；在 NVIDIA RTX 3080 上，TechSpot 测得 1080p 下无明显提升，1440p 和 4K 下平均提升 1 至 2 % [13]。支持该功能需要较新的显卡（NVIDIA RTX 30 系列及更新型号 [1]、AMD Radeon RX 5000 系列及更新型号 [7]、Intel Arc）、UEFI 启动方式以及相应的 BIOS 设置 [6]。对于 Smart Access Memory，AMD 指定需使用 Ryzen 3000 或更新处理器搭配 500 系列或更新芯片组主板 [7]。
::: variant unsupported
较旧的显卡（如 GeForce RTX 20 系列）不支持该功能，因此开启设置也不会产生任何效果。
:::
::: variant laptop
在笔记本电脑上，是否支持 Resizable BAR 取决于具体机型；只有笔记本厂商可以通过固件更新来添加支持 [1][2]。
:::
::: variant platform
NVIDIA 将 Intel Core 第 10 代和第 11 代处理器及其配套芯片组列为支持平台 [1]，AMD 则指定 Ryzen 3000 及更新平台 [7]。部分主板厂商通过非官方 BIOS 更新为更老的平台添加了支持，NVIDIA 指出在这些平台上效果可能因情况而异 [1]。
:::

## 我们如何检测
我们通过 Windows 配置管理器读取显卡的内存窗口（PCI 内存资源）大小。若窗口大于 256 MB，即表示 Resizable BAR 已启用。显卡是否支持该功能由目录中的 GPU 数据表决定。同时我们还会检查 UEFI 启动状态和系统磁盘的分区格式。

## 如何修复
::: variant off
1. **BitLocker：**如果已开启 BitLocker 或设备加密，请先挂起保护（开始 > **管理 BitLocker** > **挂起保护**）或准备好恢复密钥；恢复密钥通常保存在你的 Microsoft 账户中。更新 BIOS 或更改 TPM、启动配置可能会导致 Windows 在下次启动时要求输入恢复密钥 [9][10]。
::: if mbr
2. 你的系统磁盘当前使用 MBR 分区格式。如果直接关闭 CSM（传统引导），Windows 将无法启动。请以管理员身份运行命令提示符，先用 `mbr2gpt /validate /allowFullOS` 验证磁盘，再用 `mbr2gpt /convert /allowFullOS` 进行转换，随后将固件切换为 UEFI 模式 [8]。转换前请先备份数据，且必须挂起 BitLocker 保护 [8]。
:::
3. 将 BIOS 更新至支持 Resizable BAR 的版本。如果主板厂商未提供此类版本，则说明当前平台不支持。
4. GeForce RTX 3060 Ti、3070、3080 和 3090 显卡可能需要先更新显卡固件（VBIOS）[1]。可通过 NVIDIA 更新工具页面或显卡厂商支持页面获取 [2]。
::: if menuPath
5. 在你的 {{board}} 上：**{{menuPath}}**。
::: if menuUnverified
   该菜单路径尚未对照你主板的说明书进行核实。不同主板和 BIOS 版本的菜单名称可能有所差异，如果路径不匹配，请按设置名称直接搜索。
:::
:::
::: ifnot menuPath
5. 开启 **Above 4G Decoding** 和 **Re-Size BAR Support**。部分主板将其称为 Smart Access Memory 或 Clever Access Memory（华擎 ASRock：C.A.M.）[6]。
:::
6. 确保已禁用 **CSM**（使用纯 UEFI 引导）且 Windows 系统盘采用 GPT 分区格式 [2][6]。
7. 更新显卡驱动程序。
:::
::: variant platform
前往主板厂商的支持页面，查看是否有针对你所用处理器提供 Resizable BAR（或 Above 4G Decoding 与 Re-Size BAR）支持的 BIOS 版本。如果没有，则说明当前平台无法使用该功能，无需更改其他设置。
:::
::: variant laptop,active,unsupported,unknownGpu,unknownState
无需操作。
:::

## 如何验证修复
重新运行扫描。最大的内存窗口大小应与显存容量相匹配。在“NVIDIA 控制面板 > 系统信息”中也会显示“可调整大小的 BAR：是”（Resizable BAR）[2]。

## 来源
1. https://www.nvidia.com/en-us/geforce/news/geforce-rtx-30-series-resizable-bar-support/
2. https://nvidia.custhelp.com/app/answers/detail/a_id/5165/~/nvidia-resizable-bar-firmware-update-tool
3. https://learn.microsoft.com/en-us/windows-hardware/drivers/display/resizable-bar-support
4. https://game.intel.com/stories/intel-arc-graphics-resizable-bar/
5. https://www.intel.com/content/www/us/en/support/articles/000092416/graphics.html
6. https://www.intel.com/content/www/us/en/support/articles/000090831/graphics.html
7. https://www.amd.com/en/legal/claims/gaming-details.html
8. https://learn.microsoft.com/en-us/windows/deployment/mbr-to-gpt
9. https://learn.microsoft.com/en-us/windows/security/operating-system-security/data-protection/bitlocker/recovery-overview
10. https://learn.microsoft.com/en-us/windows/security/operating-system-security/data-protection/bitlocker/operations-guide
11. https://thinkcomputers.org/intel-arc-a7-gpus-become-useless-without-resizable-bar/
12. https://www.club386.com/?p=145731
13. https://www.techspot.com/review/2234-nvidia-resizable-bar/
