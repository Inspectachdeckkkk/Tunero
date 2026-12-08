# Microsoft Edge：禁止浏览器登录

## 摘要
Edge 不再登录 Microsoft 账户，既不会使用你的 Windows 账户自动登录，也无法手动登录。收藏夹和密码的同步功能将停止。

## 工作原理
将 BrowserSignin 设为 0 会禁用浏览器登录，因此同步和单点登录等账户服务均不可用 [1]。将 ImplicitSignInEnabled 设为关闭会阻止 Edge 根据你的 Windows 登录方式自动登录 [2]。两项设置均在重启 Edge 后对所有配置文件生效 [1][2]。

## 为什么可能有帮助
即使 Windows 使用了 Microsoft 账户，Edge 仍可保持为不绑定 Microsoft 账户的本地浏览器。

## 依据
基于 Microsoft Edge 官方文档化的策略 [1][2]。这属于隐私或使用偏好设置，不会改变帧率或延迟。

## 权衡与风险
收藏夹、密码、历史记录和打开的标签页将不再在你的设备间同步，且使用 Edge 登录实现单点登录的网站会要求你自行登录。由于这些属于策略设置，Edge 会在菜单和设置中显示“由你的组织管理”，且 Edge 设置中的对应开关会被锁定。“撤销”可移除这些策略。

## 何时不应使用
如果你需要在设备间同步 Edge 数据，或在 Edge 中使用工作账户。

## 来源
1. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies/browsersignin
2. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies/implicitsigninenabled
