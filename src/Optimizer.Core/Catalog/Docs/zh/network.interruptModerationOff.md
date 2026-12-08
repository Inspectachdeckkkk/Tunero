# 关闭中断调节（专家）

## 摘要
使有线网络适配器立即上报每个数据包，而不是将多个数据包合并上报。这能在电脑内部节省微秒级时间，但会消耗更多处理器时间。效果存在争议。

## 工作原理
开启中断调节时，网络适配器会短暂等待，然后通过一次中断上报多个收到的数据包 [1]。关闭后，适配器每收到一个数据包都会触发一次中断。只有当你的适配器驱动程序提供该标准关键字时，本应用才会修改它 [2]，并随后重启适配器。

## 为什么可能有帮助
每个收到的数据包都能略微更早地到达游戏，省去了适配器原本等待的时间 [1]。Microsoft 将这种电脑内部的延迟描述为通常以微秒计 [3]。

## 依据
数据包传输到游戏服务器的时间以毫秒计，而此设置并不会缩短这一传输时间 [3]。因此，所带来的收益远小于正常的网络延迟波动。我们尚不知晓有任何实测数据表明此项能在游戏中带来收益。

## 权衡与风险
每个数据包都会触发一次中断，在下载或串流等高数据速率场景下会消耗更多处理器时间 [3]。

## 何时不应使用
如果你会在玩游戏的同时进行下载或串流，请勿使用。

## 来源
1. https://learn.microsoft.com/en-us/windows-hardware/drivers/network/interrupt-moderation
2. https://learn.microsoft.com/en-us/windows-hardware/drivers/network/enumeration-keywords
3. https://learn.microsoft.com/en-us/windows-server/networking/technologies/network-subsystem/net-sub-performance-tuning-nics
