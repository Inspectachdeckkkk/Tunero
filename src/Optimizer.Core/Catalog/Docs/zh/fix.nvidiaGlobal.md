# 重置限制性能的 NVIDIA 全局设置

## 摘要
将限制游戏性能的 NVIDIA 全局设置（帧率限制、电源模式）重置为驱动程序默认值；若启用了 G-SYNC 并强制开启垂直同步，则会将帧率限制设为略低于刷新率。

## 工作原理
NVIDIA 将驱动程序设置存储在配置文件中：包括一个全局配置文件以及针对各游戏的独立配置文件。本应用会通过 NVIDIA 驱动程序设置 API 从全局配置文件中移除所列设置 [1]。各游戏的独立配置文件保持不变。撤销操作会写回先前的值。

在开启 G-SYNC 并强制开启垂直同步的情况下，它不会直接移除较低的帧率限制，而是将其设为比刷新率低 3 FPS：如果不加限制，帧率高于显示器刷新率的游戏会产生垂直同步延迟，而第三方测试网站 Blur Busters 测试发现，比刷新率低 3 FPS 是最稳妥的余量 [4]。

## 为什么可能有帮助
远低于刷新率的全局帧率限制，或被强制设为最低的电源模式，会拖慢所有游戏的运行。移除这些限制后，每款游戏都能按照驱动程序的正常预期运行。

## 依据
按设计，帧率限制会封顶帧率，而最低电源模式会使显卡保持在较低频率；移除它们即可恢复正常表现。NVIDIA 控制面板默认将“最大帧速率”设为关闭 [2]，而驱动程序设置头文件将电源模式的默认值定义为最佳功率 [3]。

## 权衡与风险
如果你是为了降低发热或噪音而特意设置了限制，重置后将失去该效果。这种情况下建议按游戏单独设置。

## 何时不应使用
当你刻意使用全局帧率限制时。

## 来源
1. https://archive.docs.nvidia.com/gameworks/content/gameworkslibrary/coresdk/nvapi/group__drsapi.html
2. https://www.nvidia.com/content/Control-Panel-Help/vLatest/en-us/mergedProjects/nv3d/Manage_3D_Settings_(reference).htm
3. https://github.com/NVIDIA/nvapi/blob/main/NvApiDriverSettings.h
4. https://blurbusters.com/gsync/gsync101-input-lag-tests-and-settings/5/
