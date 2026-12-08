# 上午 8 点至凌晨 2 点禁止更新自动重启

## 摘要
Windows 在上午 8 点至次日凌晨 2 点之间不会因更新而自动重启，避免打断晚间的游戏或深夜下载。适用于专业版、企业版和教育版。

## 工作原理
Windows 会在活动时间之外自动重启以完成更新，默认活动时间为上午 8 点至下午 5 点 [1]。策略“在活动时间禁止自动重启以安装更新”会固定活动时间范围：本应用设置 `SetActiveHours = 1`、`ActiveHoursStart = 8` 和 `ActiveHoursEnd = 2` [1]。18 小时是 Windows 允许的最大跨度 [1][2]。更新仍会照常下载和安装，只是自动重启会推迟到凌晨 2 点之后。

## 为什么可能有帮助
在默认时间段下，自动重启可能会发生在大多数人玩游戏的晚间时段。启用该策略后，重启会推迟到深夜进行。

## 依据
这是 Microsoft 官方记录的 Windows 更新策略 [1][2]。对帧率或延迟没有影响。

## 权衡与风险
启用此策略期间，你在“设置”中自行选择的活动时间将不再适用 [2]。更新仍需要重启才能生效，因此电脑必须在这段时间之外保持开机或由你手动重启 [2]。撤销会移除该策略。

## 何时不应使用
如果你主要在深夜使用电脑，或者希望 Windows 根据你的使用习惯自动调整活动时间。

## 来源
1. https://learn.microsoft.com/en-us/windows/deployment/update/waas-restart
2. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-update
