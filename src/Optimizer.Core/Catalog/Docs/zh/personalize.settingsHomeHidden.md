# 设置：隐藏“主页”

## 摘要
使用有文档记录的“设置页面可见性”策略隐藏“设置”应用的“主页”，使“设置”打开时直接进入其他页面。适用于专业版、企业版和教育版。

## 工作原理
“设置页面可见性”策略会隐藏其中列出的“设置”页面；值 hide:home 用于隐藏地址为 ms-settings:home 的页面 [1]。Microsoft 将该策略列为适用于专业版、企业版和教育版 [1]。对应的注册表值为 SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\Explorer 下的 SettingsPageVisibility。

## 为什么可能有帮助
打开“设置”时不再显示“主页”及其卡片，直接进入具体的设置页面。

## 依据
有文档记录的策略 [1]。对帧率或延迟没有影响。

## 权衡与风险
如果其他程序或管理员已经使用此策略隐藏了某些页面，此优化项会替换该列表；撤销时会将其恢复。

## 何时不应使用
如果你日常会使用“设置”的“主页”。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-settings
