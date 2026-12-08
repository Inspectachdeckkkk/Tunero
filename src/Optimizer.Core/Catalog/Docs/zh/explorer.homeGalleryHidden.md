# 文件资源管理器：隐藏“主页”和“图库”

## 摘要
为你的账户从文件资源管理器的导航窗格中移除“主页”和“图库”。相关数值未由 Microsoft 公开记录，但已通过测试验证。

## 工作原理
“主页”和“图库”是固定在导航窗格中的外壳文件夹。为当前用户创建其类键的副本并将 `System.IsPinnedToNameSpaceTree = 0`，即可为你的账户取消固定这两项 [1][2]。Microsoft 未公开记录这些数值。

## 为什么可能有帮助
精简导航窗格，去除你不使用的条目。

## 依据
在 Windows 11 内部版本 26300 的虚拟机测试中，应用更改后新建的文件资源管理器窗口不再显示“主页”和“图库”，撤销后两者恢复显示。对帧率或延迟没有影响。

## 权衡与风险
如果文件资源管理器默认打开到“主页”，建议同时启用“文件资源管理器打开至‘此电脑’”。最近使用的文件和照片仍保留在各自的文件夹中。

## 何时不应使用
如果你日常使用“主页”或“图库”。

## 来源
1. https://github.com/Raphire/Win11Debloat/blob/master/Regfiles/Hide_Home_from_Explorer.reg
2. https://github.com/Raphire/Win11Debloat/blob/master/Regfiles/Hide_Gallery_from_Explorer.reg
