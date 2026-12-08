# 关闭墨迹书写和键入个性化

## 摘要
阻止 Windows 从你的键入和手写内容中学习并将这些数据发送给 Microsoft。同时会删除目前已建立的词典；“撤销”不会将其恢复。

## 工作原理
策略“关闭自动学习”会阻止 Windows 为你的个人词典收集键入的文本和手写内容，并删除已存储的数据 [3]。策略“改进墨迹书写和键入识别”也会被关闭，因此墨迹书写和键入数据将不再发送给 Microsoft [1][2]。针对你的账户，本应用会写入当你在“设置 > 隐私和安全性 > 墨迹书写和键入个性化”中关闭“自定义墨迹书写和键入词典”时“设置”所写入的值：Microsoft 文档中记录的 RestrictImplicitInkCollection 和 RestrictImplicitTextCollection [2]，以及 HarvestContacts 和 AcceptedPrivacyPolicy。如果没有这些每用户值，“设置”中的开关会保持开启状态，因为“设置”读取的是 AcceptedPrivacyPolicy 而不是组策略。本应用同时还会关闭键入见解。Microsoft 并未在文档中说明 HarvestContacts、AcceptedPrivacyPolicy 以及键入见解的值；独立教程展示了第一项和最后一项 [4][5][6][7]，且在 Windows 11 26H2 的测试中，“设置”在应用后显示开关已关闭，在撤销后重新开启。

## 为什么可能有帮助
离开此电脑的数据更少。对性能没有可衡量的影响。

## 依据
隐私设置；不会改变帧率或延迟。

## 权衡与风险
文本建议和手写识别从你的使用习惯中学习到的内容会减少，且 Windows 目前已建立的个人词典会被删除 [3]。“撤销”会重新开启学习功能，但无法恢复已被删除的词典。

## 何时不应使用
如果你依赖触控笔手写输入。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-textinput
2. https://learn.microsoft.com/en-us/windows/privacy/manage-connections-from-windows-operating-system-components-to-microsoft-services
3. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-admx-globalization
4. https://www.elevenforum.com/t/enable-or-disable-custom-inking-and-typing-dictionary-in-windows-11.5564/
5. https://geekrewind.com/how-to-turn-on-or-off-custom-inking-and-typing-dictionary-in-windows-11/
6. https://www.elevenforum.com/t/enable-or-disable-typing-insights-in-windows-11.7946/
7. https://winaero.com/enable-disable-typing-insights-windows-10/
