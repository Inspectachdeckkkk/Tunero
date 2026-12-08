# 将遥测设为最低级别

## 摘要
将诊断数据设为你的 Windows 版本所允许的最低级别，禁用 DiagTrack 服务以及兼容性和 CEIP 任务。在预览体验版本上不可用。

## 工作原理
策略 AllowTelemetry = 0 请求“关闭诊断数据”。只有企业版、教育版和服务器版支持该级别；在专业版上，此值相当于“必需的诊断数据” [1][2]。该策略还会锁定“设置”中的诊断数据开关 [2]。连接的用户体验和遥测服务 (DiagTrack) 将被设为“禁用”，并在下次重启后停止运行。兼容性评估程序、CEIP、Autochk 代理和磁盘诊断任务也会被禁用；你的系统版本上不存在的任务将被跳过。

## 为什么可能有帮助
这些任务和服务会在 Windows 选择的时间运行，例如清点已安装的程序以检查升级兼容性 [1]。禁用它们可以消除这些后台工作并减少发送的数据量。

## 依据
没有已发布的测量结果显示其对帧率有影响。其益处在于保护隐私和减少后台任务，而非提升速度。

## 权衡与风险
Windows 预览体验版本要求启用可选诊断数据，因此该优化项在预览体验成员电脑上会被阻止 [3]。当该策略生效时，“设置”中的诊断数据页面会显示由你的组织管理。疑难解答和反馈中心获取的信息也会减少。

## 何时不应使用
请勿在 Windows 预览体验版本上使用，也不要在管理员依赖 Windows 更新报告的电脑上使用。

## 来源
1. https://learn.microsoft.com/en-us/windows/privacy/configure-windows-diagnostic-data-in-your-organization
2. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-system#allowtelemetry
3. https://learn.microsoft.com/en-us/windows-insider/data-settings
