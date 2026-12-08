# 缩短鼠标悬停响应时间

## 摘要
等待指针悬停触发响应的程序（如工具提示、预览）将在 200 ms 后作出反应，而非 Windows 默认的 400 ms。立即生效，无需注销。

## 工作原理
程序可以请求 Windows 在指针于同一位置停留达到系统悬停时间时发出通知（使用带 HOVER_DEFAULT 的 TrackMouseEvent）[1]。本应用通过公开的 SystemParametersInfo 函数（SPI_SETMOUSEHOVERTIME）将该时间设置为 200 ms，并让 Windows 将其保存到你的配置文件中 [1]。撤销时会恢复你之前的数值。

## 为什么可能有帮助
在使用系统悬停时间的程序中，工具提示和悬停效果会更快出现。

## 依据
对性能没有影响，并且只有使用系统悬停时间的程序才会受此影响 [1]；许多程序会自行绘制工具提示并使用各自的延迟时间。

## 权衡与风险
当你只是将鼠标指针划过窗口时，工具提示和悬停效果也可能会弹出。

## 何时不应使用
如果你已经觉得工具提示经常碍事。

## 来源
1. https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-systemparametersinfow
