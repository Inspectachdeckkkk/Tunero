# Google Chrome：关闭生成式 AI 功能

## 摘要
关闭由同一默认策略涵盖的 Google 生成式 AI 功能、Chrome 中的 Gemini 以及地址栏中的 AI 模式，并停止下载 Chrome 的本地 AI 模型。

## 工作原理
将 GenAiDefaultSettings 设为 2 会将“不允许”设为所涵盖生成式 AI 功能的默认行为；单独设置的某项功能策略优先 [1]。GeminiSettings 和 AIModeSettings 仅支持“允许”和“不允许”，因此本应用会将两者都设为“不允许”[2][3]。将 GenAILocalFoundationalModelSettings 设为 1 会停止下载本地 AI 模型，并删除已下载的模型 [4]。即使在未加入域的电脑上，Chrome 也会从 HKLM\SOFTWARE\Policies\Google\Chrome 读取这些策略 [5]。

## 为什么可能有帮助
Chrome 不会将任何页面内容或提示词发送到 Google 的 AI 服务，且本地模型不会占用磁盘空间。

## 依据
这些均为 Chrome 官方文档记录的策略 [1][2][3][4]。此项既不会改变帧率，也不会改变延迟。

## 权衡与风险
Gemini、AI 模式及其他所涵盖的 AI 功能将不再可用。由于这些设置是通过策略生效的，Chrome 会显示“由您的组织管理”，且对应的设置项会被锁定。“撤销”会移除这些策略。

## 何时不应使用
如果你在 Chrome 中使用 Gemini 或其他 AI 功能；另一个“不用于模型训练”的选项可以保留这些功能。

## 来源
1. https://chromeenterprise.google/policies/#GenAiDefaultSettings
2. https://chromeenterprise.google/policies/#GeminiSettings
3. https://chromeenterprise.google/policies/#AIModeSettings
4. https://chromeenterprise.google/policies/#GenAILocalFoundationalModelSettings
5. https://support.google.com/chrome/a/answer/9131254?hl=en
