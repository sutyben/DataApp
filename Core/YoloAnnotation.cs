using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Text;
using System.Text.Json;

namespace DataApp.Core;

public enum LabelKind
{
    None,
    Detection,
    Segmentation
}

/// <summary>一个标注目标；Points 为归一化坐标(0~1)。矩形框也存为 4 个角点(TL,TR,BR,BL)</summary>
public class YoloObject
{
    public int ClassId { get; set; }

    /// <summary>标签里原本是否为多边形（分割）</summary>
    public bool IsPolygon { get; set; }

    public List<PointF> Points { get; } = new();

    public RectangleF Bounds()
    {
        if (Points.Count == 0) return RectangleF.Empty;
        float x1 = float.MaxValue, y1 = float.MaxValue, x2 = float.MinValue, y2 = float.MinValue;
        foreach (var p in Points)
        {
            if (p.X < x1) x1 = p.X;
            if (p.Y < y1) y1 = p.Y;
            if (p.X > x2) x2 = p.X;
            if (p.Y > y2) y2 = p.Y;
        }
        return new RectangleF(x1, y1, x2 - x1, y2 - y1);
    }

    public static YoloObject FromBox(int classId, float x1, float y1, float x2, float y2)
    {
        if (x1 > x2) (x1, x2) = (x2, x1);
        if (y1 > y2) (y1, y2) = (y2, y1);
        var o = new YoloObject { ClassId = classId, IsPolygon = false };
        o.Points.Add(new PointF(x1, y1));
        o.Points.Add(new PointF(x2, y1));
        o.Points.Add(new PointF(x2, y2));
        o.Points.Add(new PointF(x1, y2));
        return o;
    }

    public static YoloObject FromPolygon(int classId, IEnumerable<PointF> pts, bool isPolygon = true)
    {
        var o = new YoloObject { ClassId = classId, IsPolygon = isPolygon };
        o.Points.AddRange(pts);
        return o;
    }
}

public class ParsedLabel
{
    public LabelKind Kind { get; set; }
    public List<YoloObject> Objects { get; } = new();
    public string SourceFormat { get; set; } = "";
}

/// <summary>类别名册：保证扫描与导出使用同一套类别 ID</summary>
public class ClassBook
{
    private readonly List<string> _names = new();
    private readonly Dictionary<string, int> _map = new(StringComparer.Ordinal);

    public IReadOnlyList<string> Names => _names;
    public int Count => _names.Count;

    public void Seed(IEnumerable<string> names)
    {
        foreach (var n in names) GetOrAdd(n);
    }

    public int GetOrAdd(string? name)
    {
        var key = (name ?? "").Trim();
        if (key.Length == 0) key = "class";
        if (_map.TryGetValue(key, out int id)) return id;
        _names.Add(key);
        id = _names.Count - 1;
        _map[key] = id;
        return id;
    }

    /// <summary>YOLO txt 只有数字类别 ID：把名册补到至少 id+1 个</summary>
    public int EnsureId(int id)
    {
        if (id < 0) id = 0;
        while (_names.Count <= id)
        {
            var n = $"class_{_names.Count}";
            if (_map.ContainsKey(n))
            {
                _names.Add(n + "_" + _names.Count);
            }
            else
            {
                _names.Add(n);
            }
        }
        return id;
    }
}

/// <summary>解析 YOLO txt 与 LabelMe(X-AnyLabeling) JSON 标注</summary>
public static class LabelParser
{
    public static ParsedLabel? Load(string path, int imgW, int imgH, ClassBook book)
    {
        if (!File.Exists(path)) return null;
        try
        {
            var ext = Path.GetExtension(path).ToLowerInvariant();
            return ext == ".json" ? LoadLabelMe(path, imgW, imgH, book) : LoadYoloTxt(path, book);
        }
        catch
        {
            return null;
        }
    }

