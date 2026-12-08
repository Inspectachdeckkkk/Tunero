# Microsoft Defender：阻止潜在不受欢迎的应用

## 摘要
Microsoft Defender 会在下载或尝试安装潜在不受欢迎的软件（例如捆绑的广告软件和工具栏）时将其阻止。适用于专业版、企业版和教育版。

## 工作原理
Microsoft Defender 策略 PUAProtection 决定检测到潜在不受欢迎的应用时是进行阻止、审核还是允许；未配置等同于已禁用 [1]。本应用将其设置为阻止（1）[1]。仅当 Microsoft Defender 为当前活动的防病毒软件时生效。

## 为什么可能有帮助
带有广告软件或浏览器修改内容的安装程序会在安装前被拦截。

## 依据
此为 Microsoft 官方文档记录的 Defender 策略 [1]。扫描仅在文件下载或安装时占用极少时间。

## 权衡与风险
Microsoft Defender 可能会阻止你主动下载的某些文件（例如带有捆绑推广内容的免费工具）；此时你可以在“Windows 安全中心 > 保护历史记录”中允许该文件。

## 何时不应使用
如果你使用其他防病毒软件，或经常安装会被 Microsoft Defender 判定为潜在不受欢迎的工具，请勿开启。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-defender
