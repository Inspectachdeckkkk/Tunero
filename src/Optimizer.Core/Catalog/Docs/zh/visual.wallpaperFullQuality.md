# 桌面壁纸不进行 JPEG 重压缩

## 摘要
Windows 会以完整画质保留 JPEG 壁纸，而不是将其重压缩至 85 %。需要重新登录并重新设置壁纸。此为 Microsoft 未公开记录的值，经过实测有效。

## 工作原理
当你将 JPEG 图像设为壁纸时，Windows 会以 85 % 的画质保存一份重压缩副本 [1]。在 Control Panel\Desktop 下设置 JPEGImportQuality = 100 可保留完整画质 [1]。该设置会在重新登录后对你下一次设置的壁纸生效 [1]。Windows 已经转换过的现有壁纸在重新设置新图像前会保持原样。Microsoft 未公开记录此值。

## 为什么可能有帮助
壁纸更清晰，没有 JPEG 压缩伪影，在大尺寸或高分辨率屏幕上尤为明显。

## 依据
在 Windows 11 内部版本 26300 的虚拟机测试中，重新登录后设置的 JPEG 壁纸以 100 画质保存；未设置该值时，新设置的壁纸保存画质约为 85。对帧率或延迟没有影响。

## 权衡与风险
保存的壁纸副本文件体积会变大。PNG 壁纸不受影响 [1]。

## 何时不应使用
如果你不使用 JPEG 格式的壁纸。

## 来源
1. https://winaero.com/how-to-disable-wallpaper-jpeg-quality-reduction-in-windows-10
