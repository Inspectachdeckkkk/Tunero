# Intel 应用程序优化（APO）

## 摘要
::: status Info
{{cpu}} 支持 Intel APO，可动态调整受支持游戏使用处理器核心的方式。该功能需要安装 Dynamic Tuning 驱动程序；APO 应用本身为可选项。
:::
::: status Ok,Unknown,Problem,Unsupported
检查处理器是否支持 Intel 应用程序优化（APO）。
:::

## 为什么重要
Intel APO 可实时调度受支持游戏的资源分配和线程调度，其中可能包括仅向游戏分配部分处理器核心 [1]。Intel 公布了受支持游戏列表并指出 APO 可提升这些游戏的性能，但该功能仅对列表中的游戏生效 [1]。Intel 列出了经验证的处理器型号，例如 Core i5-14600K、i7-14700K、i9-14900K、Core Ultra 200S K 系列以及部分移动端 HX 和 H 系列型号；其他第 12 代及更新的处理器仅获得有限支持 [1]。APO 作为 Intel Dynamic Tuning Technology（DTT）驱动程序的一部分运行，该驱动由电脑或主板厂商提供 [1]。
::: variant dttFound
我们检测到类似 Intel Dynamic Tuning Technology 驱动程序的服务。其服务名称来自我们的自有列表，尚未在所有真实硬件上完全验证，因此该驱动程序很可能已安装，但无法百分之百确定。
:::
::: variant dttNotFound
我们未检测到预设的 Intel Dynamic Tuning Technology 服务。这并不能证明该驱动程序缺失，它也可能使用了我们尚未收录的服务名称。
:::

## 我们如何检测
我们会将处理器型号与已验证型号列表进行比对，并查找 Dynamic Tuning 相关服务。目前无法可靠读取 APO 是否正在运行。

## 如何修复
::: ifnot laptop
1. 从主板（{{board}}）的支持页面下载并安装 **Intel Dynamic Tuning Technology** 驱动程序。该驱动程序针对特定主板定制，因此不直接由 Intel 提供 [1]。
:::
::: if laptop
1. 从笔记本电脑厂商的支持页面或官方管理应用中下载并安装 **Intel Dynamic Tuning Technology** 驱动程序。该驱动程序针对特定设备定制，因此不直接由 Intel 提供 [1]。
:::
2. **BitLocker：**如果已开启 BitLocker 或设备加密，请先挂起保护（开始 > **管理 BitLocker** > **挂起保护**）或准备好恢复密钥；恢复密钥通常保存在你的 Microsoft 账户中。更新 BIOS 或更改 TPM、启动配置可能会导致 Windows 在下次启动时要求输入恢复密钥 [2][3]。
3. 保持 BIOS 为最新版本，并确认在 BIOS 中已启用 Intel Dynamic Tuning Technology 或 Intel Platform Innovation Framework（IPF）。大多数系统默认开启 IPF；不同主板的菜单名称可能不同 [1]。
4. 可选：从 Intel 下载中心下载 **Intel Application Optimization** 应用，查看受支持的游戏列表，并按游戏单独开启或关闭 APO [1]。

## 如何验证修复
APO 应用会列出受支持的游戏，并显示 APO 当前是否处于启用状态。

## 来源
1. https://www.intel.com/content/www/us/en/support/articles/000095419/processors.html
2. https://learn.microsoft.com/en-us/windows/security/operating-system-security/data-protection/bitlocker/recovery-overview
3. https://learn.microsoft.com/en-us/windows/security/operating-system-security/data-protection/bitlocker/operations-guide
