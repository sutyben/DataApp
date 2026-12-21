# DataApp —— YOLO 数据集增生与扩充工具

一个 .NET 8 WinForms 桌面小工具：把样本量少的 YOLO 数据集（目标检测 / 实例分割）批量做图像增生，**图片和标注同步变换**，并导出成可直接训练的 YOLO 目录结构（含 `data.yaml`）。

## 功能一览

| 模块 | 说明 |
|---|---|
| 数据源 | 选择原始数据集文件夹（递归扫描子目录），自动配对 YOLO `.txt` 与 LabelMe / X-AnyLabeling `.json` 标注；可手动指定类别文件，也可自动查找 `classes.txt` / `class.txt` / `names.txt` / `data.yaml` |
| 增强方式（逐项勾选，每项带随机幅度上限） | 旋转（扩边不变形）、水平翻转、垂直翻转、缩放、平移、亮度、对比度、饱和度、色相、灰度化、高斯噪声、高斯模糊 |
| 增生数量 | 按样本量自动给建议值（≤20 张→20，≤50→15，≤100→10，≤300→6，≤800→4，≤2000→2，更多→1），一键套用；可勾选「保留原图」 |
| 任务类型 | 自动识别 / 目标检测（矩形框）/ 实例分割（多边形）；两者可互转（多边形→外接框、框→4 点多边形） |
| 导出 | 选择导出文件夹、训练/验证比例（默认 80/20）、图片格式（保持原格式 / JPG / PNG） |
| 预览 | 导出前可「预览增强效果」：1 张原图（绿框=原标注）+ 8 张增强图（红框=变换后的标注），肉眼确认标注有没有跟着走 |
| 可复现 | 随机种子留空 = 每次随机；填数字 = 相同设置下结果完全一致 |

## 导出的目录结构

```
<导出文件夹>/
├── images/
│   ├── train/        训练集图片（原图 + 增强图）
│   └── val/          验证集图片
├── labels/
│   ├── train/        与图片同名的 YOLO 标注 txt
│   └── val/
├── data.yaml         可直接用于 ultralytics YOLO 训练
├── classes.txt       类别名列表（按行对应类别 ID）
└── 增生报告.txt       本次增生的统计、参数、警告
```

- 划分按**源图分组**：同一张原图及其所有增生图一定在同一个集合（train 或 val），不会泄题。
- 对同一导出目录重复运行会先清理 `images/train`、`images/val`、`labels/train`、`labels/val` 下的旧文件，避免图片与标注重名错配（界面会先弹确认）。
- 导出目录不能选在数据源目录内部。
- 增强后标注越界部分会被裁剪；可见面积不足 25% 的目标直接丢弃（报告中统计丢弃数量）。旋转扩边空白处填黑色。

## 标注规则说明

- 解码顺序：同目录同名 `.txt` → 同目录同名 `.json` → 同级 `labels` / `label` / `labels_txt` / `annotations` 目录（含 `images/train` ↔ `labels/train` 布局）。
- YOLO txt：5 列视为检测框，≥7 列（类别 + 偶数个坐标）视为分割多边形。
- LabelMe JSON：`polygon`、`rectangle`、`circle` 均支持；类别按出现顺序映射为 ID。
- 找不到标注文件的图片作为负样本（背景图）照常导出，标注为空 txt。

## 使用方法

1. 双击 `bin\Release\net8.0-windows\DataApp.exe`（需 .NET 8 桌面运行时），或用 Visual Studio 打开 `DataApp.sln` 运行。
2. 选择原始数据集文件夹 → 自动扫描并显示统计信息（图片数、标注数、识别出的任务类型、类别列表）。
3. 勾选需要的增强方式，设置幅度上限和增生数量（可点「套用建议值」）。
4. 选择导出文件夹，设置训练集比例与图片格式。
5. 可选：点「预览增强效果」检查标注同步。
6. 点「开始增生并导出」，完成后可在弹窗中直接打开输出目录。

## 从源码构建

```bash
# 需要 .NET 8 SDK（或更高版本 SDK）
dotnet build DataApp/DataApp.csproj -c Release
```

## 项目结构

```
DataApp/
├── DataApp.sln
├── DataApp.csproj
├── Program.cs
├── Form1.cs / Form1.Designer.cs          主界面
├── PreviewForm.cs / PreviewForm.Designer.cs   预览窗体
└── Core/
    ├── AugmentOptions.cs      增强参数模型
    ├── ImageAugmenter.cs      几何变换 + ColorMatrix 色彩增强 + 模糊/噪声
    ├── YoloAnnotation.cs      标注解析、写回、同步变换与多边形裁剪
    └── DatasetProcessor.cs    数据集扫描、类别名册、训练/验证划分、并行导出
```

## 注意事项

- 任意角度旋转时，检测任务的框会取旋转后的外接矩形（会略微变大，主流工具通行做法）；分割任务为多边形顶点精确同步。
- 导出的 `data.yaml` 中 `path` 为导出目录的绝对路径（Windows 反斜杠，如 `path: C:\datasets\my_yolo`），`train: images\train`、`val: images\val`、`test:` 留空，类别按 `names:` 块列写（`0: 类名`）。如果之后移动了导出目录，`path` 需同步改或重跑导出。
- 高斯模糊、高斯噪声、色相旋转等像素级操作为纯 CPU 实现，大批量时耗时与图片尺寸和数量成正比（默认按 CPU 核心数并行）。
