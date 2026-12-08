# 关闭 Game Bar 捕获

## 摘要
关闭 Xbox Game Bar 捕获，包括会在后台持续录制最后几分钟游戏画面的“录制刚才发生的事”功能。

## 工作原理
开启后台录制后，Windows 会使用 GPU 的视频编码器将最后几分钟的游戏画面持续编码到缓冲区中。本应用会为你的用户账户关闭 Game DVR、应用捕获和后台录制，所用的数值与 WinUtil 相同 [2]。Microsoft 未公开这些每用户数值；独立教程表明它们可关闭 Game Bar 录制 [3][4] 以及“录制刚才发生的事” [5]，且 Microsoft 的捕获 API 使用相同的设置名称 [6]。有文档记录的策略“AllowGameDVR”可为整台电脑关闭录制 [1]；在 Pro、Enterprise 和 Education 上，“通过策略关闭 Game Bar 录制”使用的就是该策略。Game Bar 本身会保持安装状态。

## 为什么可能有帮助
持续录制会占用 GPU 编码器时间、内存和磁盘写入。关闭它可在游戏时消除这部分负载。

## 依据
当后台录制本就关闭时（通常的默认设置），此项不会带来可测量的变化。当它开启时，GPU 的视频编码器会在游戏期间全程工作；我们未找到关于其性能开销的公开测量数据。

## 权衡与风险
你将无法使用 Game Bar 剪辑和“录制刚才发生的事”快捷键。使用 NVIDIA ShadowPlay 或 OBS 录制不受影响。

## 何时不应使用
如果你使用 Game Bar 剪辑功能，请保留开启。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-applicationmanagement
2. https://github.com/ChrisTitusTech/winutil
3. https://www.tenforums.com/tutorials/8637-game-bar-turn-off-windows-10-a.html
4. https://www.thewindowsclub.com/enable-disable-game-dvr-windows-10
5. https://www.elevenforum.com/t/enable-or-disable-record-what-happened-for-gaming-captures-in-windows-11.17900/
6. https://learn.microsoft.com/en-us/uwp/api/windows.media.capture.appcapturesettings
