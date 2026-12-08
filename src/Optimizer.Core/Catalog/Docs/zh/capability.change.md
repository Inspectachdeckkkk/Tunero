# 添加或移除 Windows 功能

## 摘要
使用 DISM 添加或移除此 Windows 功能（按需功能），类似于“设置 > 系统 > 可选功能”。添加功能时将从 Windows 更新下载。

## 工作原理
功能是独立安装的 Windows 组件，例如 PowerShell ISE 或 OpenSSH 客户端 [1]。本应用会运行带 /Remove-Capability 或 /Add-Capability 参数的 DISM；添加时会在 Windows 更新中查找对应的程序包 [2]。“撤销”会重新添加或移除它。

## 为什么可能有帮助
移除不使用的工具可以释放数 MB 空间，并将它们从“开始”菜单和命令行中移除。重新添加某项功能（例如为旧脚本添加 WMIC）则无需从其他渠道寻找安装程序。

## 依据
由 Microsoft 官方文档记录 [1][2]。这些功能不会在后台运行，因此移除它们既不会改变帧率，也不会改变延迟。

## 权衡与风险
调用了已移除工具的程序或脚本将无法正常工作，直到你重新添加该工具为止。添加功能需要连接到 Windows 更新的网络。

## 何时不应使用
如果你需要使用该工具，或有旧脚本、安装程序需要调用它。

## 来源
1. https://learn.microsoft.com/en-us/windows-hardware/manufacture/desktop/features-on-demand-non-language-fod
2. https://learn.microsoft.com/en-us/windows-hardware/manufacture/desktop/dism-capabilities-package-servicing-command-line-options
