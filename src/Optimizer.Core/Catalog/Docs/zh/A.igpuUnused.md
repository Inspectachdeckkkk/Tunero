# 集成显卡已启用但未使用

## 摘要
::: status Info
集成显卡（{{igpu}}）已启用，但当前没有显示器连接到它。这不会造成问题，也不会影响游戏帧率。
:::
::: status Ok,Unknown,Problem,Unsupported
检查配备独立显卡的台式机是否启用了处理器的集成显卡。
:::

## 为什么重要
在安装了独立显卡且集成显卡未连接显示器的情况下，集成显卡处于空闲状态。它可用于硬件视频编码（例如在 OBS 或视频剪辑软件中使用 Intel Quick Sync），也可用于提供额外的显示器接口。当双显卡同时存在时，个别游戏或程序可能会误选显卡；Windows 允许你按应用单独指定使用的显卡 [1]。

## 我们如何检测
我们检查集成显卡和独立显卡是否均处于活动状态，且集成显卡未连接任何显示器。

## 如何修复
1. 如果你会用到硬件视频编码或可能需要额外的显示输出，请保持其开启状态。
2. 如果某款游戏错误使用了集成显卡，请打开 **设置 > 系统 > 屏幕 > 显示卡**，在 **应用的自定义选项** 中选择该游戏，点击 **选项**，选择 **高性能**，然后点击 **保存** [1]。这比直接禁用集成显卡更稳妥。
3. **BitLocker：**在更改 BIOS 设置前，请检查是否已开启 BitLocker 或设备加密。如果已开启，请先挂起保护（开始 > **管理 BitLocker** > **挂起保护**）或准备好恢复密钥；恢复密钥通常保存在你的 Microsoft 账户中。更新 BIOS 或更改 TPM、启动配置可能会导致 Windows 在下次启动时要求输入恢复密钥 [2][3]。
4. 仅当你完全不需要集成显卡时，才建议在 BIOS 中将其禁用（通常将“iGPU Multi-Monitor”或“Integrated Graphics”设为 Disabled，并将主显示设备设为 PCIe）。

## 如何验证修复
无需验证；此项仅作提示。

## 来源
1. https://support.microsoft.com/en-us/windows/hardware/display-graphics/optimizations-for-windowed-games-in-windows-11
2. https://learn.microsoft.com/en-us/windows/security/operating-system-security/data-protection/bitlocker/recovery-overview
3. https://learn.microsoft.com/en-us/windows/security/operating-system-security/data-protection/bitlocker/operations-guide
