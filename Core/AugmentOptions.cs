namespace DataApp.Core;

public enum YoloTaskType
{
    Auto,
    Detection,
    Segmentation
}

public enum OutImageFormat
{
    Original,
    Jpg,
    Png
}

/// <summary>增生参数（界面勾选项与导出设置的统一模型）</summary>
public class AugmentOptions
{
    // ---------- 几何增强 ----------
    public bool Rotate { get; set; }
    public float RotateMaxDeg { get; set; } = 15f;
    public bool FlipHorizontal { get; set; }
    public bool FlipVertical { get; set; }
    public bool Scale { get; set; }
    public float ScaleMax { get; set; } = 0.15f;
    public bool Translate { get; set; }
    public float TranslateMax { get; set; } = 0.10f;

    // ---------- 色彩增强 ----------
    public bool Brightness { get; set; }
    public float BrightnessMax { get; set; } = 0.25f;
    public bool Contrast { get; set; }
    public float ContrastMax { get; set; } = 0.25f;
    public bool Saturation { get; set; }
    public float SaturationMax { get; set; } = 0.30f;
    public bool Hue { get; set; }
    public float HueMaxDeg { get; set; } = 15f;
    public bool Grayscale { get; set; }

    // ---------- 像素级增强 ----------
    public bool Noise { get; set; }
    public int NoiseMax { get; set; } = 20;
    public bool Blur { get; set; }
    public int BlurMaxRadius { get; set; } = 2;

    // ---------- 导出 ----------
    public int Copies { get; set; } = 10;
    public bool KeepOriginals { get; set; } = true;
    public YoloTaskType TaskType { get; set; } = YoloTaskType.Auto;
    public OutImageFormat Format { get; set; } = OutImageFormat.Original;
    public double TrainRatio { get; set; } = 0.8;
    public int? Seed { get; set; }

    public bool AnyAugment =>
        Rotate || FlipHorizontal || FlipVertical || Scale || Translate ||
        Brightness || Contrast || Saturation || Hue || Grayscale || Noise || Blur;

    public AugmentOptions Clone() => (AugmentOptions)MemberwiseClone();

    /// <summary>生成报告用的一行摘要</summary>
    public string Describe(YoloTaskType resolvedTask)
    {
        var parts = new List<string>();
        if (Rotate) parts.Add($"旋转±{RotateMaxDeg:0.#}°");
        if (FlipHorizontal) parts.Add("水平翻转");
        if (FlipVertical) parts.Add("垂直翻转");
        if (Scale) parts.Add($"缩放±{ScaleMax * 100:0.#}%");
        if (Translate) parts.Add($"平移±{TranslateMax * 100:0.#}%");
        if (Brightness) parts.Add($"亮度±{BrightnessMax * 100:0.#}%");
        if (Contrast) parts.Add($"对比度±{ContrastMax * 100:0.#}%");
        if (Saturation) parts.Add($"饱和度±{SaturationMax * 100:0.#}%");
        if (Hue) parts.Add($"色相±{HueMaxDeg:0.#}°");
        if (Grayscale) parts.Add("灰度化");
        if (Noise) parts.Add($"噪声σ≤{NoiseMax}");
        if (Blur) parts.Add($"模糊≤{BlurMaxRadius}px");

        string task = resolvedTask switch
        {
            YoloTaskType.Segmentation => "实例分割",
            _ => "目标检测"
        };
        string fmt = Format switch
        {
            OutImageFormat.Jpg => "JPG",
            OutImageFormat.Png => "PNG",
            _ => "保持原格式"
        };
        return $"任务类型={task}；增强方式={(parts.Count == 0 ? "（未勾选，仅复制）" : string.Join(" + ", parts))}；"
             + $"每张原图增生 {Copies} 张；保留原图={(KeepOriginals ? "是" : "否")}；"
             + $"训练/验证={TrainRatio * 100:0.#}%/{100 - TrainRatio * 100:0.#}%；图片格式={fmt}";
    }
}
