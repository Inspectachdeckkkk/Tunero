# 由你自主选择更新重启时间，最长可推迟一周

## 摘要
安装每月更新后，Windows 在检测到更新后的 7 天内（且至少在安装后的 2 天内）不会自动重启。重启时间由你决定。适用于专业版、企业版和教育版。

## 工作原理
在没有策略的情况下，Windows 会在使用时段之外自动安装更新并自行重启 [3]。“指定质量更新的自动更新和重启截止时间”策略会设置截止时间和宽限期 [1][2]。本应用会设置 SetComplianceDeadlineForQU = 1、ConfigureDeadlineForQualityUpdates = 7、ConfigureDeadlineGracePeriod = 2 以及 ConfigureDeadlineNoAutoRebootForQualityUpdates = 1，即“在宽限期结束前不自动重启”选项 [1]。更新会在 Windows 推送后立即安装，而 Windows 会等待重启，直到检测到更新满 7 天或安装满 2 天两者中较晚的时间 [2]。在此之前，系统会提醒你并允许你自行选择时间 [2]。

## 为什么可能有帮助
夜间的自动重启可能会中断长时间下载、渲染任务或挂机运行的游戏。启用此策略后，大约一周内除非你主动选择，否则系统不会重启。

## 依据
经文档记录的 Windows 11 22H2 及更高版本 Windows 更新策略 [1][2]。对帧率或延迟没有影响。

## 权衡与风险
一旦超过截止时间，Windows 会在提前 15 分钟发出警告后无视使用时段强制重启 [2]：请在一周内自行重启以避免这种情况。安全修复仅在重启后生效。该策略还会在更新推送后立即开始安装 [2]。“撤销”会移除该策略。

## 何时不应使用
如果你更希望 Windows 在夜间自动重启，或者你经常数周都不主动重启电脑。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-update
2. https://learn.microsoft.com/en-us/windows/deployment/update/wufb-compliancedeadlines
3. https://learn.microsoft.com/en-us/windows/deployment/update/waas-restart
