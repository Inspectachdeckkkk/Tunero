# Google Chrome：使用 AI 功能但不用于改进 Google 模型

## 摘要
保留 Chrome 的生成式 AI 功能，但默认不允许 Google 使用你的提示词、输入和输出来改进其 AI 模型。

## 工作原理
GenAiDefaultSettings 用于为所涵盖的生成式 AI 功能设定默认行为 [1]。设为 0（通常的默认值）时，Google 可能会使用提示词、输入、输出和反馈等相关数据来改进其模型，且相关内容可能会经过人工审阅 [1]。本应用将其设为 1：功能保留，但不用于上述用途 [1]。即使在未加入域的电脑上，Chrome 也会从 HKLM\SOFTWARE\Policies\Google\Chrome 读取该策略 [2]。

## 为什么可能有帮助
你可以继续使用这些功能，同时减少用于模型训练的数据共享。此项既不会改变帧率，也不会改变延迟。

## 依据
这是 Chrome 官方文档记录的策略 [1]。它设定的是默认行为：如果你自己单独设置了某项功能的策略，则该功能策略优先 [1]。

## 权衡与风险
由于这些设置是通过策略生效的，Chrome 会显示“由您的组织管理”，且对应的设置项会被锁定。“撤销”会移除这些策略。

## 何时不应使用
如果你想彻底关闭 AI 功能，请改用另一个 Chrome AI 选项。

## 来源
1. https://chromeenterprise.google/policies/#GenAiDefaultSettings
2. https://support.google.com/chrome/a/answer/9131254?hl=en
