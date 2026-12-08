# 关闭电源节流

## 摘要
阻止 Windows 以省电模式运行后台进程。主要适用于笔记本电脑以及带有能效核心的 CPU。

## 工作原理
开启电源节流时，Windows 会将后台任务归类为 EcoQoS，并尝试以更省电的方式运行它们，例如降低频率或调度到能效核心上 [1]。PowerThrottlingOff = 1 是 Windows 策略“关闭电源节流”的注册表值，可在全系统范围内关闭该机制 [2]。当 Windows 电源模式设为“最佳性能”时，Windows 已经默认让所有应用退出电源节流 [3]。

## 为什么可能有帮助
与游戏同时运行的辅助工具（例如语音聊天、悬浮窗或直播推流软件）在失去前台焦点后，不会因此被降速。

## 依据
我们未找到针对游戏表现的实测数据。在没有能效核心的台式机上，Windows 几乎没有可节流的空间；而在混合架构 CPU 和笔记本电脑上，实际可见的结果是后台应用保持全速运行，而非游戏本身帧率提高。

## 权衡与风险
功耗会增加，在使用电池时尤为明显。应用此项后，本应用会提示需要重启。

## 何时不应使用
在没有能效核心的台式机上没有实际作用。在笔记本电脑上，请权衡对电池续航的消耗。

## 来源
1. https://learn.microsoft.com/en-us/windows/win32/api/processthreadsapi/nf-processthreadsapi-setprocessinformation
2. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-admx-power
3. https://learn.microsoft.com/en-us/windows-hardware/customize/desktop/customize-power-slider
