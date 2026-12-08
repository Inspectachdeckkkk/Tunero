# 保守服务预设

## 摘要
将大多数电脑不需要的三个服务设为“手动”：Downloaded Maps Manager（已下载的地图管理器）、Program Compatibility Assistant（程序兼容性助手）和 Distributed Link Tracking Client（分布式链接跟踪客户端）。

## 工作原理
这三个服务会被设置为按需启动（手动），而不是随 Windows 启动 [2]。它们并未被禁用：应用或 Windows 触发器仍可启动它们。Program Compatibility Assistant 在 Windows 11 26H2 上具备此类启动触发器（可通过 `sc qtriggerinfo PcaSvc` 列出），因此它在需要时仍会运行。

## 为什么可能有帮助
随 Windows 启动的服务更少，后台活动也会略微减少。

## 依据
空闲服务几乎不占用处理器时间；帧率没有可测量的提升，因此其影响评级为 0。Microsoft 针对 Windows Server 2016 的服务指南将这些地图服务和兼容性服务列为可安全禁用 [1]；Windows 11 没有此类官方列表。

## 权衡与风险
“地图”应用已被弃用，因此地图服务几乎没有需要处理的工作 [3]。Distributed Link Tracking 不再持续运行后，移动到其他驱动器或电脑的文件快捷方式将不会自动修复。兼容性助手仍会通过其触发器继续工作。

## 何时不应使用
如果你的网络环境需要在文件移动后仍保持指向其他电脑上文件的链接有效，请勿使用。

## 来源
1. https://learn.microsoft.com/en-us/windows-server/security/windows-services/security-guidelines-for-disabling-system-services-in-windows-server
2. https://learn.microsoft.com/en-us/windows/win32/api/winsvc/nf-winsvc-changeserviceconfigw
3. https://learn.microsoft.com/en-us/windows/whats-new/deprecated-features
