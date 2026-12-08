# 在沙盒中运行 Microsoft Defender

## 摘要
让 Microsoft Defender 中负责检查文件内容的部分在独立的沙盒进程中运行，从而防止文件解析器中的漏洞接管整个系统。需要重启生效。

## 工作原理
微软文档记录了设置系统级环境变量 MP_FORCE_USE_SANDBOX = 1 并重启的方法；重启后，内容进程 MsMpEngCP.exe 会与 MsMpEng.exe 一同运行 [1]。这需要 Defender 处于主动模式 [1]。

## 为什么可能有帮助
攻击者曾找到利用 Defender 内容解析器漏洞的方法；在沙盒中运行时，这类漏洞无法触及系统的其余部分 [1]。

## 依据
由微软官方文档记录 [1]。启用沙盒会在杀毒引擎旁额外运行一个进程 [1]。

## 权衡与风险
会多运行一个进程。“撤销”会移除该环境变量；重启后，Defender 将恢复为不使用沙盒运行。

## 何时不应使用
如果你使用其他杀毒软件；此时 Defender 不处于主动模式，该设置不会生效。

## 来源
1. https://learn.microsoft.com/en-us/defender-endpoint/sandbox-mdav
