# 关闭延迟 TCP 确认（TcpAckFrequency）

## 摘要
使 Windows 立即确认每一个收到的 TCP 数据段，而不是等待后再确认。仅影响 TCP 连接。对游戏的影响存在争议。

## 工作原理
默认情况下，Windows 每收到两个 TCP 数据段确认一次，或在 200 ms 计时器到期后确认单个数据段，以减少发送的数据包数量 [1]。在每个活动网络接口下设置 TcpAckFrequency = 1 会使 Windows 立即确认每一个数据段 [1]。Nagle 算法是发送端上的另一种机制，它会在早先的数据尚未被确认时暂缓发送小数据包 [2]。程序可以通过 TCP_NODELAY 选项为自身的连接关闭该算法 [3]。Microsoft 没有记录任何可为整个系统关闭 Nagle 算法的注册表值，因此本应用不会设置相关项。

## 为什么可能有帮助
如果游戏服务器发送小型 TCP 消息并等待确认后再发送后续消息，更快的确认可以缩短这种等待时间。

## 依据
Microsoft 不建议在未仔细评估环境的情况下更改默认值 [1]。游戏究竟使用 TCP 还是 UDP 传输实时流量取决于具体游戏；UDP 没有确认机制，因此此设置不会影响 UDP 流量。我们尚不知晓有任何实测数据表明此项在当前游戏中能带来收益。

## 权衡与风险
网络上的确认数据包会增多，尤其是在进行大型下载时。

## 何时不应使用
除非某款基于 TCP 的特定游戏表现出可测量的收益，否则无需使用。该值按接口设置；之后新连接的适配器不会自动应用该值。

## 来源
1. https://learn.microsoft.com/en-us/troubleshoot/windows-server/networking/registry-entry-control-tcp-acknowledgment-behavior
2. https://www.rfc-editor.org/rfc/rfc896
3. https://learn.microsoft.com/en-us/windows/win32/winsock/ipproto-tcp-socket-options