    private static ParsedLabel LoadYoloTxt(string path, ClassBook book)
    {
        var res = new ParsedLabel { SourceFormat = "YOLO txt" };
        foreach (var raw in File.ReadAllLines(path))
        {
            var line = raw.Trim();
            if (line.Length == 0) continue;
            var parts = line.Split(new[] { ' ', '\t', ',' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 5) continue;
            if (!int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int cls)) continue;
            if (cls < 0) continue;

            var nums = new List<float>(parts.Length - 1);
            bool ok = true;
            for (int i = 1; i < parts.Length; i++)
            {
                if (!float.TryParse(parts[i], NumberStyles.Float, CultureInfo.InvariantCulture, out float v))
                {
                    ok = false;
                    break;
                }
                nums.Add(v);
            }
            if (!ok) continue;

            int id = book.EnsureId(cls);

            if (nums.Count == 4)
            {
                float cx = nums[0], cy = nums[1], w = nums[2], h = nums[3];
                if (w <= 0 || h <= 0) continue;
                res.Objects.Add(YoloObject.FromBox(id, cx - w / 2f, cy - h / 2f, cx + w / 2f, cy + h / 2f));
            }
            else if (nums.Count >= 6 && nums.Count % 2 == 0)
            {
                var pts = new List<PointF>(nums.Count / 2);
                for (int i = 0; i + 1 < nums.Count; i += 2) pts.Add(new PointF(nums[i], nums[i + 1]));
                res.Objects.Add(YoloObject.FromPolygon(id, pts));
                res.Kind = LabelKind.Segmentation;
            }
        }
        if (res.Kind != LabelKind.Segmentation && res.Objects.Count > 0) res.Kind = LabelKind.Detection;
        return res;
    }

    private static ParsedLabel LoadLabelMe(string path, int imgW, int imgH, ClassBook book)
    {
        var res = new ParsedLabel { SourceFormat = "LabelMe JSON" };
        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        var root = doc.RootElement;
        if (root.ValueKind != JsonValueKind.Object) return res;

        float w = imgW, h = imgH;
        if (root.TryGetProperty("imageWidth", out var iw) && iw.ValueKind == JsonValueKind.Number && iw.GetDouble() > 0) w = (float)iw.GetDouble();
        if (root.TryGetProperty("imageHeight", out var ih) && ih.ValueKind == JsonValueKind.Number && ih.GetDouble() > 0) h = (float)ih.GetDouble();
        if (w <= 0 || h <= 0) return res;

        if (!root.TryGetProperty("shapes", out var shapes) || shapes.ValueKind != JsonValueKind.Array) return res;

        foreach (var sh in shapes.EnumerateArray())
        {
            if (sh.ValueKind != JsonValueKind.Object) continue;
            string label = sh.TryGetProperty("label", out var lb) && lb.ValueKind == JsonValueKind.String ? lb.GetString() ?? "" : "";
            string type = sh.TryGetProperty("shape_type", out var st) && st.ValueKind == JsonValueKind.String ? (st.GetString() ?? "").ToLowerInvariant() : "polygon";
            if (!sh.TryGetProperty("points", out var ptsEl) || ptsEl.ValueKind != JsonValueKind.Array) continue;

            var pts = new List<PointF>();
            foreach (var p in ptsEl.EnumerateArray())
            {
                if (p.ValueKind != JsonValueKind.Array || p.GetArrayLength() < 2) continue;
                if (p[0].ValueKind != JsonValueKind.Number || p[1].ValueKind != JsonValueKind.Number) continue;
                pts.Add(new PointF((float)p[0].GetDouble(), (float)p[1].GetDouble()));
            }
            if (pts.Count == 0) continue;

            int id = book.GetOrAdd(label);

            if (type == "rectangle")
            {
                if (pts.Count < 2) continue;
                float x1 = Math.Min(pts[0].X, pts[1].X), y1 = Math.Min(pts[0].Y, pts[1].Y);
                float x2 = Math.Max(pts[0].X, pts[1].X), y2 = Math.Max(pts[0].Y, pts[1].Y);
                if (x2 - x1 <= 0 || y2 - y1 <= 0) continue;
                res.Objects.Add(YoloObject.FromBox(id, x1 / w, y1 / h, x2 / w, y2 / h));
            }
            else if (type == "circle")
            {
                if (pts.Count < 2) continue;
                float cx = pts[0].X, cy = pts[0].Y;
                float r = MathF.Sqrt((pts[1].X - cx) * (pts[1].X - cx) + (pts[1].Y - cy) * (pts[1].Y - cy));
                if (r <= 0) continue;
                var poly = new List<PointF>(16);
                for (int i = 0; i < 16; i++)
                {
                    double a = i * Math.PI * 2 / 16;
                    poly.Add(new PointF((cx + r * MathF.Cos((float)a)) / w, (cy + r * MathF.Sin((float)a)) / h));
                }
                res.Objects.Add(YoloObject.FromPolygon(id, poly));
                res.Kind = LabelKind.Segmentation;
            }
            else
            {
                // polygon / 其他按多边形处理
                if (pts.Count < 3) continue;
                var norm = new List<PointF>(pts.Count);
                foreach (var p in pts) norm.Add(new PointF(p.X / w, p.Y / h));
                res.Objects.Add(YoloObject.FromPolygon(id, norm));
                res.Kind = LabelKind.Segmentation;
            }
        }

        if (res.Kind != LabelKind.Segmentation && res.Objects.Count > 0) res.Kind = LabelKind.Detection;
        return res;
    }
}

