# 内存条来自不同套条

## 摘要
::: status Info
当前内存条的部件编号或容量不一致，不属于同一套匹配套条。混用内存可能无法稳定运行在 XMP 或 EXPO 标称频率下。
:::
::: status Ok,Unknown,Unsupported,Problem
检查所有内存条是否为同一型号与容量（即来自同一套匹配套条）。
:::

## 为什么重要
内存套条仅针对套条内的内存组合验证过其标称频率。即使混用同频率的不同套条，也可能导致系统不稳定、无法启用 XMP 或 EXPO，甚至无法开机 [1]。主板厂商通常建议安装两根或四根内存时使用同一套匹配套条 [2]。不稳定的内存会导致崩溃和报错；而无法运行在高频配置下则会损失游戏帧率。

## 我们如何检测
我们从 Windows（`Win32_PhysicalMemory`）读取每条内存的部件编号（Part Number）和容量。部件编号或容量不同即表示来自不同套条。若混用了两套完全同型号的内存，在此处显示完全一致，因此本检测无法识别该情况。

## 如何修复
1. 如果电脑运行稳定且内存已达到标称频率（参见内存频率检测项），则无需任何更改。
2. **BitLocker：**在更改 BIOS 设置前，请检查是否已开启 BitLocker 或设备加密。如果已开启，请先挂起保护（开始 > **管理 BitLocker** > **挂起保护**）或准备好恢复密钥；恢复密钥通常保存在你的 Microsoft 账户中。更新 BIOS 或更改 TPM、启动配置可能会导致 Windows 在下次启动时要求输入恢复密钥 [3][4]。
3. 如果电脑发生崩溃或无法保持 XMP/EXPO 配置，请先关闭该配置进行测试，再逐步提高频率。
4. 若要彻底解决，请更换为所需总容量的单套匹配内存，最好从主板内存支持列表（QVL）中挑选 [2]。

## 如何验证修复
重新运行扫描。所有内存条应显示相同的部件编号和容量。

## 来源
1. https://www.corsair.com/us/en/explorer/diy-builder/memory/can-i-mix-corsair-memory-kits/
2. https://www.asus.com/support/faq/1042256/
3. https://learn.microsoft.com/en-us/windows/security/operating-system-security/data-protection/bitlocker/recovery-overview
4. https://learn.microsoft.com/en-us/windows/security/operating-system-security/data-protection/bitlocker/operations-guide
