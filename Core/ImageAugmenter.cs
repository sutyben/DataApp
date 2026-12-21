using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace DataApp.Core;

/// <summary>几何变换方案：把原图像素坐标映射到增强后的画布坐标（含扩边后的画布尺寸）</summary>
public class GeometryPlan
{
    public Matrix Matrix { get; } = new Matrix();
    public int Width { get; private set; }
    public int Height { get; private set; }
    public bool IsIdentity { get; private set; } = true;
    public double AngleDeg { get; private set; }

    public static GeometryPlan Build(int w, int h, AugmentOptions o, Random rnd)
    {
        var plan = new GeometryPlan { Width = w, Height = h };
        int cw = w, ch = h;

        // 1) 旋转（扩边，绕中心）
        if (o.Rotate && o.RotateMaxDeg > 0.01f)
        {
            double ang = (rnd.NextDouble() * 2 - 1) * o.RotateMaxDeg;
            if (Math.Abs(ang) > 0.05)
            {
                double rad = ang * Math.PI / 180.0;
                double cos = Math.Abs(Math.Cos(rad)), sin = Math.Abs(Math.Sin(rad));
                int nw = Math.Max(1, (int)Math.Round(w * cos + h * sin));
                int nh = Math.Max(1, (int)Math.Round(w * sin + h * cos));

                var m = new Matrix();
                m.RotateAt((float)ang, new PointF(w / 2f, h / 2f), MatrixOrder.Append);
                m.Translate((nw - w) / 2f, (nh - h) / 2f, MatrixOrder.Append);
                plan.Append(m);
                cw = nw;
                ch = nh;
                plan.Width = nw;
                plan.Height = nh;
                plan.AngleDeg = ang;
            }
        }

        // 2) 翻转
        if (o.FlipHorizontal)
            plan.Append(new Matrix(-1, 0, 0, 1, cw, 0));
        if (o.FlipVertical)
            plan.Append(new Matrix(1, 0, 0, -1, 0, ch));

        // 3) 缩放（绕画布中心，等比例）
        if (o.Scale && o.ScaleMax > 0.001f)
        {
            double s = 1 + (rnd.NextDouble() * 2 - 1) * o.ScaleMax;
            if (Math.Abs(s - 1) > 0.002)
            {
                var m = new Matrix();
                m.Translate(-cw / 2f, -ch / 2f, MatrixOrder.Append);
                m.Scale((float)s, (float)s, MatrixOrder.Append);
                m.Translate(cw / 2f, ch / 2f, MatrixOrder.Append);
                plan.Append(m);
            }
        }

        // 4) 平移
        if (o.Translate && o.TranslateMax > 0.001f)
        {
            float dx = (float)((rnd.NextDouble() * 2 - 1) * o.TranslateMax) * cw;
            float dy = (float)((rnd.NextDouble() * 2 - 1) * o.TranslateMax) * ch;
            if (Math.Abs(dx) > 0.05f || Math.Abs(dy) > 0.05f)
                plan.Append(new Matrix(1, 0, 0, 1, dx, dy));
        }

        return plan;
    }

    /// <summary>在当前矩阵后面追加一次变换：p' = p * Matrix * m</summary>
    private void Append(Matrix m)
    {
        Matrix.Multiply(m, MatrixOrder.Append);
        IsIdentity = false;
    }
}

public class AugmentResult : IDisposable
{
    public Bitmap Image { get; init; } = null!;
    public GeometryPlan Plan { get; init; } = null!;
    public string Summary { get; init; } = "";

    public void Dispose() => Image?.Dispose();
}

