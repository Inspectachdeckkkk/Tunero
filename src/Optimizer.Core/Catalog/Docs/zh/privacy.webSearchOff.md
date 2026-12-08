# 关闭开始菜单搜索中的网页结果

## 摘要
“开始”菜单搜索仅显示此电脑上的结果。Microsoft 仅在文档中说明此策略适用于文件资源管理器，因此其对“开始”菜单的影响并未得到 Microsoft 确认。

## 工作原理
启用用户策略“关闭在文件资源管理器搜索框中显示最近搜索条目” [1]。Microsoft 仅针对文件资源管理器记录了此策略，启用后不再显示或保存最近的搜索记录。在 Windows 11 上，它还会移除“开始”菜单搜索中的网页结果和建议，但 Microsoft 并未在文档中说明这一点。有文档记录的策略“不要在搜索中搜索 Web 或显示 Web 结果”仅适用于企业版和教育版 [2]。

## 为什么可能有帮助
减少离开此电脑的数据量。对性能没有可测量的影响。

## 依据
这是一项隐私设置；它不会改变帧率或延迟。

## 权衡与风险
你需要改用浏览器搜索网页，而不能在“开始”菜单中直接搜索。文件资源管理器也不再为你提供以前的搜索建议。

## 何时不应使用
如果你习惯使用“开始”菜单搜索网页。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-admx-windowsexplorer
2. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-search