/// <summary>把变换后的目标写成 YOLO 标注文本</summary>
public static class LabelIO
{
    public static string BuildYoloText(IEnumerable<YoloObject> objects, YoloTaskType task)
    {
        var sb = new StringBuilder();
        foreach (var o in objects)
        {
            var line = BuildLine(o, task);
            if (line == null) continue;
            sb.Append(line).Append('\n');
        }
        return sb.ToString();
    }

    public static int CountObjects(string yoloText)
    {
        int n = 0;
        foreach (var line in yoloText.Split('\n'))
            if (line.Trim().Length > 0) n++;
        return n;
    }

    public static string? BuildLine(YoloObject o, YoloTaskType task)
    {
        if (o.Points.Count == 0) return null;

        if (task == YoloTaskType.Segmentation)
        {
            if (o.Points.Count < 3) return null;
            var sb = new StringBuilder(o.ClassId.ToString(CultureInfo.InvariantCulture));
            foreach (var p in o.Points)
            {
                float x = Math.Clamp(p.X, 0f, 1f);
                float y = Math.Clamp(p.Y, 0f, 1f);
                sb.Append(' ').Append(F(x)).Append(' ').Append(F(y));
            }
            return sb.ToString();
        }

        var b = o.Bounds();
        float x1 = Math.Clamp(b.X, 0f, 1f);
        float y1 = Math.Clamp(b.Y, 0f, 1f);
        float x2 = Math.Clamp(b.X + b.Width, 0f, 1f);
        float y2 = Math.Clamp(b.Y + b.Height, 0f, 1f);
        float w = x2 - x1, h = y2 - y1;
        if (w <= 0.0001f || h <= 0.0001f) return null;
        float cx = (x1 + x2) / 2f, cy = (y1 + y2) / 2f;
        return string.Format(CultureInfo.InvariantCulture, "{0} {1} {2} {3} {4}",
            o.ClassId, F(cx), F(cy), F(w), F(h));
    }

    private static string F(float v) => v.ToString("0.######", CultureInfo.InvariantCulture);
}

