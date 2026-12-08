# NVIDIA 纹理过滤：高性能

## 摘要
将纹理过滤质量设为“高性能”。NVIDIA 未提供帧率提升的具体数值，我们也未找到实测数据。存在争议。

## 工作原理
“纹理过滤 - 质量”设置控制驱动程序的纹理采样优化；GeForce 产品的默认值为“质量”[1]。“高性能”允许最激进的优化 [1]。本应用将 NVIDIA 设置头文件中的对应值写入全局配置方案 [2]。

## 为什么可能有帮助
在较老旧或性能很弱的显卡上，采用开销更低的纹理过滤可以节省少量 GPU 时间。

## 依据
NVIDIA 将“高性能”描述为可提供最高帧率的选项，但未给出具体数值 [1]。我们在当前显卡上未找到任何公开发表的帧率提升实测数据。因此影响评分为 0。

## 权衡与风险
纹理画质可能会变差，例如远处的纹理清晰度下降。

## 何时不应使用
在任何当前显卡上，只要画质比未经过实测证实的提升更重要，就不应使用。

## 来源
1. https://www.nvidia.com/content/Control-Panel-Help/vLatest/en-us/mergedProjects/nv3d/Manage_3D_Settings_(reference).htm
2. https://github.com/NVIDIA/nvapi/blob/main/NvApiDriverSettings.h
