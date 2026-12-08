# Windows 应用：禁止截取其他窗口

## 摘要
Windows 应用（应用商店应用和其他打包应用）将无法再自行截取其他窗口或屏幕，也无法隐藏截图边框。桌面程序不受影响。适用于专业版及更高版本。

## 工作原理
Windows 允许应用捕获其他窗口或整个屏幕的图像，并允许应用关闭用于指示正在截图的边框。有两项策略控制 Windows 应用的这些行为：LetAppsAccessGraphicsCaptureProgrammatic 决定 Windows 应用是否可以截取各种窗口或显示器，而 LetAppsAccessGraphicsCaptureWithoutBorder 决定它们是否可以关闭截图边框 [1]。本应用将这两项策略都设为强制拒绝 (2)，使 Windows 应用无法执行这两种操作，且“设置 > 隐私和安全性”下对应的开关会被锁定 [1]。策略变更时已经打开的应用，需要重启后才会生效 [1]。桌面程序（例如大多数游戏、启动器、OBS 和浏览器）不受这些策略约束。

## 为什么可能有帮助
你安装的 Windows 应用将无法在未经你主动触发的情况下录制其他窗口显示的内容，且任何捕获操作都无法再隐藏其边框运行。

## 依据
属于 Microsoft 文档中记载的两项 Windows 策略 [1]；Microsoft 列明其适用于 Windows 11 专业版、企业版和教育版 [1]。这是一项隐私设置，对帧率或延迟没有影响。在测试证实 Windows 自带的屏幕截图工具（例如“截图工具”和 Xbox Game Bar）仍能正常工作之前，它仍处于预览状态。

## 权衡与风险
为你截取屏幕的 Windows 应用（例如应用商店中的截图或会议应用）将无法再执行截图操作。在撤销更改之前，“设置”中的对应开关将保持锁定状态。

## 何时不应使用
如果你使用来自应用商店的 Windows 应用截取屏幕或共享屏幕，请勿使用。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-privacy
