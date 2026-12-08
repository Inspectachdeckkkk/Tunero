# 删除启动项

## 摘要
删除此自动启动项（注册表值、Startup 文件夹中的文件或其他程序的计划任务），操作方式与 Autoruns 相同。Tunero 会先将其备份，因此你可以在“更改记录”页面中恢复。

## 工作原理
每次有人登录时，Windows 会运行 Run 键中的命令行，并运行一次 RunOnce 键中的命令行 [1]。组策略 Run 键 [5]、Command Processor 的 AutoRun 值（每次 cmd.exe 启动时运行）[4]、Startup 文件夹中的文件以及其他程序注册的计划任务也以相同方式工作 [2]。关闭启动项会保留该条目并将其标记为已禁用；“删除”则会像 Autoruns 那样将其移除 [2]。在删除前，Tunero 会保存被删除的内容：保存注册表值及其类型、Startup 文件夹中的文件及其内容，以及任务计划程序导出的任务 XML。“撤销”会写回该值或文件，或使用相同的名称和账户从 XML 重新注册该任务 [3]。保存了存储密码的任务不会提供删除选项，因为重新注册时必须提供该密码 [3]。

## 为什么可能有帮助
程序卸载后留下的条目仍会保留在列表中并指向已不存在的文件；将其删除可以整理列表。RunOnce、策略 Run 和 AutoRun 条目无法在此页面关闭，因此“删除”是在此处阻止它们的唯一方法。

## 依据
没有可测量的性能差异：指向缺失文件的条目在登录时几乎不消耗任何资源。对于仍在运行程序的条目，效果与将其关闭相同。

## 权衡与风险
该程序将不再自动启动，且它可能会在下次运行或更新时重新注册该条目或任务。安装程序为下次登录留下的 RunOnce 条目（用于完成更新）将不会运行；如果程序随后出现异常，请在“更改记录”页面将其还原。如果删除了更新程序任务，程序将停止自动更新。

## 何时不应使用
如果你只是想暂停某个启动项，请改为将其关闭，这样可保留在列表中。对于刚刚运行的安装程序留下的 RunOnce 条目，请先重启电脑让其完成安装。对于你仍在使用的程序的更新任务，建议将其关闭而非删除，或保持开启。

## 来源
1. https://learn.microsoft.com/en-us/windows/win32/setupapi/run-and-runonce-registry-keys
2. https://learn.microsoft.com/en-us/sysinternals/downloads/autoruns
3. https://learn.microsoft.com/en-us/windows/win32/taskschd/taskfolder-registertask
4. https://learn.microsoft.com/en-us/windows-server/administration/windows-commands/cmd
5. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-admx-logon
