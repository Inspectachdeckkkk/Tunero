# 关闭 LLMNR

## 摘要
Windows 不再向局域网内的所有设备广播查询 DNS 未找到的名称（LLMNR），从而防止公共 Wi-Fi 中的攻击者借机伪造应答并截获登录凭据。部分打印机或 NAS 之后可能需要改用 IP 地址访问。

## 工作原理
LLMNR 通过多播向同一子网内的其他设备发送名称查询，在没有 DNS 服务器的情况下也能工作 [1]。启用“关闭多播名称解析”策略（EnableMulticast = 0）后，所有网络适配器上的 LLMNR 都会被禁用 [1]。

## 为什么可能有帮助
同一网络上的攻击者（例如在公共 Wi-Fi 中）可以冒充你查找的设备来应答这些查询。如果该设备需要登录，Windows 就会将你的用户名和密码哈希发送给攻击者，攻击者便可离线破解 [2]。关闭 LLMNR 后，就不会发出这类可供伪造应答的查询。

## 依据
一项有微软文档记录的 Windows 策略 [1]。MITRE ATT&CK 将在不需要时关闭 LLMNR 列为针对此类攻击的防御措施 [2]。对帧率或延迟没有影响。

## 权衡与风险
仅能通过 LLMNR 发现的设备（例如家庭网络中没有 DNS 名称的部分打印机或 NAS 设备）可能需要使用其 IP 地址来连接。

## 何时不应使用
如果你习惯通过名称访问家庭网络中的设备，且关闭后无法正常访问，请勿使用。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-admx-dnsclient
2. https://attack.mitre.org/techniques/T1557/001/
