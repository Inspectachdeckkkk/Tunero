# 关闭位置访问权限

## 摘要
通过策略“关闭位置”为整台电脑关闭位置服务。随后“设置”中的开关会显示为已关闭且处于锁定状态。适用于专业版、企业版和教育版。

## 工作原理
本应用会设置 Microsoft 策略“关闭位置”（DisableLocation = 1），Microsoft 指定该策略用于关闭设备上的位置功能 [2][4]。之后 Windows 和应用将无法获取设备位置 [1]。在“设置 > 隐私和安全性 > 位置”中，“位置服务”及所有应用权限均显示为关闭，且在策略生效期间无法更改。在 Windows 11 26H2 上的测试显示，应用后立即生效，撤销后“位置服务”可重新开启。写入“设置”所存储的许可值在 Windows 11 26H2 上已不再有效：Windows 将该开关保存在其自有的存储位置中并会忽略该值。由于测试是在专业版上进行的，因此排除了家庭版。

## 为什么可能有帮助
后台不会进行位置查询。对性能没有影响。

## 依据
隐私设置；对帧率没有影响。

## 权衡与风险
应用、自动时区和“查找我的设备”将无法获取设备位置 [1]。部分功能（例如任务栏上的天气）仍可能使用你的 IP 地址，紧急呼叫也仍会共享你的位置 [1]。本应用自身的 Wi-Fi 频段检查之后会显示为“未知”：Windows 仅向允许使用位置信息的应用提供 Wi-Fi 详细信息 [3]。

## 何时不应使用
如果你使用的应用或功能需要位置信息，请保持开启。

## 来源
1. https://support.microsoft.com/en-us/windows/windows-location-service-and-privacy-3a8eee0a-5b0b-dc07-eede-2a5ca1c49088
2. https://learn.microsoft.com/en-us/windows/privacy/manage-connections-from-windows-operating-system-components-to-microsoft-services
3. https://learn.microsoft.com/en-us/windows/win32/nativewifi/wi-fi-access-location-changes
4. https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-admx-sensors
