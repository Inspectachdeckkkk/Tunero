# 启用长文件路径

## 摘要
允许声明支持的应用程序使用超过 260 个字符的文件路径。有助于处理层级较深的项目文件夹，例如开发工具和模组管理器中的目录。

## 工作原理
除非设置了 `LongPathsEnabled = 1` 且应用程序在其清单中声明支持长路径，否则 Windows 会将路径限制在 260 个字符以内 [1][2]。每个进程仅在启动时读取一次该值，因此重启可让所有应用程序识别此更改 [1]。

## 为什么可能有帮助
在支持长路径的应用程序中，复制或解压多层嵌套文件夹时将不再因路径过长而报错失败。

## 依据
由 Microsoft 官方记录 [1][2]。对帧率或延迟没有影响。

## 权衡与风险
未声明支持长路径的应用程序仍然无法使用此类路径 [1]。

## 何时不应使用
如果你从不处理多层嵌套的深层文件夹。

## 来源
1. https://learn.microsoft.com/en-us/windows/win32/fileio/maximum-file-path-limitation
2. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-admx-filesys