/// <summary>图像增强核心：几何(一次重采样) → 色彩(一次 ColorMatrix) → 模糊/噪声</summary>
public static class ImageAugmenter
{
    public static AugmentResult Apply(Bitmap src, AugmentOptions o, Random rnd)
    {
        var plan = GeometryPlan.Build(src.Width, src.Height, o, rnd);
        var report = new List<string>();

        // ---- 几何：一次重采样 ----
        Bitmap current = plan.IsIdentity ? Clone32(src) : Render(src, plan);

        if (o.Rotate && Math.Abs(plan.AngleDeg) > 0.05)
            report.Add($"旋转{plan.AngleDeg:+0.#;-0.#}°");
        if (o.FlipHorizontal) report.Add("水平翻转");
        if (o.FlipVertical) report.Add("垂直翻转");
        if (o.Scale && !plan.IsIdentity && o.ScaleMax > 0.001f) report.Add("缩放");
        if (o.Translate && !plan.IsIdentity && o.TranslateMax > 0.001f) report.Add("平移");

        // ---- 色彩：合成为单个 ColorMatrix ----
        if (ColorOps.TryBuild(o, rnd, out var cm, report))
        {
            var colored = ApplyColorMatrix(current, cm);
            current.Dispose();
            current = colored;
        }

        // ---- 模糊 ----
        if (o.Blur && o.BlurMaxRadius > 0)
        {
            int r = rnd.Next(1, o.BlurMaxRadius + 1);
            var blurred = BoxBlur(current, r);
            current.Dispose();
            current = blurred;
            report.Add($"模糊{r}px");
        }

        // ---- 高斯噪声 ----
        if (o.Noise && o.NoiseMax > 0)
        {
            var noisy = AddNoise(current, o.NoiseMax, rnd, out double sigma);
            current.Dispose();
            current = noisy;
            report.Add($"噪声σ{sigma:0.0}");
        }

        return new AugmentResult
        {
            Image = current,
            Plan = plan,
            Summary = report.Count == 0 ? "无增强" : string.Join(" + ", report)
        };
    }

    internal static Bitmap Clone32(Bitmap src)
    {
        var dst = new Bitmap(src.Width, src.Height, PixelFormat.Format32bppArgb);
        using var g = Graphics.FromImage(dst);
        g.CompositingMode = CompositingMode.SourceCopy;
        g.InterpolationMode = InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode = PixelOffsetMode.Half;
        g.DrawImage(src, new Rectangle(0, 0, src.Width, src.Height), 0, 0, src.Width, src.Height, GraphicsUnit.Pixel);
        return dst;
    }

    /// <summary>带变换与插值的一次性渲染</summary>
    private static Bitmap Render(Bitmap src, GeometryPlan plan)
    {
        var dst = new Bitmap(plan.Width, plan.Height, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(dst))
        {
            g.Clear(Color.Black);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.CompositingQuality = CompositingQuality.HighQuality;
            g.SmoothingMode = SmoothingMode.None;
            g.Transform = plan.Matrix;
            using var ia = new ImageAttributes();
            ia.SetWrapMode(WrapMode.TileFlipXY);
            g.DrawImage(src, new Rectangle(0, 0, src.Width, src.Height), 0, 0, src.Width, src.Height, GraphicsUnit.Pixel, ia);
        }
        return dst;
    }

    private static Bitmap ApplyColorMatrix(Bitmap src, ColorMatrix cm)
    {
        var dst = new Bitmap(src.Width, src.Height, PixelFormat.Format32bppArgb);
        using var g = Graphics.FromImage(dst);
        using var ia = new ImageAttributes();
        ia.SetColorMatrix(cm);
        g.DrawImage(src, new Rectangle(0, 0, src.Width, src.Height), 0, 0, src.Width, src.Height, GraphicsUnit.Pixel, ia);
        return dst;
    }

    private static Bitmap BoxBlur(Bitmap src, int radius)
    {
        if (radius < 1) return Clone32(src);
        int w = src.Width, h = src.Height;
        var rect = new Rectangle(0, 0, w, h);
        var data = src.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        int stride = data.Stride;
        byte[] s = new byte[stride * h];
        Marshal.Copy(data.Scan0, s, 0, s.Length);
        src.UnlockBits(data);

        var tmp = new byte[s.Length];
        var d = new byte[s.Length];

        // 横向
        for (int y = 0; y < h; y++)
        {
            int row = y * stride;
            for (int c = 0; c < 3; c++)
            {
                int sum = 0, count = 0;
                for (int x = 0; x <= radius && x < w; x++) { sum += s[row + x * 4 + c]; count++; }
                for (int x = 0; x < w; x++)
                {
                    tmp[row + x * 4 + c] = (byte)(sum / count);
                    int add = x + radius + 1, rem = x - radius;
                    if (add < w) { sum += s[row + add * 4 + c]; count++; }
                    if (rem >= 0) { sum -= s[row + rem * 4 + c]; count--; }
                }
            }
            for (int x = 0; x < w; x++) tmp[row + x * 4 + 3] = s[row + x * 4 + 3];
        }

        // 纵向
        for (int x = 0; x < w; x++)
        {
            int col = x * 4;
            for (int c = 0; c < 3; c++)
            {
                int sum = 0, count = 0;
                for (int y = 0; y <= radius && y < h; y++) { sum += tmp[y * stride + col + c]; count++; }
                for (int y = 0; y < h; y++)
                {
                    d[y * stride + col + c] = (byte)(sum / count);
                    int add = y + radius + 1, rem = y - radius;
                    if (add < h) { sum += tmp[add * stride + col + c]; count++; }
                    if (rem >= 0) { sum -= tmp[rem * stride + col + c]; count--; }
                }
            }
            for (int y = 0; y < h; y++) d[y * stride + col + 3] = tmp[y * stride + col + 3];
        }

        var dst = new Bitmap(w, h, PixelFormat.Format32bppArgb);
        var dd = dst.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
        Marshal.Copy(d, 0, dd.Scan0, Math.Min(d.Length, dd.Stride * h));
        dst.UnlockBits(dd);
        return dst;
    }

