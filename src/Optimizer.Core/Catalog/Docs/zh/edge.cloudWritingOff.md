# Microsoft Edge：关闭云端文本预测与拼写检查

## 摘要
网页表单中的文本不再发送至 Microsoft 服务进行预测和增强型拼写检查；本地拼写检查保持保留。在登录了个人 Microsoft 账户的配置文件中，Edge 会忽略此设置。

## 工作原理
将 TextPredictionEnabled 设为关闭会停止 Microsoft Turing 服务为长文本字段生成预测 [1]。将 MicrosoftEditorProofingEnabled 设为关闭会将拼写检查交由本地引擎处理，而非 Microsoft Editor 服务 [2]。自 Edge 116 起，Microsoft 将这些策略列为不适用于已登录个人 Microsoft 账户的配置文件 [3]：在此类配置文件中，即使本应用显示更改已应用，Edge 仍会保留你自己的设置。

## 为什么可能有帮助
你在网页表单中输入的内容会保留在本地电脑上。这是一项隐私或使用体验设置，既不改变帧率，也不改变延迟。

## 依据
有文档记录的 Edge 策略 [1][2]。Microsoft 指出，本地拼写检查提供的结果可能不够详细 [2]。

## 权衡与风险
没有词语预测功能，拼写建议也更基础。由于这些属于策略设置，Edge 会在菜单和设置中显示“由你的组织管理”，且 Edge 设置中的对应开关会被锁定。“撤销”可移除这些策略。

## 何时不应使用
如果你依赖 Edge 的文本预测或语法建议功能。

## 来源
1. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies/textpredictionenabled
2. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies/microsofteditorproofingenabled
3. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies
