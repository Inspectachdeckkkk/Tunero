# 关闭 OneDrive 文件同步

## 摘要
在不卸载 OneDrive 的情况下停止其同步。仅联机可用的文件将无法再打开，且备份到 OneDrive 的“桌面”或“文档”文件夹也将不再备份。适用于专业版、企业版和教育版。

## 工作原理
策略“阻止使用 OneDrive 进行文件存储”（DisableFileSyncNGSC = 1）启用后，用户无法从 OneDrive 应用和文件选取器访问 OneDrive，Store 应用无法访问它，OneDrive 会从文件资源管理器导航窗格中消失，文件不再保持同步，相机胶卷上传也会停止 [1]。

## 为什么可能有帮助
后台不再产生同步流量或 OneDrive 进程（在游戏期间也是如此），同时仍保留 OneDrive 已安装状态以便日后使用。

## 依据
已记录的 Windows 策略 [1]。能节省多少资源取决于你原本同步的数据量。

## 权衡与风险
仅保存在云端的文件将无法从此电脑打开，所做的更改也不会同步。如果 OneDrive 原本备份了你的“桌面”、“文档”或“图片”文件夹，这些文件夹会继续留在 OneDrive 文件夹中：其中新增的文件不再备份，且其中的仅联机可用文件无法打开。此设置适用于这台电脑上的所有账户。“撤销”会重新开启同步。若要彻底移除 OneDrive，请改用“移除应用”页面。

## 何时不应使用
如果你使用 OneDrive，或你所需的文件为仅联机可用状态。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-system
