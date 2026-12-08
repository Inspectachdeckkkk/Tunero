# Brave：关闭 Rewards、Wallet 和 VPN

## 摘要
从浏览器中移除带有广告的 Brave Rewards、内置加密货币钱包与 Web3 功能，以及付费的 Brave VPN。

## 工作原理
位于 HKLM\SOFTWARE\Policies\BraveSoftware\Brave 下的三项 Brave 策略 [1]：BraveRewardsDisabled 会隐藏 Rewards，从而不再显示 Brave 广告且不再赚取代币；BraveWalletDisabled 会移除钱包、Web3 和去中心化 DNS 功能；BraveVPNDisabled 会移除 VPN 按钮及订阅推广 [1]。

## 为什么可能有帮助
获得一个没有加密货币和订阅推广的浏览器。此项既不会改变帧率，也不会改变延迟。

## 依据
这些均为 Brave 官方文档记录的策略 [1]。

## 权衡与风险
如果你需要使用钱包、Rewards 或 VPN，它们在 Brave 中将无法使用。由于这是通过策略实现的，Brave 菜单中会显示“由您的组织管理”，且 brave://policy 页面会列出这些策略。“撤销”会移除这些策略。

## 何时不应使用
如果你需要使用 Brave Rewards、钱包或 Brave VPN。

## 来源
1. https://support.brave.app/hc/en-us/articles/360039248271-Group-Policy
