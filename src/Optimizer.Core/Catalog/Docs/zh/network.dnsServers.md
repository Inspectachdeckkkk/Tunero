# 公共 DNS 服务器

## 摘要
将已连接物理网络适配器的 IPv4 DNS 服务器设为公共解析器。这会影响域名解析速度，但不会改变游戏内的延迟。

## 工作原理
每次建立连接前都需要先解析域名（例如游戏的登录服务器）。通常由路由器或网络运营商的 DNS 服务器来响应。本应用会通过 Windows 网络配置，将每个已连接物理适配器的 IPv4 DNS 服务器设为所选提供商的地址 [1]，使用的是各提供商公开的地址 [2][3][4][5][6]。虚拟适配器（例如 VPN 或虚拟机适配器）不会被更改，因此 VPN 仍会保留其自身的 DNS。由路由器下发的 IPv6 DNS 服务器会保持配置不变，因此 Windows 仍可使用它们。“撤销”会恢复之前的设置，包括“自动”（DHCP）。在本应用启动后才连接的适配器不会被更改。

## 为什么可能有帮助
缓慢或不稳定的 DNS 服务器会拖慢每一次新连接：启动器、商店页面、联机匹配。“显卡与 DNS”页面上的 DNS 基准测试可测量当前网络下哪台服务器响应最快。

## 依据
DNS 仅用于查找服务器。游戏一旦建立连接，DNS 就不再参与其中，因此延迟和帧率都不会改变。这也是其影响为 0 的原因。

## 权衡与风险
部分网络运营商的 DNS 服务器能更精准地匹配就近的下载服务器。公司或学校网络可能需要使用其内部 DNS。Quad9 会拦截被其判定为恶意的域名 [4]，极少数情况下可能误伤正常网站。AdGuard DNS 的默认服务器会拦截广告和追踪器 [6]：部分依赖这些服务的网站或应用可能无法正常运行。

## 何时不应使用
在公司或学校网络中，或者当你网络运营商的 DNS 在基准测试中已经足够快时，请勿使用。

## 来源
1. https://learn.microsoft.com/en-us/windows/win32/cimwin32prov/setdnsserversearchorder-method-in-class-win32-networkadapterconfiguration
2. https://developers.cloudflare.com/1.1.1.1/ip-addresses/
3. https://developers.google.com/speed/public-dns/docs/using
4. https://www.quad9.net/service/service-addresses-and-features/
5. https://www.opendns.com/setupguide/
6. https://adguard-dns.io/en/public-dns.html
