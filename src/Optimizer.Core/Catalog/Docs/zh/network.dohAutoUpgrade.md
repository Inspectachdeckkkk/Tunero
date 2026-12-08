# 为 Cloudflare、Google 和 Quad9 开启 DNS over HTTPS

## 摘要
当适配器使用 Cloudflare、Google 或 Quad9 DNS 时，Windows 会通过 HTTPS 加密发送解析请求。仅在使用上述 DNS 服务器之一时生效。

## 工作原理
Windows 内置支持这些提供商的 DNS over HTTPS (DoH) 地址。开启 AutoUpgrade 后，当适配器使用已知服务器时，Windows 会自动启用 DoH [1][2]。本应用通过 Set-DnsClientDohServerAddress 为它们的 IPv4 地址开启 AutoUpgrade，并保留原有的回退设置不变 [2]。可配合上方的任意 DNS 预设一起使用。

## 为什么可能有帮助
你的 DNS 查询过程会被加密，使你所处的网络（公共 Wi-Fi、网络运营商）无法读取或篡改你访问的网站记录。

## 依据
由 Microsoft 官方文档说明 [1][2]。DoH 只是为每次请求加上了 HTTPS 连接；DNS 仅用于查找服务器，因此不会改变游戏内的延迟和帧率。

## 权衡与风险
如果所在网络拦截了 DoH 且服务器不允许回退到明文 DNS，在撤销此优化项或更换其他 DNS 服务器之前将无法解析域名。如果未设置这些提供商作为 DNS 服务器，则不会产生任何变化。

## 何时不应使用
在拥有专用 DNS 的公司或学校网络中，或在拦截加密 DNS 的网络中，请勿使用。

## 来源
1. https://learn.microsoft.com/en-us/windows-server/networking/dns/doh-client-support
2. https://learn.microsoft.com/en-us/powershell/module/dnsclient/set-dnsclientdohserveraddress
