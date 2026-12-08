# AMD Software 游戏设置

## 摘要
::: status Info
{{gpu}} 适用的 AMD Software: Adrenalin Edition 游戏相关设置。本应用仅对这些设置进行说明；需在 AMD Software 中手动更改。
:::
::: status Ok,Unknown,Problem,Unsupported
推荐的 AMD Software 游戏设置。
:::

## 为什么重要
部分 Radeon 功能会在画质或帧率与功耗或流畅度之间做出权衡，其默认设置取决于驱动程序版本以及你在安装时选择的预设。AMD 的设置库（ADLX）可以更改这些值 [1]，但它属于本应用未包含的原生库，因此本应用仅说明这些设置而不直接修改。

## 我们如何检测
我们检测到一张搭载 AMD 驱动程序的 Radeon 显卡。工作站显卡（Radeon Pro、FirePro、Instinct）会被跳过，因为以下步骤针对的是 AMD Software: Adrenalin Edition。

## 如何修复
1. 打开 **AMD Software: Adrenalin Edition > 游戏 > 显卡**（全局设置或针对单个游戏）。不同驱动程序版本的菜单名称可能略有差异。
2. **Radeon Anti-Lag：**开启。AMD 说明其可通过调节处理器工作节奏来降低受 GPU 限制场景下的输入延迟 [1]。
3. **Radeon Chill：**关闭，除非你希望限制帧率以降低发热和噪音。Anti-Lag 与 Chill 不能同时开启 [1]。
4. **Radeon Boost：**如果你在快速移动画面时察觉到分辨率下降，请将其关闭；它会通过在移动时降低渲染分辨率来提高帧率。
5. **等待垂直刷新：**设为“关闭，除非应用程序指定”；如果开启 FreeSync 时出现卡顿，请关闭 **Enhanced Sync（增强同步）**。
6. **游戏 > 显示器：**对于支持 FreeSync 的显示器，请开启 **AMD FreeSync**。
7. **录制和串流：**如果你不使用“即时重放”，请将其关闭；它会在后台持续录制。

## 如何验证修复
AMD Software 会按游戏显示当前生效的设置。可在“健康状况”页面的基准测试中衡量实际效果。

## 来源
1. https://gpuopen.com/manuals/adlx/adlx-sdk-references/adlx-interfaces/3d-graphics/iadlx3dantilag/setenabled/
