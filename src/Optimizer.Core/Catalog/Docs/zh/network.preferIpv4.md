# 优先使用 IPv4 而非 IPv6

## 摘要
当服务器同时提供 IPv4 和 IPv6 地址时，使 Windows 优先尝试 IPv4。IPv6 仍保持启用状态。Microsoft 建议采用此做法，而不是直接关闭 IPv6。

## 工作原理
默认情况下，Windows 会优先使用 IPv6 地址而非 IPv4 地址 [1]。修改注册表值 DisabledComponents 的 0x20 位可更改默认前缀策略，从而优先使用 IPv4 [1]。本应用仅设置这一位，并保留其他位不变。重启后生效 [1]。

## 为什么可能有帮助
在 IPv6 路由较慢或不稳定的网络或游戏服务器环境下能起到改善作用。

## 依据
当 IPv6 工作正常时不会产生影响。Microsoft 推荐这种方式，而不建议禁用 IPv6，因为禁用 IPv6 可能会破坏部分 Windows 功能 [1]。

## 权衡与风险
仅拥有 IPv6 地址的服务器仍会通过 IPv6 访问；更改的只是优先级顺序。

## 何时不应使用
如果你的网络连接不存在 IPv6 问题，则无需使用。

## 来源
1. https://learn.microsoft.com/en-us/troubleshoot/windows-server/networking/configure-ipv6-in-windows
