# 搜索：不在此设备上保存历史记录

## 摘要
Windows 搜索不再在此电脑上保存你的搜索记录，效果等同于“此设备上的搜索历史记录”开关。现有历史记录不会被删除。

## 工作原理
Windows 搜索会将搜索历史记录保存在设备上以便更快地查找内容，例如如果你之前搜索过某个应用，则会将其排名靠前 [1]。该开关位于“设置 > 隐私和安全性 > 搜索权限” [1]。本应用将 IsDeviceSearchHistoryEnabled 设为 0。Microsoft 未公开该开关背后的注册表值；教程 [2] 展示了该开关所写入的值。我们在真实的 Windows 11 26H2 上进行了测试并确认了该效果，撤销后也会重新还原。

## 为什么可能有帮助
使用此账户的其他人不会看到你搜索过的内容。

## 依据
这是一项个人偏好设置，对帧率或延迟没有影响。

## 权衡与风险
搜索不再根据你过去的搜索记录对结果排序。已保存的历史记录会保留，直到你选择“清除设备搜索历史记录” [1]。

## 何时不应使用
如果你希望搜索记住你经常打开的内容。

## 来源
1. https://support.microsoft.com/en-us/windows/privacy/windows-search-and-privacy
2. https://www.elevenforum.com/t/enable-or-disable-recent-search-history-in-windows-11.5395/
