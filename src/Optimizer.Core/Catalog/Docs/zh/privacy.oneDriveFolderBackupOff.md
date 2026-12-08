# OneDrive：不备份“桌面”、“文档”和“图片”

## 摘要
OneDrive 将无法再把你的“桌面”、“文档”和“图片”文件夹移动到 OneDrive 中，且不再提示你进行备份。已移动的文件夹会继续留在 OneDrive 中。

## 工作原理
OneDrive 策略“阻止用户将其 Windows 已知文件夹移动到 OneDrive”（KFMBlockOptIn = 1）会阻止将这些文件夹移动到任何 OneDrive 账户；系统不会再提示用户保护其文件夹，且“管理备份”命令会被禁用 [1]。此前已移动的文件夹仍会保留在 OneDrive 中 [1]。

## 为什么可能有帮助
你的“桌面”、“文档”和“图片”文件夹将保留在此电脑本地，不会因误点提示而被上传。

## 依据
Microsoft 官方文档记录的 OneDrive 策略 [1]。对帧率或延迟没有影响。

## 权衡与风险
这些文件夹不会再自动进行云端备份，你需要自行备份。已经在 OneDrive 中的文件夹必须在 OneDrive 设置中手动移回本地。

## 何时不应使用
如果你希望使用 OneDrive 备份这些文件夹。

## 来源
1. https://learn.microsoft.com/en-us/sharepoint/use-group-policy
