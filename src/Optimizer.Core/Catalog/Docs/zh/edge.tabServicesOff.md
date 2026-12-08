# Microsoft Edge：关闭标签页整理服务

## 摘要
Edge 不再将你标签页的网址和标题发送至其标签页整理服务，以用于建议标签页组和组名称。在已登录个人 Microsoft 账户的配置文件中，Edge 会忽略此策略。

## 工作原理
当你创建标签页组或使用某些“将类似标签页分组”功能时，Edge 会将网址、页面标题和现有分组发送至其标签页整理服务 [1]。将策略 TabServicesEnabled 设为关闭后，不会发送任何数据，这些建议功能也将不可用 [1]。自 Edge 116 起，Microsoft 将此策略列为不适用于已登录个人 Microsoft 账户的配置文件 [2]：在这类配置文件中，即使本应用显示更改已生效，Edge 仍会保留你自己的设置。

## 为什么可能有帮助
你打开的标签页数据会留在本地电脑上。这属于隐私或使用偏好设置，不会改变帧率或延迟。

## 依据
基于 Microsoft Edge 官方文档化的策略 [1]。

## 权衡与风险
不会提供自动组名称和“将类似标签页分组”建议。由于这是策略设置，Edge 会在菜单和设置中显示“由你的组织管理”，且 Edge 设置中的对应开关会被锁定。“撤销”可移除此策略。

## 何时不应使用
如果你习惯让 Edge 自动整理标签页分组。

## 来源
1. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies/tabservicesenabled
2. https://learn.microsoft.com/en-us/deployedge/microsoft-edge-policies