    private static Bitmap AddNoise(Bitmap src, int maxNoise, Random rnd, out double sigma)
    {
        var dst = Clone32(src);
        int w = dst.Width, h = dst.Height;
        var rect = new Rectangle(0, 0, w, h);
        var data = dst.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
        try
        {
            int stride = data.Stride;
            byte[] buf = new byte[stride * h];
            Marshal.Copy(data.Scan0, buf, 0, buf.Length);

            sigma = Math.Max(0.5, maxNoise * (0.3 + 0.7 * rnd.NextDouble()));

            for (int y = 0; y < h; y++)
            {
                int row = y * stride;
                for (int x = 0; x < w; x++)
                {
                    int i = row + x * 4;
                    buf[i] = ClampByte(buf[i] + NextGauss(rnd) * sigma);
                    buf[i + 1] = ClampByte(buf[i + 1] + NextGauss(rnd) * sigma);
                    buf[i + 2] = ClampByte(buf[i + 2] + NextGauss(rnd) * sigma);
                }
            }
            Marshal.Copy(buf, 0, data.Scan0, buf.Length);
        }
        finally
        {
            dst.UnlockBits(data);
        }
        return dst;
    }

    private static double NextGauss(Random rnd)
    {
        double u1 = 1.0 - rnd.NextDouble();
        double u2 = rnd.NextDouble();
        return Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2);
    }

    private static byte ClampByte(double v) => v <= 0 ? (byte)0 : v >= 255 ? (byte)255 : (byte)(v + 0.5);
}

/// <summary>色彩增强：全部合并进一个 5x5 ColorMatrix（一次绘制完成）</summary>
internal static class ColorOps
{
    public static bool TryBuild(AugmentOptions o, Random rnd, out ColorMatrix cm, List<string> report)
    {
        cm = new ColorMatrix();
        var total = Ident();
        bool any = false;

        if (o.Grayscale)
        {
            total = Mul(total, Gray());
            any = true;
            report.Add("灰度");
        }
        else
        {
            if (o.Hue && o.HueMaxDeg > 0.01f)
            {
                float ang = (float)((rnd.NextDouble() * 2 - 1) * o.HueMaxDeg);
                if (Math.Abs(ang) > 0.15f)
                {
                    total = Mul(total, Hue(ang));
                    any = true;
                    report.Add($"色相{ang:+0.#;-0.#}°");
                }
            }
            if (o.Saturation && o.SaturationMax > 0.001f)
            {
                float s = Math.Clamp(1f + (float)((rnd.NextDouble() * 2 - 1) * o.SaturationMax), 0f, 3f);
                if (Math.Abs(s - 1f) > 0.01f)
                {
                    total = Mul(total, Saturation(s));
                    any = true;
                    report.Add($"饱和{s:0.00}");
                }
            }
        }

        if (o.Contrast && o.ContrastMax > 0.001f)
        {
            float c = 1f + (float)((rnd.NextDouble() * 2 - 1) * o.ContrastMax);
            if (Math.Abs(c - 1f) > 0.01f)
            {
                total = Mul(total, Contrast(c));
                any = true;
                report.Add($"对比{c:0.00}");
            }
        }

        if (o.Brightness && o.BrightnessMax > 0.001f)
        {
            float k = 1f + (float)((rnd.NextDouble() * 2 - 1) * o.BrightnessMax);
            if (Math.Abs(k - 1f) > 0.01f)
            {
                total = Mul(total, Brightness(k));
                any = true;
                report.Add($"亮度{k:0.00}");
            }
        }

        if (!any) return false;

        // float[,] 采用 ColorMatrix 的 [行=输入通道, 列=输出通道] 约定，第 4 行为偏移
        cm = new ColorMatrix
        {
            Matrix00 = total[0, 0], Matrix01 = total[0, 1], Matrix02 = total[0, 2], Matrix03 = total[0, 3], Matrix04 = total[0, 4],
            Matrix10 = total[1, 0], Matrix11 = total[1, 1], Matrix12 = total[1, 2], Matrix13 = total[1, 3], Matrix14 = total[1, 4],
            Matrix20 = total[2, 0], Matrix21 = total[2, 1], Matrix22 = total[2, 2], Matrix23 = total[2, 3], Matrix24 = total[2, 4],
            Matrix30 = total[3, 0], Matrix31 = total[3, 1], Matrix32 = total[3, 2], Matrix33 = total[3, 3], Matrix34 = total[3, 4],
            Matrix40 = total[4, 0], Matrix41 = total[4, 1], Matrix42 = total[4, 2], Matrix43 = total[4, 3], Matrix44 = total[4, 4]
        };
        return true;
    }

