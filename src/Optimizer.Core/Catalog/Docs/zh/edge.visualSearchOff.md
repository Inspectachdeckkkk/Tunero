# Microsoft Edge：关闭图片视觉搜索

## 摘要
从图片悬停提示、右键菜单和侧边栏中移除视觉搜索。在已登录个人 Microsoft 账户的配置文件中，Edge 会忽略此策略。

## 工作原理
视觉搜索可让你探索图片中物体的相关内容 [1]。将策略 VisualSearchEnabled 设为关闭后，图片悬停时、右键菜单中以及侧边栏搜索中将不再提供该功能 [1]。网页捕获中的视觉搜索拥有独立的策略 [1]。自 Edge 116 起，Microsoft 将此策略列为不适用于已登录个人 Microsoft 账户的配置文件 [2]：在这类配置文件中，即使本应用显示更改已生效，Edge 仍会保留你自己的设置。

## 为什么可能有帮助
浏览网页时图片上方不会出现搜索按钮，也不会因误点击而将图片发送出去进行视觉搜索。这属于隐私或使用偏好设置，不会改变帧率或延迟。

## 依据
基于 Microsoft Edge 官方文档化的策略 [1]。

## 权衡与风险
你无法直接在 Edge 中通过网页搜索图片。由于这是策略设置，Edge 会在菜单和设置中显示“由你的组织管理”，且 Edge 设置中的对应开关会被锁定。“撤销”可移除此策略。

## 何时不应使用
如果你会使用图片的视觉搜索功能。

## 来源
1. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies/visualsearchenabled
2. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies
