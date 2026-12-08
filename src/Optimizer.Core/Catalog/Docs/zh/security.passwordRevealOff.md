# 隐藏密码显示按钮

## 摘要
移除 Windows 密码输入框中用于显示已输入密码的“眼睛”按钮。适用于专业版、企业版和教育版。

## 工作原理
启用 DisablePasswordReveal = 1 策略后，用户在密码输入框中输入密码时，将不再显示密码显示按钮 [1]。

## 为什么可能有帮助
靠近你电脑的人无法点击查看已输入但尚未提交的密码。

## 依据
一项有微软文档记录的 Windows 策略 [1]。对帧率或延迟没有影响。

## 权衡与风险
在提交较长密码之前，你无法直接核对输入内容。

## 何时不应使用
如果你经常需要使用“眼睛”按钮来核对输入的密码。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-credentialsui
