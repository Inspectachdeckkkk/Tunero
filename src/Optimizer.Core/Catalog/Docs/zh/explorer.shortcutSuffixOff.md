# 新建快捷方式名称不带“- Shortcut”

## 摘要
新建的快捷方式会直接命名为 `"Game.lnk"`，而不是 `"Game - Shortcut.lnk"`。Microsoft 未公开记录该数值；已在虚拟机测试中确认。

## 工作原理
创建快捷方式时，Windows 会按模板为其命名，默认为 `"%s - Shortcut.lnk"`，其中 `%s` 为目标名称 [1]。`HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\NamingTemplates` 下的值 `ShortcutNameTemplate` 可替换该模板；本应用将其设为 `"%s.lnk"` [1]。Microsoft 未公开记录此数值。在 Windows 11 虚拟机中的测试已确认该效果：通过外壳的“创建快捷方式”功能，设置该值后生成的是 `"Doc.lnk"`，未设置时生成的是 `"Doc - Shortcut.lnk"`。该更改对之后新建的快捷方式立即生效，无需注销 [1]。

## 为什么可能有帮助
放到桌面或文件夹中的快捷方式会直接拥有简洁的名称，无需逐个重命名。

## 依据
对性能没有影响；仅改变新建快捷方式的名称。现有快捷方式会保留原有名称。

## 权衡与风险
新建的快捷方式不再通过名称标明自己是快捷方式（图标上的箭头仍会显示）。部分用户反馈某些更新可能会忽略该值 [1]；无论如何，“撤销”都会将其移除。

## 何时不应使用
如果你希望在名称中看到快捷方式字样。

## 来源
1. https://winaero.com/disable-the-shortcut-text-addition-for-shortcuts-in-windows-11
