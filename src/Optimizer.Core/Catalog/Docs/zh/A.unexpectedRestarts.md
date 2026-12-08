# 意外关机

## 摘要
::: variant stop
过去 30 天内的意外关机次数：{{count}}。至少有一次发生在停止错误（{{stopCode}}）之后，说明 Windows 曾发生崩溃。
:::
::: variant power
过去 30 天内的意外关机次数：{{count}}。未记录到停止错误：可能是断电、系统卡死或强制关机。
:::
::: variant default
检查系统事件日志中过去 30 天内的意外关机记录（Kernel-Power 事件 41）。
:::

## 为什么重要
当电脑意外关机时，Windows 会在下次启动时记录事件 41。此类关机通常由供电中断或停止错误（蓝屏）引起 [1]。在没有停止错误代码的情况下，Microsoft 指出常见原因包括电源供电问题、系统无响应后通过电源键强制关机、超频、内存问题以及过热 [1]。每次意外关机都会导致未保存的工作丢失，并可能损坏文件 [1]。

## 我们如何检测
我们从系统日志中读取过去 30 天内事件 ID 为 41 的 Kernel-Power 事件。当事件中包含停止错误代码（`BugcheckCode`）时，说明 Windows 发生了崩溃；当设置了 `PowerButtonTimestamp` 时，说明电脑是通过长按电源按钮关闭的 [1]。
::: if powerButton
其中至少有一次关机是通过电源按钮进行的。
:::

## 如何修复
::: variant stop
1. 在 Microsoft 的错误检查参考文档 [2] 中查询停止错误代码 {{stopCode}}，以确定指向系统的哪个部分。
2. **BitLocker：** 在更新或更改 BIOS 设置前，请先检查是否开启了 BitLocker 或设备加密。如果已开启，请先暂停保护（开始 > **管理 BitLocker** > **暂停保护**），或提前准备好恢复密钥（通常保存在你的 Microsoft 账户中）。更新 BIOS 或更改 TPM、启动配置都可能导致 Windows 在下次启动时要求输入恢复密钥 [3][4]。
3. 更新显卡、芯片组和网卡驱动程序以及 BIOS。
4. 先关闭超频和内存配置文件（XMP 或 EXPO）进行测试。如果崩溃停止，说明这些设置此前并不稳定 [1]。
:::
::: variant power
1. 如果是外部断电，或者你主动通过电源按钮关机，则无需修复。
2. 否则请检查电源功率是否足以支撑已安装的硬件配置 [1]。
3. **BitLocker：** 在更改 BIOS 设置前，请先检查是否开启了 BitLocker 或设备加密。如果已开启，请先暂停保护（开始 > **管理 BitLocker** > **暂停保护**），或提前准备好恢复密钥（通常保存在你的 Microsoft 账户中）[3][4]。
4. 先关闭超频和内存配置文件（XMP 或 EXPO）进行测试，并检查高负载下的温度（可在“健康状况”页面查看降频检查）[1]。
:::
::: variant default
无需操作。
:::

## 如何验证修复
在正常使用几天后重新运行扫描。列表中不应再出现新的意外关机记录。

## 来源
1. https://learn.microsoft.com/en-us/troubleshoot/windows-client/performance/event-id-41-restart
2. https://learn.microsoft.com/en-us/windows-hardware/drivers/debugger/bug-check-code-reference2
3. https://learn.microsoft.com/en-us/windows/security/operating-system-security/data-protection/bitlocker/recovery-overview
4. https://learn.microsoft.com/en-us/windows/security/operating-system-security/data-protection/bitlocker/operations-guide
