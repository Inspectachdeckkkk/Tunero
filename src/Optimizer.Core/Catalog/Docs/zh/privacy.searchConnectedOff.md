# Windows 搜索：禁用位置信息，并在企业版和教育版上禁用网页搜索

## 摘要
搜索不再使用你的位置信息。在企业版和教育版上还会停止网页搜索；在专业版上如需停止网页搜索，请使用“关闭开始菜单搜索中的网页结果”。适用于专业版、企业版和教育版。

## 工作原理
Microsoft 列出了三项用于限制连接的 Windows 搜索策略：“不允许 Web 搜索”(DisableWebSearch = 1)、“不要在搜索中搜索 Web 或显示 Web 结果”(ConnectedSearchUseWeb = 0) 以及将“允许搜索使用位置”设为 0 [1][2]。Microsoft 将“不要在搜索中搜索 Web 或显示 Web 结果”列为仅适用于企业版和教育版，不适用于专业版 [2]。“不允许 Web 搜索”仅出现在 Microsoft 针对企业版的连接指南中 [1]，因此文档中记录在专业版上仅“允许搜索使用位置”生效 [2]。若也要在专业版上移除开始菜单搜索中的网页结果，请使用“关闭开始菜单搜索中的网页结果”优化项。

## 为什么可能有帮助
在企业版和教育版上，你在搜索中输入的内容会保留在此电脑上。在全部三个版本中，搜索都无法使用你的位置信息来获取结果。

## 依据
有文档记录的 Windows 策略 [1][2]。这是一项隐私设置，对帧率或延迟没有影响。

## 权衡与风险
搜索不再使用你的位置信息来提供结果。在企业版和教育版上，搜索仅查找此电脑上的应用、设置和文件，如需网页结果请打开浏览器。在专业版上，除非同时使用“关闭开始菜单搜索中的网页结果”，否则网页结果仍可能出现。

## 何时不应使用
如果你在 Windows 搜索中使用网页结果。

## 来源
1. https://learn.microsoft.com/en-us/windows/privacy/manage-connections-from-windows-operating-system-components-to-microsoft-services
2. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-search
