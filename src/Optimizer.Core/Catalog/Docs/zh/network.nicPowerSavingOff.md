# 关闭网络适配器节能

## 摘要
关闭有线网络适配器的节能以太网和选择性挂起功能。可修复部分适配器上的链路断流问题。操作会重启适配器。

## 工作原理
开启节能以太网（IEEE 802.3az）时，适配器会在两次突发流量之间将链路置于低功耗空闲状态，并在需要发送数据时唤醒两端 [1][2]。选择性挂起则允许空闲的适配器降低功耗 [3]。Windows 为这两项分别定义了标准驱动程序设置 [1][3]。只有当你的适配器驱动程序为它们提供了关闭选项时，本应用才会将两项均设为关闭。仅单一厂商驱动才有的节能选项不会被更改。为了使驱动程序读取新值，适配器会重启，期间网络连接会中断几秒钟。“撤销”会还原每一项的值。

## 为什么可能有帮助
唤醒链路会增加少量延迟 [2]。而在实际使用中更重要的一点是：部分适配器在开启节能以太网时会出现掉线问题，关闭该功能是厂商给出的变通方案 [4]。

## 依据
唤醒延迟极小，在游戏中几乎无法察觉 [2]。其主要收益是在存在此类问题的硬件上减少断连 [4]。

## 权衡与风险
功耗会略微升高。应用和撤销时，适配器各会重启一次。

## 何时不应使用
如果你的网络连接稳定且比较在意功耗（例如在笔记本电脑上），请勿使用。

## 来源
1. https://learn.microsoft.com/en-us/windows-hardware/drivers/network/standardized-inf-keywords-for-power-management
2. https://edc.intel.com/content/www/us/en/design/products/ethernet/adapters-and-devices-user-guide/other-power-options
3. https://learn.microsoft.com/en-us/windows-hardware/drivers/network/standardized-inf-keywords-for-ndis-selective-suspend
4. https://www.asus.com/support/faq/1052466
