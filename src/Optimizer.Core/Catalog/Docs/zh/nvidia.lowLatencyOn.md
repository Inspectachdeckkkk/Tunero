# NVIDIA 低延迟模式：开

## 摘要
将处理器在显卡之前预先准备的帧数限制为 1 帧。可降低受 GPU 限制的 DirectX 9 和 11 游戏中的输入延迟。

## 工作原理
通常情况下，驱动程序会让处理器提前排队准备几帧画面，以确保显卡不会空等。NVIDIA 控制面板中的“低延迟模式：开”会将队列限制为 1 帧，这与之前的“最大预渲染帧数”= 1 设置相同 [1][2]。本应用通过 NVIDIA 的驱动程序设置 API 将该值写入全局配置文件；该设置列在 NVIDIA 的公开设置头文件中 [4]。DirectX 12 和 Vulkan 游戏由游戏自身决定渲染队列，因此不受此设置影响 [1]。

## 为什么可能有帮助
当显卡成为瓶颈时，队列中每多一帧，就会在你的输入与显示画面之间增加一帧延迟。从几帧缩减到 1 帧后，延迟最多可减少与被移除帧数相当的时长。

## 依据
NVIDIA 表示，低延迟模式在游戏受 GPU 限制且帧率约为 60 至 100 FPS 时效果最明显，并指出 DirectX 12 和 Vulkan 游戏会自行决定队列长度 [1]。对于支持 NVIDIA Reflex 的游戏，NVIDIA 建议使用游戏内的 Reflex，而不是驱动程序的低延迟设置 [3]。

## 权衡与风险
在受 CPU 限制的游戏中，较短的队列可能会略微降低帧率或导致帧时间不均匀。此处不提供“超高”级别。

## 何时不应使用
在支持 NVIDIA Reflex 的游戏中（请改为在游戏中开启 Reflex [3]），或如果开启后出现帧时间不稳定的情况，请勿使用。

## 来源
1. https://www.nvidia.com/en-us/geforce/news/gamescom-2019-game-ready-driver/
2. https://www.nvidia.com/content/Control-Panel-Help/vLatest/en-us/mergedProjects/nv3d/Manage_3D_Settings_(reference).htm
3. https://www.nvidia.com/en-us/geforce/news/reflex-low-latency-platform/
4. https://github.com/NVIDIA/nvapi/blob/main/NvApiDriverSettings.h
