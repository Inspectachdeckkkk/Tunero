# Intel 第 13/14 代处理器：需要更新 BIOS 微码

## 摘要
::: status Problem
当前 BIOS 提供的微码版本早于 {{min}}。针对第 13/14 代台式机处理器，Intel 建议更新至 {{min}} 或更高版本，以防止电压相关的硬件老化。请尽快更新 BIOS。
:::
::: status Ok
当前 BIOS 提供 {{min}} 或更高版本的微码，已包含 Intel 针对第 13/14 代处理器稳定性问题的修复。
:::
::: status Unknown,Info,Unsupported
检查 Intel 第 13/14 代台式机处理器是否运行包含 Intel 稳定性修复的 BIOS 微码。
:::

## 为什么重要
Intel 发现部分第 13 代和第 14 代 Core 台式机处理器会请求过高的电压，这可能导致核心中的时钟电路加速老化（“Vmin 偏移”），进而引发系统不稳定 [1]。Intel 通过 BIOS 更新推送了微码 0x12B 从根本上解决该问题 [1]，并于 2025 年 5 月发布 0x12F 作为补充更新，针对长期在轻负载下连续运行多天的电脑 [2]。Intel 建议安装包含微码 0x12F 或更高版本的最新 BIOS，并搭配 Intel Default Settings 使用 [4]。由于高电压导致的老化会随时间累积 [1]，请尽早安装该更新。这属于稳定性问题而非性能优化项，因此标记为“严重”而不设性能影响评级。

## 我们如何检测
我们会读取处理器型号以及由 BIOS 加载的微码修订版本（位于处理器注册表项中的 `Firmware Record Version`；较旧的系统版本为 `Previous Update Revision`）。虽然 Windows 自身也能加载较新的微码，但此处以 BIOS 加载的版本为准，因为该修复必须自开机通电起即刻生效。处理器型号列表与最低微码版本要求均来自目录配置。

## 如何修复
1. 记下你的主板型号（{{board}}），并打开主板厂商的支持页面。
2. 下载明确标注包含 Intel 微码 {{min}} 或更高版本的最新 BIOS。
3. **BitLocker：**如果已开启 BitLocker 或设备加密，请先挂起保护（开始 > **管理 BitLocker** > **挂起保护**）或准备好恢复密钥；恢复密钥通常保存在你的 Microsoft 账户中。更新 BIOS 或更改 TPM、启动配置可能会导致 Windows 在下次启动时要求输入恢复密钥 [5][6]。
4. 按照厂商提供的说明更新 BIOS（例如华硕 EZ Flash、微星 M-Flash、技嘉 Q-Flash、华擎 Instant Flash）。更新过程中切勿关闭电脑电源。
5. 更新完成后，如果 BIOS 提供功耗配置文件选项，请选择 **Intel Default Settings** [4]。
6. 如果更新到新 BIOS 并使用 Intel Default Settings 后电脑仍出现崩溃，请联系整机厂商或 Intel 售后支持。Intel 为受影响用户提供换新服务，并将受影响处理器的保修期延长至自购买之日起最长五年 [3][4]。

## 如何验证修复
重新运行扫描。BIOS 提供的微码版本应为 {{min}} 或更高。

## 来源
1. https://community.intel.com/t5/Processors/Intel-Core-13th-and-14th-Gen-Desktop-Instability-Root-Cause/m-p/1633442
2. https://community.intel.com/t5/Processors/Intel-Core-13th-and-14th-Gen-Vmin-Shift-Instabilty-Update-New/m-p/1686948
3. https://community.intel.com/t5/Processors/July-2024-Update-on-Instability-Reports-on-Intel-Core-13th-and/m-p/1617113
4. https://www.intel.com/content/www/us/en/support/articles/000102331/processors.html
5. https://learn.microsoft.com/en-us/windows/security/operating-system-security/data-protection/bitlocker/recovery-overview
6. https://learn.microsoft.com/en-us/windows/security/operating-system-security/data-protection/bitlocker/operations-guide
