# 程序重定向（Image File Execution Options，专家模式）

## 摘要
移除“Debugger”重定向，避免 Windows 在每次启动该程序时转而启动另一个程序。

## 工作原理
Image File Execution Options 可以指定一个调试器，让 Windows 在启动目标程序时改为启动该调试器：Microsoft 在 Image File Execution Options\<program name> 下的 Debugger 值文档中说明了这一用途 [2][3]，Autoruns 也会列出此类条目 [1]。Process Explorer 等工具会主动利用它来替代任务管理器；而恶意软件则会利用它来拦截或劫持程序。本应用仅删除 Debugger 值。“撤销”会将其写回。

## 为什么可能有帮助
如果该重定向并非有意设置，移除后原程序即可恢复正常启动。

## 依据
除非游戏或启动器本身被重定向，否则对游戏没有影响。

## 权衡与风险
你主动设置的替代工具（例如用 Process Explorer 替代任务管理器）将停止生效。

## 何时不应使用
如果该重定向是你自己设置的，请勿使用。

## 来源
1. https://learn.microsoft.com/en-us/sysinternals/downloads/autoruns
2. https://learn.microsoft.com/en-us/windows-hardware/drivers/debugger/gflags-details
3. https://learn.microsoft.com/en-us/windows/win32/services/debugging-a-service
