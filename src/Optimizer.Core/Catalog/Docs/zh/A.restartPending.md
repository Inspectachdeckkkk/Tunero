# 存在挂起的重启

## 摘要
::: variant update
Windows 更新正在等待重启以完成更新安装。请先重启电脑，然后再更改设置或测试性能。
:::
::: variant servicing
Windows 正在等待重启以完成功能或组件的添加或移除。请先重启电脑，然后再更改设置或测试性能。
:::
::: variant default
检查 Windows 是否正在等待重启以完成更新或功能更改。
:::

## 为什么重要
更新和功能更改通常需要替换正在被占用的文件。Windows 会在下次重启时完成这些替换操作 [1]。在重启之前，更新尚未真正完成：旧文件仍在运行，其他安装程序也可能会拒绝运行 [1]。在此状态下所做的性能测试或系统更改，也可能会在重启过程中被覆盖或还原，因此请务必在重启后再对比性能。

## 我们如何检测
我们会检查 Windows 在等待重启时设置的两个注册表项：对应 Windows 更新的 `HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\WindowsUpdate\Auto Update\RebootRequired`，以及对应添加或移除 Windows 功能的 `HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Component Based Servicing\RebootPending` [2][3]。挂起的文件重命名操作不计入此处：各类程序经常会将其加入队列，通常并不需要立即重启。

## 如何修复
::: variant update
1. 保存你的工作，然后通过 开始 > 电源 > **更新并重启** 重启电脑。
2. 重启后重新运行扫描。部分更新可能需要第二次重启 [1]。
:::
::: variant servicing
1. 保存你的工作并重启电脑。
2. 重启后重新运行扫描。如果经过两三次重启后仍显示此提示，说明某次安装未能顺利完成：请重新安装最新的更新或对应功能 [1]。
:::
::: variant default
无需操作。
:::

## 如何验证修复
重启后重新运行扫描。“检测结果”下的两行应均显示“否”。

## 来源
1. https://learn.microsoft.com/en-us/exchange/plan-and-deploy/deployment-ref/ms-exch-setupreadiness-pendingrebootwindowscomponents
2. https://learn.microsoft.com/en-us/intune/configmgr/core/clients/manage/manage-clients
3. https://learn.microsoft.com/en-us/intune/configmgr/core/servers/deploy/install/list-of-prerequisite-checks
