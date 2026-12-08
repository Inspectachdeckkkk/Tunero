# Microsoft Edge：关闭生成式 AI 功能

## 摘要
关闭 AI 历史记录搜索、面向网站的内置 AI 接口和 AI 主题，并阻止 Edge 下载其本地 AI 模型；已下载的模型会被删除。

## 工作原理
将 EdgeHistoryAISearchEnabled 设为关闭会将历史记录搜索限制为精确匹配 [1]。将 BuiltInAIAPIsEnabled 设为关闭会阻止网站调用 LanguageModel、Summarization、Writer 和 Rewriter API [2]。将 AIGenThemesEnabled 设为关闭会禁用通过 DALL-E 生成的主题 [3]。将 GenAILocalFoundationalModelSettings 设为 1 会停止下载基础 AI 模型并删除已下载的模型 [4]。模型策略同样适用于已登录 Microsoft 账户的配置文件；自 Edge 116 起，Microsoft 将其余三项列为不适用于此类配置文件 [5]，因此 Edge 在这些配置文件中会保留你自己的设置。

## 为什么可能有帮助
网站无法在你的电脑上运行 Edge 的内置 AI，本地模型也不再占用磁盘空间。

## 依据
有文档记录的 Edge 策略 [1][2][3][4]。Microsoft 未说明本地模型的大小；此设置既不改变帧率，也不改变延迟。

## 权衡与风险
历史记录搜索仅能查找精确匹配的词语，使用内置 AI 接口的网站会收到错误。由于这些属于策略设置，Edge 会在菜单和设置中显示“由你的组织管理”，且 Edge 设置中的对应开关会被锁定。“撤销”可移除这些策略。

## 何时不应使用
如果你使用 AI 历史记录搜索或基于 Edge AI 接口构建的网站。

## 来源
1. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies/edgehistoryaisearchenabled
2. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies/builtinaiapisenabled
3. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies/aigenthemesenabled
4. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies/genailocalfoundationalmodelsettings
5. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies
