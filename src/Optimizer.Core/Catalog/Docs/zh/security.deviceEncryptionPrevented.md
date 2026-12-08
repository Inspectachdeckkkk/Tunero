# 禁止自动设备加密

## 摘要
阻止 Windows 自动开启 BitLocker 设备加密。该设置不会解密已经加密的驱动器。

## 工作原理
设备加密会在初始设置后于符合条件的电脑上自动开启 BitLocker；自 Windows 11 24H2 起，更多电脑符合该条件 [1]。微软列出了在 HKLM\SYSTEM\CurrentControlSet\Control\BitLocker 下设置 PreventDeviceEncryption = 1 来阻止自动加密的方法 [1]。

## 为什么可能有帮助
适合在重装系统或迁移硬盘之前使用，避免在未持有恢复密钥的情况下导致驱动器被加密。

## 依据
由微软官方文档记录 [1]。在已经开启加密的电脑上，此更改不会产生任何变化；你可以在“设置 > 隐私和安全性 > 设备加密”中查看。

## 权衡与风险
未加密的驱动器一旦被从电脑中拆出，任何人都可直接读取其中的数据。如果以后需要加密，可撤销此优化项，然后开启设备加密或 BitLocker。

## 何时不应使用
在经常带出门的笔记本电脑上，或者驱动器中存放了必须保密的数据时，请勿使用。

## 来源
1. https://learn.microsoft.com/en-us/windows/security/operating-system-security/data-protection/bitlocker/
