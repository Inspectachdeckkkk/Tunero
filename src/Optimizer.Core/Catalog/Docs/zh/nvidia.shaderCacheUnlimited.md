# NVIDIA 着色器缓存：无限制

## 摘要
允许磁盘上的 NVIDIA 着色器缓存不受驱动程序的大小限制自由增长，从而避免已编译的着色器被删除后需要重新编译。

## 工作原理
游戏会针对你的显卡编译着色器；驱动程序会将编译结果存储在磁盘上，并在下次运行时直接复用。NVIDIA 控制面板中的“着色器缓存大小”控制驱动程序可用于此目的的最大磁盘空间，选项包括“已禁用”、“无限制”或 128 MB 到 100 GB 之间的容量 [1]。本应用会将 NVIDIA 设置头文件中为此项定义的最大值写入全局配置文件 [3]。

## 为什么可能有帮助
如果你游玩多款大型游戏，缓存装满意味着旧着色器会被删除并再次编译，这会表现为每次启动游戏前几分钟出现卡顿。

## 依据
驱动程序默认上限为 16 GB [2]。NVIDIA 建议设置一个足以容纳你常玩游戏的上限 [1]；只有当你的游戏所需缓存超过默认值时，“无限制”才会起作用。

## 权衡与风险
游玩多款游戏时，缓存可能会占用大量磁盘空间。安装新版本驱动程序会清除缓存，之后的最初几次游玩可能会在重新编译着色器时出现卡顿 [1]。你也可以在 NVIDIA 缓存文件夹中手动删除它们 [2]。

## 何时不应使用
在容量较小且接近装满的系统盘上，请勿使用。

## 来源
1. https://www.nvidia.com/content/Control-Panel-Help/vLatest/en-us/mergedProjects/nv3d/Manage_3D_Settings_(reference).htm
2. https://nvidia.custhelp.com/app/answers/detail/a_id/5735/~/deleting-nvidia-shader-cache-files
3. https://github.com/NVIDIA/nvapi/blob/main/NvApiDriverSettings.h
