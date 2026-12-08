# 关闭客户体验改善计划

## 摘要
关闭会发送使用情况统计数据的旧版客户体验改善计划。

## 工作原理
开启“关闭 Windows 客户体验改善计划”策略 [1]，这会将 CEIPEnable 设为 0。

## 为什么可能有帮助
减少离开此电脑的数据。对性能没有可测量的影响。

## 依据
隐私设置；不会改变帧率或延迟。Windows 10 和 11 通过较新的服务发送诊断数据；在 Windows 11 上，这个旧版计划可能发送极少或不发送数据，Microsoft 对此未作说明。

## 权衡与风险
正常使用下没有影响。

## 何时不应使用
没有理由保持开启。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-admx-icm
