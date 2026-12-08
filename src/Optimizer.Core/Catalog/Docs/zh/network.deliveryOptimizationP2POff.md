# 关闭传递优化点对点共享

## 摘要
停止 Windows 与其他电脑共享更新数据，使更新仅从 Microsoft 服务器下载。默认情况下，Windows 仅在你的局域网内共享。

## 工作原理
传递优化可以从其他电脑下载 Windows 和应用商店更新，也可以将更新上传给其他电脑。默认模式仅与局域网内的电脑共享 [1]。设置策略 DODownloadMode = 0 会关闭点对点共享，仅保留来自 Microsoft 的普通 HTTP 下载 [1][2]。由于这是一项策略值，Windows 设置页面会提示“某些设置由你的组织来管理”。

## 为什么可能有帮助
停止在后台向其他电脑上传数据。对于联机游戏来说，这主要在你曾允许向互联网上的电脑上传更新，或者家里的其他电脑正通过较慢的 Wi-Fi 从你的电脑下载更新时才有影响。

## 依据
在默认模式下，上传仅限于局域网内部，不会占用你的互联网上行带宽 [1]。只有当你主动开启了对应选项时，才会向互联网上的电脑上传，且默认每月上限为 20 GB [1]。

## 权衡与风险
家庭网络中的多台电脑需要各自单独下载更新。

## 何时不应使用
在网速较快的连接下，或者如果你希望在局域网内使用点对点共享，则无需关闭。

## 来源
1. https://learn.microsoft.com/en-us/windows/deployment/do/waas-delivery-optimization-reference
2. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-deliveryoptimization
