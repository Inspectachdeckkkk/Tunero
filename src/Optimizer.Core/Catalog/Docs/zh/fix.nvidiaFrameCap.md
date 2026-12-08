# 将帧率限制在 G-SYNC 刷新率以下

## 摘要
将全局 NVIDIA 帧率限制设为比 G-SYNC 显示器刷新率低 3 FPS，以免帧率高于显示器刷新率的游戏产生垂直同步延迟。

## 工作原理
NVIDIA 将驱动程序设置存储在配置文件中：包括一个全局配置文件以及针对各游戏的独立配置文件。本应用会通过 NVIDIA 驱动程序设置 API，在全局配置文件中写入文档记录的“Frame Rate Limiter”（FRL_FPS）设置 [1][2]。拥有自身独立设置值的游戏会保留其设置。撤销操作会恢复先前的状态：无限制，或你此前设为等于或高于刷新率的限制值。

## 为什么可能有帮助
在开启 G-SYNC 并强制开启垂直同步时，如果游戏帧率超过刷新率而触及 G-SYNC 上限，垂直同步就会接管。第三方测试网站 Blur Busters 使用高速相机实测发现，双缓冲垂直同步此时会增加 2 到 6 帧的延迟 [3]。在他们测试的所有刷新率下，将帧率限制在比刷新率低 2 FPS 即可避免此情况，而比刷新率低 3 FPS 是他们推荐的安全余量 [4]。

## 依据
该结论由 Blur Busters 于 2017 年在 Windows 10 上使用搭载 G-SYNC 模块的显示器实测得出；其底层机制（达到刷新率上限时的垂直同步缓冲）至今未变。NVIDIA App 是否将该设置显示为“最大帧速率”尚未在实机上得到确认，因此此修复项带有“尚未在实机上测试”标记。

## 权衡与风险
此限制会应用于所有未单独设置限制的游戏。在启用 G-SYNC 时这不会造成肉眼可见的损失，因为超出刷新率的帧原本也无法无延迟地显示。游戏内置限帧器或 NVIDIA Reflex 的延迟更低；如果游戏提供这些功能，请优先使用它们。

## 何时不应使用
未启用 G-SYNC 时，或你刻意使用其他全局帧率限制时。

## 来源
1. https://archive.docs.nvidia.com/gameworks/content/gameworkslibrary/coresdk/nvapi/group__drsapi.html
2. https://github.com/NVIDIA/nvapi/blob/main/NvApiDriverSettings.h
3. https://blurbusters.com/gsync/gsync101-input-lag-tests-and-settings/4/
4. https://blurbusters.com/gsync/gsync101-input-lag-tests-and-settings/5/
