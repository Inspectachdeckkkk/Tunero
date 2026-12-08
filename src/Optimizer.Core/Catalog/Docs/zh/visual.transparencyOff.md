# 关闭透明效果

## 摘要
关闭“开始”菜单、任务栏和应用中的模糊半透明背景（Acrylic 和 Mica）。

## 工作原理
Acrylic 会对菜单、浮出控件和面板背后的内容进行模糊处理，Microsoft 称该效果较为消耗 GPU 资源 [1]。Mica 会采样一次壁纸来为窗口背景着色 [2]。设置 EnableTransparency = 0 会将两者切换为纯色背景，效果等同于“设置 > 个性化 > 颜色 > 透明效果” [1][2]。Microsoft 的设置参考文档将用户 Themes\Personalize 项下的 EnableTransparency 列为控制窗口与界面表面透明效果的值 [3]。

## 为什么可能有帮助
桌面上的 Acrylic 表面消耗的 GPU 工作量会略有减少；在集成显卡和使用电池供电时最为明显。

## 依据
在配备独立显卡的电脑上对游戏没有可测量的影响。

## 权衡与风险
纯视觉层面的影响：界面变为纯色背景，而非半透明效果。

## 何时不应使用
如果你喜欢半透明外观并且电脑配备了独立显卡，建议保持开启。

## 来源
1. https://learn.microsoft.com/en-us/windows/apps/design/style/acrylic
2. https://learn.microsoft.com/en-us/windows/apps/design/style/mica
3. https://learn.microsoft.com/en-us/windows/apps/develop/settings/settings-common
