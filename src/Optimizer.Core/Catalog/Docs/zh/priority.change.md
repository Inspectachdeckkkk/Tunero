# 程序的启动优先级

## 摘要
Windows 每次启动该程序时，都会使用所选的 CPU 优先级以及可选的低磁盘和内存优先级，无需在后台常驻任何程序。永不提供“实时”优先级。

## 工作原理
每个进程都有一个优先级类别；Windows 会优先将处理器时间分配给更高类别的进程 [1]。Image File Execution Options 是 Windows 在程序启动时读取的按程序设置 [2]。该应用会在 Image File Execution Options\<program>\PerfOptions 下写入 CpuPriorityClass（低磁盘优先级写入 IoPriority，低内存优先级写入 PagePriority）。内存优先级是对内存管理器的提示：当它从程序回收内存页时，会优先从较低优先级的程序回收 [3]。Microsoft 为优先级类别、内存优先级和 Image File Execution Options 提供了文档，但未记录 PerfOptions 的具体值。在 Windows 11 虚拟机中的测试证实 Windows 会应用这些设置：配置了“低于正常”和低磁盘优先级规则的程序在启动时同时生效了这两项，并在“撤销”后恢复为“正常”；将 PagePriority 设为 1、2 或 3 时，程序以该内存优先级启动，移除该值后恢复为正常（5）。

## 为什么可能有帮助
设为“高于正常”的游戏在后台程序繁忙时仍能保有其处理器时间份额；设为“低于正常”或“低”的备份或下载工具则不会抢占资源。为游戏旁保持打开的启动器或聊天程序设置低内存优先级，可让 Windows 在内存紧张时优先从它们回收内存。

## 依据
提高游戏优先级仅在其他程序同时争夺处理器资源时才有帮助；在基本空闲的电脑上没有任何变化。低内存优先级也仅在内存紧张时才有意义。目前没有公开的测试数据显示这两者能带来普遍的帧率提升，因此其影响评级为“存在争议”。

## 权衡与风险
“高”优先级可能导致该程序繁忙时 Windows 其余部分响应变慢 [1]。某些反作弊系统会检查 Image File Execution Options；如果游戏无法启动，请移除该规则。该规则适用于所有具有此文件名的程序。设为低内存优先级的程序在内存紧张时留在后台后，切回前台时可能会感觉响应较慢。

## 何时不应使用
对于已经运行流畅的程序无需使用；对于会长时间占满处理器的任何程序，不要使用“高”优先级。

## 来源
1. https://learn.microsoft.com/en-us/windows/win32/procthread/scheduling-priorities
2. https://learn.microsoft.com/en-us/windows-hardware/drivers/debugger/gflags-overview
3. https://learn.microsoft.com/en-us/windows/win32/api/processthreadsapi/ns-processthreadsapi-memory_priority_information
