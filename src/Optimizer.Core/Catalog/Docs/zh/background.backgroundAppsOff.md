# 关闭后台应用

## 摘要
阻止 Microsoft Store 应用在后台运行。传统桌面程序不受影响。对游戏的影响存在争议，通常为零。

## 工作原理
策略“允许 Windows 应用在后台运行”会针对所有 Store 应用设为“强制拒绝”[2]。否则，Windows 11 会在“设置 > 应用 > 安装的应用 > 高级选项”中按单个应用管理此权限 [1]。

## 为什么可能有帮助
减少在后台唤醒的 Store 应用数量。

## 依据
Steam、Discord 和游戏启动器等传统桌面程序不受影响 [1]。没有已发布的测试数据显示这能提升帧率。

## 权衡与风险
正如 Microsoft 所提醒的，通讯类应用可能会停止显示通知和在后台同步 [2]。设置此策略期间，“设置”中针对单个应用的后台权限选项将被锁定。

## 何时不应使用
如果你依赖来自 Store 应用（例如 Phone Link）的通知，请保留后台应用运行。

## 来源
1. https://support.microsoft.com/en-us/windows/windows-background-apps-and-your-privacy-83f2de44-d2d9-2b29-4649-2afe0913360a
2. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-privacy
