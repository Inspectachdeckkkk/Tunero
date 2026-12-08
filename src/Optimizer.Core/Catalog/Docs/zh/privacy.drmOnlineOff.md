# Windows Media DRM：禁止联网

## 摘要
旧版 Windows Media 数字版权管理 (DRM) 将无法再联网获取许可证和安全升级。流媒体服务和游戏不受影响。

## 工作原理
策略 DisableOnline = 1 可防止 Windows Media DRM 访问互联网或内部网以获取许可证和安全升级 [1]。

## 为什么可能有帮助
减少一个会自行联网的组件。仅对受 DRM 保护的旧版 Windows Media 文件有影响。

## 依据
一项有文档记录的 Windows 策略 [1]。属于隐私设置，对帧率或延迟没有影响。

## 权衡与风险
需要新许可证的受保护 WMA 和 WMV 文件将无法播放。

## 何时不应使用
如果你需要播放受保护的旧版 Windows Media 文件。

## 来源
1. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-admx-windowsmediadrm
