# 在独立显卡上运行游戏

## 摘要
为每个检测到的游戏将 Windows 图形首选项设为“高性能”，让 Windows 优先请求使用独立显卡而非集成显卡。

## 工作原理
Windows 会在你的用户配置文件中保存每个应用的 GPU 首选项（UserGpuPreferences，即“设置 > 系统 > 屏幕 > 显示卡”对应的列表）。本应用会为检测到的每个游戏可执行文件添加 GpuPreference=2 条目，同时保留其他值。值 2 对应 DirectX 首选项中的“高性能”，即请求性能最强的 GPU（例如独立显卡）[1]。Microsoft 记录了该 DirectX 首选项本身，但未公开说明此注册表列表；这些条目与“设置”页面写入的内容一致。

## 为什么可能有帮助
在配备双 GPU 的电脑上，如果游戏最终运行在集成显卡上，帧率会大幅降低。若未指定首选项，DirectX 会优先列出驱动主显示器的适配器 [2]，而在采用混合显卡的笔记本电脑上，这通常是集成显卡。

## 依据
显卡驱动程序本身也可以将游戏分配至独立显卡：NVIDIA 的驱动程序配置文件会告知系统哪些游戏需要 GeForce GPU [3]。当某款游戏未被此类配置文件覆盖时，Windows 首选项就能发挥作用。若未检查游戏实际使用的 GPU（“任务管理器 > 性能 > GPU”），则无法判断游戏此前是否受到影响。

## 权衡与风险
笔记本电脑在运行这些游戏时功耗会略有上升。如果识别到的可执行文件有误（例如只是启动器），请在“设置 > 系统 > 屏幕 > 显示卡”中手动添加正确的程序。

## 何时不应使用
在仅有一块 GPU 的电脑上，或“任务管理器”已显示游戏正在独立显卡上运行时，无需使用此项。

## 来源
1. https://learn.microsoft.com/en-us/windows/win32/api/dxgi1_6/ne-dxgi1_6-dxgi_gpu_preference
2. https://learn.microsoft.com/en-us/windows/win32/api/dxgi/nf-dxgi-idxgifactory-enumadapters
3. https://www.nvidia.com/en-us/geforce/news/rtx-laptops-advanced-optimus/
