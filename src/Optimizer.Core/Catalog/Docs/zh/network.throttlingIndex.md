# 关闭网络节流（NetworkThrottlingIndex）

## 摘要
关闭 MMCSS 在播放音频或视频时对网络流量施加的数据包速率限制（见于 Windows Vista 文档）。在 Windows 11 上尚未验证。效果存在争议。

## 工作原理
在 Windows Vista 中，多媒体类计划程序服务（MMCSS）会指示网络协议栈在多媒体播放运行期间每毫秒最多传递 10 个收到的数据包，使网络处理不至于打断音频播放 [1]。NetworkThrottlingIndex 用于设置此限制；设为 0xFFFFFFFF 可将其关闭 [2]。当前的 Microsoft MMCSS 文档并未提及该值 [3]，因此尚无法验证 Windows 11 是否仍在应用此限制。由于 Microsoft 未针对当前 Windows 版本记录该值，此优化项属于预览项目。重启后生效。

## 为什么可能有帮助
如果该限制处于生效状态，它会拖慢每秒接收大量数据包的高速传输，例如在播放音乐的同时通过局域网复制大文件。

## 依据
Microsoft 对此唯一的说明是一篇 2007 年关于 Windows Vista 的文章。文章指出，即使在当时最好的宽带连接上，互联网流量也低于此限制 [1]。我们尚不知晓任何在 Windows 11 上的实测数据，也未见到表明其对游戏有影响的测试结果。

## 权衡与风险
Microsoft 当初添加此限制是因为在单核处理器电脑上的测试中，高负载网络流量会导致音视频播放卡顿爆音 [1]。关闭该限制后，这一情况在性能较弱的硬件上可能会再次出现。

## 何时不应使用
联机游戏无需此设置。如果应用后在大型下载期间出现音频爆音，请撤销它。

## 来源
1. https://learn.microsoft.com/en-us/archive/blogs/markrussinovich/vista-multimedia-playback-and-network-throughput
2. https://support.tibco.com/s/article/Tibco-KnowledgeArticle-Article-38041
3. https://learn.microsoft.com/en-us/windows/win32/procthread/multimedia-class-scheduler-service
