# Microsoft Edge：关闭首次设置和默认浏览器提示

## 摘要
跳过 Edge 首次运行页面、每次启动时提示从其他浏览器导入数据，以及将 Edge 和 Bing 设为默认项的提示。

## 工作原理
包含三项 Edge 策略：HideFirstRunExperience 用于隐藏首次运行体验和启动画面 [1]；将 ImportOnEachLaunch 设为关闭可停止在每次启动 Edge 时提示从默认浏览器导入数据 [2]；将 DefaultBrowserSettingsCampaignEnabled 设为关闭可停止提示将 Edge 设为默认浏览器并将 Bing 设为默认搜索引擎 [3]。这三项策略均同样适用于已登录 Microsoft 账户的配置文件 [1][2][3]。

## 为什么可能有帮助
在刚安装完 Windows 或 Edge 更新后打开 Edge 时减少打扰。

## 依据
有文档记录的 Edge 策略 [1][2][3]。这属于隐私或使用体验设置，既不会改变帧率，也不会影响延迟。前两项会在重启 Edge 后生效 [1][2]。

## 权衡与风险
Edge 不再引导你完成初始设置；你需要自行在 Edge 设置中选择登录、同步和导入数据。由于这些是策略，Edge 会在菜单和设置中提示“由你的组织管理”，且 Edge 设置中的对应开关会被锁定。点击“撤销”即可移除这些策略。

## 何时不应使用
如果你需要使用 Edge 的设置向导，例如从其他浏览器导入收藏夹。

## 来源
1. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies/hidefirstrunexperience
2. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies/importoneachlaunch
3. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies/defaultbrowsersettingscampaignenabled