/// <summary>
/// 标注同步变换：把归一化坐标还原到原图像素 → 过几何矩阵 → 裁剪到画布 → 再归一化。
/// 可见面积不足（默认 25%）的目标直接丢弃，并返回丢弃数量。
/// </summary>
public static class LabelTransformer
{
    public static (List<YoloObject> Kept, int Dropped) Transform(
        IEnumerable<YoloObject> objects, Matrix matrix, int srcW, int srcH, int dstW, int dstH,
        float minVisibleRatio = 0.25f)
    {
        var kept = new List<YoloObject>();
        int dropped = 0;

        foreach (var obj in objects)
        {
            if (obj.Points.Count == 0) { dropped++; continue; }

            var pts = new PointF[obj.Points.Count];
            for (int i = 0; i < pts.Length; i++)
                pts[i] = new PointF(obj.Points[i].X * srcW, obj.Points[i].Y * srcH);

            if (!matrix.IsIdentity)
                matrix.TransformPoints(pts);

            if (!obj.IsPolygon)
            {
                // 矩形框：变换 4 个角点后取外接矩形，裁剪到画布
                float minX = float.MaxValue, minY = float.MaxValue, maxX = float.MinValue, maxY = float.MinValue;
                foreach (var p in pts)
                {
                    if (p.X < minX) minX = p.X;
                    if (p.Y < minY) minY = p.Y;
                    if (p.X > maxX) maxX = p.X;
                    if (p.Y > maxY) maxY = p.Y;
                }
                float boxArea = (maxX - minX) * (maxY - minY);
                float cx1 = Math.Clamp(minX, 0f, dstW), cy1 = Math.Clamp(minY, 0f, dstH);
                float cx2 = Math.Clamp(maxX, 0f, dstW), cy2 = Math.Clamp(maxY, 0f, dstH);
                float cw = cx2 - cx1, ch = cy2 - cy1;
                if (boxArea <= 0 || cw < 1f || ch < 1f || cw * ch < minVisibleRatio * boxArea)
                {
                    dropped++;
                    continue;
                }
                kept.Add(YoloObject.FromBox(obj.ClassId, cx1 / dstW, cy1 / dstH, cx2 / dstW, cy2 / dstH));
            }
            else
            {
                double area1 = Math.Abs(PolygonArea(pts));
                var clipped = ClipPolygon(pts, dstW, dstH);
                if (clipped.Count < 3)
                {
                    dropped++;
                    continue;
                }
                double area2 = Math.Abs(PolygonArea(clipped));
                if (area1 <= 0 || area2 < 1.0 || area2 < minVisibleRatio * area1)
                {
                    dropped++;
                    continue;
                }
                var norm = new List<PointF>(clipped.Count);
                foreach (var p in clipped)
                    norm.Add(new PointF(Math.Clamp(p.X, 0f, dstW) / dstW, Math.Clamp(p.Y, 0f, dstH) / dstH));
                kept.Add(YoloObject.FromPolygon(obj.ClassId, norm));
            }
        }

        return (kept, dropped);
    }

    private static double PolygonArea(IReadOnlyList<PointF> pts)
    {
        if (pts.Count < 3) return 0;
        double s = 0;
        for (int i = 0; i < pts.Count; i++)
        {
            var a = pts[i];
            var b = pts[(i + 1) % pts.Count];
            s += (double)a.X * b.Y - (double)b.X * a.Y;
        }
        return s / 2.0;
    }

    /// <summary>Sutherland-Hodgman 裁剪到矩形 [0,w]x[0,h]</summary>
    private static List<PointF> ClipPolygon(IReadOnlyList<PointF> input, float w, float h)
    {
        var pts = new List<PointF>(input);
        pts = ClipEdge(pts, p => p.X >= 0, (a, b) =>
        {
            float t = (0 - a.X) / (b.X - a.X);
            return new PointF(0, a.Y + t * (b.Y - a.Y));
        });
        pts = ClipEdge(pts, p => p.X <= w, (a, b) =>
        {
            float t = (w - a.X) / (b.X - a.X);
            return new PointF(w, a.Y + t * (b.Y - a.Y));
        });
        pts = ClipEdge(pts, p => p.Y >= 0, (a, b) =>
        {
            float t = (0 - a.Y) / (b.Y - a.Y);
            return new PointF(a.X + t * (b.X - a.X), 0);
        });
        pts = ClipEdge(pts, p => p.Y <= h, (a, b) =>
        {
            float t = (h - a.Y) / (b.Y - a.Y);
            return new PointF(a.X + t * (b.X - a.X), h);
        });
        return pts;
    }

    private static List<PointF> ClipEdge(List<PointF> input, Func<PointF, bool> inside, Func<PointF, PointF, PointF> intersect)
    {
        var output = new List<PointF>();
        if (input.Count == 0) return output;
        for (int i = 0; i < input.Count; i++)
        {
            var cur = input[i];
            var prev = input[(i + input.Count - 1) % input.Count];
            bool curIn = inside(cur), prevIn = inside(prev);
            if (curIn)
            {
                if (!prevIn) output.Add(intersect(prev, cur));
                output.Add(cur);
            }
            else if (prevIn)
            {
                output.Add(intersect(prev, cur));
            }
        }
        return output;
    }
}
