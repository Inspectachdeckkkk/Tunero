# 关闭联机语音识别

## 摘要
关闭 Microsoft 的联机语音识别。需要该服务的功能（例如部分语言的听写功能）将停止工作。

## 工作原理
将“允许用户启用联机语音识别服务”（Allow users to enable online speech recognition services）策略设为关闭 [1]。

## 为什么可能有帮助
离开此电脑的数据更少。对性能没有可测量的影响。

## 依据
属于隐私设置；不会改变帧率或延迟。

## 权衡与风险
使用 Microsoft 联机语音服务的应用将无法再使用听写功能。

## 何时不应使用
如果你需要使用语音输入。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-privacy
