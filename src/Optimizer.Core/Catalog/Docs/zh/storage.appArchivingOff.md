# 禁止自动归档未使用的应用

## 摘要
Windows 不再归档你很少使用的 Microsoft Store 应用，它们会保持完整安装状态。适用于专业版、企业版和教育版。

## 工作原理
默认情况下，Windows 会定期检查不常使用的应用并将其归档，你也可以自行更改该设置 [1]。将 `AllowAutomaticAppArchiving = 0` 设为明确禁止：Windows 将不会归档任何应用 [1]。

## 为什么可能有帮助
很少使用的 Store 应用和游戏将随时保持可启动状态，即使没有网络连接也可以打开。

## 依据
这是 Microsoft 官方记录的 Windows 策略 [1]。对帧率或延迟没有影响。

## 权衡与风险
未使用的应用会继续占用磁盘空间。

## 何时不应使用
可用磁盘空间较少、需要依靠归档释放空间的电脑。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-applicationmanagement
