# 网络文件传输：关闭 SMB 限制

## 摘要
允许 Windows 在高延迟连接下从网络共享全速复制文件。对游戏或互联网下载没有影响。

## 工作原理
SMB 客户端通常会限制高延迟链路上的吞吐量以避免网络超时；设置 DisableBandwidthThrottling = 1 会关闭该限制，从而允许更高的吞吐量 [1]。Microsoft 在其 SMB 客户端调优指南中列出了该设置，并指出这类设置并不适合每一台电脑 [1]。

## 为什么可能有帮助
通过 VPN 或慢速链路与 NAS 或另一台电脑互相复制文件时，速度可能会加快。

## 依据
由 Microsoft 官方文档说明 [1]。它仅影响 SMB 文件传输；低延迟的本地网络很少会触发该限制。

## 权衡与风险
在不可靠的链路上，文件传输可能会遇到该限制原本旨在避免的超时问题。

## 何时不应使用
如果你不通过网络复制文件，或应用后文件传输开始失败，请勿使用。

## 来源
1. https://learn.microsoft.com/en-US/windows-server/administration/performance-tuning/role/file-server