    private static float[,] Ident()
    {
        var a = new float[5, 5];
        for (int i = 0; i < 5; i++) a[i, i] = 1f;
        return a;
    }

    private static float[,] Mul(float[,] a, float[,] b)
    {
        var r = new float[5, 5];
        for (int i = 0; i < 5; i++)
            for (int j = 0; j < 5; j++)
            {
                float sum = 0;
                for (int k = 0; k < 5; k++) sum += a[i, k] * b[k, j];
                r[i, j] = sum;
            }
        return r;
    }

    private static float[,] Gray()
    {
        var m = Ident();
        const float lr = 0.299f, lg = 0.587f, lb = 0.114f;
        for (int c = 0; c < 3; c++)
        {
            m[0, c] = lr;
            m[1, c] = lg;
            m[2, c] = lb;
        }
        return m;
    }

    private static float[,] Saturation(float s)
    {
        var m = Ident();
        float sr = (1 - s) * 0.299f, sg = (1 - s) * 0.587f, sb = (1 - s) * 0.114f;
        m[0, 0] = sr + s; m[0, 1] = sr; m[0, 2] = sr;
        m[1, 0] = sg; m[1, 1] = sg + s; m[1, 2] = sg;
        m[2, 0] = sb; m[2, 1] = sb; m[2, 2] = sb + s;
        return m;
    }

    private static float[,] Hue(float deg)
    {
        double rad = deg * Math.PI / 180.0;
        float cos = (float)Math.Cos(rad), sin = (float)Math.Sin(rad);
        // A[输出, 输入]
        float r00 = 0.299f + 0.701f * cos + 0.168f * sin, r01 = 0.587f - 0.587f * cos + 0.330f * sin, r02 = 0.114f - 0.114f * cos - 0.497f * sin;
        float r10 = 0.299f - 0.299f * cos - 0.328f * sin, r11 = 0.587f + 0.413f * cos + 0.035f * sin, r12 = 0.114f - 0.114f * cos + 0.292f * sin;
        float r20 = 0.299f - 0.299f * cos + 1.250f * sin, r21 = 0.587f - 0.587f * cos - 1.050f * sin, r22 = 0.114f + 0.886f * cos - 0.203f * sin;

        var m = Ident();
        // GDI+ ColorMatrix 是 [输入, 输出] 布局：m[输入, 输出] = A[输出, 输入]
        m[0, 0] = r00; m[0, 1] = r10; m[0, 2] = r20;
        m[1, 0] = r01; m[1, 1] = r11; m[1, 2] = r21;
        m[2, 0] = r02; m[2, 1] = r12; m[2, 2] = r22;
        return m;
    }

    private static float[,] Contrast(float c)
    {
        var m = Ident();
        m[0, 0] = c; m[1, 1] = c; m[2, 2] = c;
        float off = 0.5f * (1f - c);
        m[4, 0] = off; m[4, 1] = off; m[4, 2] = off;
        return m;
    }

    private static float[,] Brightness(float k)
    {
        var m = Ident();
        m[0, 0] = k; m[1, 1] = k; m[2, 2] = k;
        return m;
    }
}
