# 文件资源管理器：项目复选框

## 摘要
在文件和文件夹旁显示复选框以便同时选择多个项目，效果与“查看 > 显示 > 项目复选框”相同。

## 工作原理
项目复选框会在文件和文件夹旁显示一个方框 [1]。本应用将 `AutoCheckSelect` 设为 `1`。Microsoft 说明了该开关的作用 [1]，但未公开记录其背后的注册表值；本应用写入的正是 Windows 本身用于该开关的值。在真实 Windows 11 26H2 上的测试已确认该效果，撤销后也会将其移除。

## 为什么可能有帮助
无需按住 Ctrl 键即可多选文件。

## 依据
属于个人使用偏好，对帧率或延迟没有影响。

## 权衡与风险
文件名旁会略微增加视觉干扰。

## 何时不应使用
如果你习惯使用 Ctrl 和 Shift 键来选择文件。

## 来源
1. https://support.microsoft.com/en-us/windows/experience/fileexplorer/file-explorer-in-windows
