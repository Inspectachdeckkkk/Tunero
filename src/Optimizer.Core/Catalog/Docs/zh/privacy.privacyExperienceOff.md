# 登录时不显示隐私设置页面

## 摘要
Windows 在登录时（例如功能更新后）不再显示隐私设置页面。

## 工作原理
策略 DisablePrivacyExperience = 1 可阻止在用户登录时启动隐私设置体验页面 [1]。

## 为什么可能有帮助
功能更新后不会再次弹出隐私页面打断你，避免因快速点击跳过而意外重新开启某些选项。

## 依据
Microsoft 官方文档记录的 Windows 策略 [1]。属于隐私设置，对帧率或延迟没有影响。

## 权衡与风险
你需要自行前往“设置 > 隐私和安全性”查看隐私选项。

## 何时不应使用
如果你希望 Windows 在更新后询问你关于隐私选项的设置。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-privacy
