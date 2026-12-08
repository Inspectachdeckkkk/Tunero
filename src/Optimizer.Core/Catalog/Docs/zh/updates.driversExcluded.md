# Windows 更新不包括驱动程序

## 摘要
Windows 更新不再随质量更新一同安装驱动程序，因此你手动安装的显卡驱动程序不会被自动替换。之后所有驱动程序均需自行更新。

## 工作原理
默认情况下，Windows 更新还会提供“Driver”（驱动程序）分类的更新。本应用会启用官方记录的策略“Windows 更新不包括驱动程序”（计算机配置 > Windows 组件 > Windows 更新 > 管理从 Windows 更新提供的更新）：在 Windows 更新策略项下设置 `ExcludeWUDriversInQualityUpdate = 1` [1]。Windows 会在下一次检查更新时读取该设置。

## 为什么可能有帮助
如果你自己从 NVIDIA、AMD 或 Intel 安装了显卡驱动程序，Windows 更新将无法再将其替换为旧版本或其他版本，从而保留你所选的驱动程序及其设置。

## 依据
Microsoft 说明了该策略的作用，但未说明其对游戏的影响 [1]。其好处在于可预测性：只有当你主动更改时，驱动程序才会变更。

## 权衡与风险
该策略对所有驱动程序生效，而不仅限于显卡驱动程序：芯片组、网卡、声卡等来自 Windows 更新的驱动更新也会一并停止，你需要从制造商页面自行下载安装（“安装与更新”页面可提供帮助）。通过 Windows 更新获取驱动的笔记本电脑受此影响最大。Microsoft 将此策略标记为适用于专业版、企业版和教育版，因此本应用不会在家庭版上提供此项。

## 何时不应使用
如果你不会自行更新驱动程序，或者笔记本电脑的制造商主要通过 Windows 更新推送驱动程序。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-update
