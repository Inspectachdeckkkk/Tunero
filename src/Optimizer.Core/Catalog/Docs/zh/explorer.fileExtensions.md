# 显示文件扩展名

## 摘要
在文件资源管理器中显示 .exe 或 .zip 等文件扩展名。这是一项易用性与安全性设置，无性能影响。

## 工作原理
将 HideFileExt 设为 0 会显示已知文件类型的扩展名，效果等同于“文件资源管理器 > 查看 > 显示 > 文件扩展名”[1]，或“设置 > 系统 > 高级 > 文件资源管理器 > 显示文件扩展名”（在 25H2 版本之前称为“开发者选项”）[2]。Microsoft 的组策略首选项规范在用户资源管理器高级设置中明确指出了 HideFileExt 为此选项对应的注册表值 [3]。

## 为什么可能有帮助
你可以看清文件的真实类型，例如识别伪装的“document.pdf.exe”。

## 依据
无性能影响。

## 权衡与风险
文件名看起来会更长；重命名文件时可能会误改扩展名。

## 何时不应使用
除非你更喜欢较短的文件名，否则没有不使用的理由。

## 来源
1. https://support.microsoft.com/en-us/windows/common-file-name-extensions-in-windows-da4a4430-8e76-89c5-59f7-1cdbbc75cb01
2. https://learn.microsoft.com/en-us/windows/advanced-settings/
3. https://learn.microsoft.com/en-us/openspecs/windows_protocols/ms-gppref/3c837e92-016e-4148-86e5-b4f0381a757f
