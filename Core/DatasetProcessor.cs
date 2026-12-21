using System.Collections.Concurrent;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.Text;

namespace DataApp.Core;

public class ImageItem
{
    public string ImagePath { get; set; } = "";
    public string? LabelPath { get; set; }
    public int ImageWidth { get; set; }
    public int ImageHeight { get; set; }
    public bool LabelIsJson { get; set; }
    public ParsedLabel? Label { get; set; }
    public string Stem => Path.GetFileNameWithoutExtension(ImagePath);
}

public class ScanResult
{
    public string SourceDir { get; set; } = "";
    public string? ClassesFile { get; set; }
    public List<ImageItem> Items { get; } = new();
    public YoloTaskType DetectedTask { get; set; } = YoloTaskType.Auto;
    public int WithLabel { get; set; }
    public int WithoutLabel { get; set; }
    public int JsonLabels { get; set; }
    public int TxtLabels { get; set; }
    public int TotalObjects { get; set; }
    public int SkippedFiles { get; set; }
    public int SegImageCount { get; set; }
    public int DetImageCount { get; set; }
    public ClassBook Book { get; } = new();

    public string TaskText => DetectedTask switch
    {
        YoloTaskType.Segmentation => "实例分割",
        YoloTaskType.Detection => "目标检测",
        _ => "未识别（无标注）"
    };

    public string BuildSummary()
    {
        if (Items.Count == 0) return "未找到可处理的图片，请确认文件夹是否正确";
        var sb = new StringBuilder();
        sb.Append($"图片 {Items.Count} 张｜有标注 {WithLabel} 张（YOLO txt {TxtLabels}、LabelMe json {JsonLabels}）｜无标注 {WithoutLabel} 张");
        sb.Append($"｜目标 {TotalObjects} 个｜识别任务：{TaskText}");
        sb.Append($"｜类别 {Book.Count} 个（{(Book.Count == 0 ? "无" : string.Join(", ", Book.Names))}）");
        if (SkippedFiles > 0) sb.Append($"｜跳过损坏文件 {SkippedFiles} 个");
        return sb.ToString();
    }
}

public static class DatasetScanner
{
    private static readonly HashSet<string> ImageExts = new(StringComparer.OrdinalIgnoreCase)
    {
        ".bmp", ".jpg", ".jpeg", ".png", ".tif", ".tiff"
    };

    private static readonly string[] ClassFileNames = { "classes.txt", "class.txt", "names.txt", "data.yaml", "data.yml" };

    public static ScanResult Scan(string sourceDir, string? classesFile = null, Action<string>? log = null)
    {
        var scan = new ScanResult { SourceDir = sourceDir };
        if (!Directory.Exists(sourceDir)) return scan;

        // ---- 类别文件 ----
        var cf = !string.IsNullOrWhiteSpace(classesFile) && File.Exists(classesFile) ? classesFile : FindClassesFile(sourceDir);
        scan.ClassesFile = cf;
        if (cf != null)
        {
            var names = ReadClassNames(cf);
            scan.Book.Seed(names);
            log?.Invoke($"类别文件：{Path.GetFileName(cf)}，读到 {names.Count} 个类别");
        }

        // ---- 枚举图片 ----
        var files = new List<string>();
        try
        {
            foreach (var f in Directory.EnumerateFiles(sourceDir, "*", SearchOption.AllDirectories))
            {
                if (ImageExts.Contains(Path.GetExtension(f))) files.Add(f);
            }
        }
        catch (Exception ex)
        {
            log?.Invoke($"枚举文件出错：{ex.Message}");
        }
        files.Sort(StringComparer.OrdinalIgnoreCase);

        foreach (var imgPath in files)
        {
            int w = 0, h = 0;
            try
            {
                using var fs = new FileStream(imgPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var img = Image.FromStream(fs, false, false);
                w = img.Width;
                h = img.Height;
            }
            catch
            {
                scan.SkippedFiles++;
                continue;
            }
            if (w <= 0 || h <= 0) { scan.SkippedFiles++; continue; }

            var item = new ImageItem { ImagePath = imgPath, ImageWidth = w, ImageHeight = h };
            var labelPath = FindLabelFile(imgPath);
            if (labelPath != null)
            {
                var label = LabelParser.Load(labelPath, w, h, scan.Book);
                if (label != null)
                {
                    item.LabelPath = labelPath;
                    item.Label = label;
                    item.LabelIsJson = labelPath.EndsWith(".json", StringComparison.OrdinalIgnoreCase);
                    if (item.LabelIsJson) scan.JsonLabels++; else scan.TxtLabels++;
                    scan.WithLabel++;
                    scan.TotalObjects += label.Objects.Count;
                    if (label.Kind == LabelKind.Segmentation) { scan.SegImageCount++; scan.DetImageCount += label.Objects.Any(o => !o.IsPolygon) ? 1 : 0; }
                    else if (label.Kind == LabelKind.Detection) scan.DetImageCount++;
                }
            }
            if (item.Label == null) scan.WithoutLabel++;
            scan.Items.Add(item);
        }

        scan.DetectedTask = scan.SegImageCount > 0 ? YoloTaskType.Segmentation
            : scan.DetImageCount > 0 ? YoloTaskType.Detection
            : YoloTaskType.Auto;

        return scan;
    }

    public static string? FindClassesFile(string sourceDir)
    {
        foreach (var dir in new[] { sourceDir, Path.GetDirectoryName(sourceDir.TrimEnd('\\', '/')) })
        {
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) continue;
            foreach (var name in ClassFileNames)
            {
                var p = Path.Combine(dir, name);
                if (File.Exists(p)) return p;
            }
        }
        return null;
    }

    public static List<string> ReadClassNames(string path)
    {
        var names = new List<string>();
        var ext = Path.GetExtension(path).ToLowerInvariant();
        if (ext == ".yaml" || ext == ".yml")
        {
            var lines = File.ReadAllLines(path);
            for (int i = 0; i < lines.Length; i++)
            {
                var line = lines[i];
                var t = line.Trim();
                if (!t.StartsWith("names:", StringComparison.OrdinalIgnoreCase)) continue;
                var rest = t.Substring(6).Trim();
                if (rest.StartsWith("["))
                {
                    // names: ['a', 'b']
                    var inner = rest.TrimStart('[').TrimEnd(']');
                    names.AddRange(SplitInlineList(inner));
                }
                else
                {
                    // 块状写法：
                    // names:
                    //   0: a
                    //   1: b
                    for (int j = i + 1; j < lines.Length; j++)
                    {
                        var l = lines[j];
                        if (l.Trim().Length == 0) continue;
                        if (!char.IsWhiteSpace(l[0])) break;
                        var idx = l.IndexOf(':');
                        if (idx < 0) continue;
                        var v = l.Substring(idx + 1).Trim().Trim('\'', '"');
                        if (v.Length > 0) names.Add(v);
                    }
                }
                break;
            }
        }
        else
        {
            foreach (var raw in File.ReadAllLines(path))
            {
                var t = raw.Trim();
                if (t.Length == 0 || t.StartsWith("#")) continue;
                // 兼容 "0: name" 或 "name" 两种写法
                var idx = t.IndexOf(':');
                if (idx > 0 && idx <= 3 && int.TryParse(t.Substring(0, idx).Trim(), out _))
                    t = t.Substring(idx + 1).Trim();
                names.Add(t.Trim('\'', '"'));
            }
        }
        return names;
    }

    private static IEnumerable<string> SplitInlineList(string inner)
    {
        foreach (var part in inner.Split(','))
        {
            var v = part.Trim().Trim('\'', '"');
            if (v.Length > 0) yield return v;
        }
    }

    private static string? FindLabelFile(string imagePath)
    {
        var dir = Path.GetDirectoryName(imagePath) ?? "";
        var stem = Path.GetFileNameWithoutExtension(imagePath);
        var dirName = Path.GetFileName(dir);
        var parent = Path.GetDirectoryName(dir);

        // 1) 同目录同名 .txt / .json
        var sameTxt = Path.Combine(dir, stem + ".txt");
        if (File.Exists(sameTxt)) return sameTxt;
        var sameJson = Path.Combine(dir, stem + ".json");
        if (File.Exists(sameJson)) return sameJson;

        // 2) 同级 labels/label 目录（含 images/train → labels/train 的布局）
        if (!string.IsNullOrEmpty(parent))
        {
            foreach (var ld in new[] { "labels", "label", "labels_txt", "annotations" })
            {
                var baseDir = Path.Combine(parent, ld);
                if (!Directory.Exists(baseDir)) continue;

                var p1 = Path.Combine(baseDir, stem + ".txt");
                if (File.Exists(p1)) return p1;
                var p2 = Path.Combine(baseDir, stem + ".json");
                if (File.Exists(p2)) return p2;

                if (!string.IsNullOrEmpty(dirName) && !ld.Equals(dirName, StringComparison.OrdinalIgnoreCase))
                {
                    var sub = Path.Combine(baseDir, dirName);
                    var p3 = Path.Combine(sub, stem + ".txt");
                    if (File.Exists(p3)) return p3;
                    var p4 = Path.Combine(sub, stem + ".json");
                    if (File.Exists(p4)) return p4;
                }
            }
        }
        return null;
    }
}

public class ProgressInfo
{
    public int Done { get; set; }
    public int Total { get; set; }
    public string Message { get; set; } = "";
}

public class RunReport
{
    public string OutputDir = "";
    public YoloTaskType Task;
    public int SourceImages;
    public int TrainImages;
    public int ValImages;
    public int FilesWritten;
    public int ObjectsWritten;
    public int ObjectsDropped;
    public int Failed;
    public double Seconds;
    public int Seed;
    public List<string> Warnings { get; } = new();
}

public static class DatasetExporter
{
    public static RunReport Export(ScanResult scan, AugmentOptions opt, string outDir,
        IProgress<ProgressInfo>? progress = null, IProgress<string>? log = null, CancellationToken ct = default)
    {
        if (scan.Items.Count == 0)
            throw new InvalidOperationException("数据集中没有找到可处理的图片，请检查数据源文件夹。");

        var sw = System.Diagnostics.Stopwatch.StartNew();
        var task = opt.TaskType == YoloTaskType.Auto
            ? (scan.DetectedTask == YoloTaskType.Auto ? YoloTaskType.Detection : scan.DetectedTask)
            : opt.TaskType;

        // ---------- 目录结构 ----------
        outDir = Path.GetFullPath(outDir);
        var dirs = new Dictionary<(bool train, bool image), string>();
        foreach (var split in new[] { ("train", true), ("val", false) })
        {
            string name = split.Item1;
            string imgDir = Path.Combine(outDir, "images", name);
            string lblDir = Path.Combine(outDir, "labels", name);
            Directory.CreateDirectory(imgDir);
            Directory.CreateDirectory(lblDir);
            dirs[(name == "train", true)] = imgDir;
            dirs[(name == "train", false)] = lblDir;
            // 清理上次导出的残留文件，避免图片与标注数量对不上
            TryCleanDir(imgDir);
            TryCleanDir(lblDir);
        }

        // ---------- 划分训练/验证（按源图分组：同一张原图及其所有增生图必在同一集合）----------
        int n = scan.Items.Count;
        int seed = opt.Seed ?? Random.Shared.Next();
        var order = Enumerable.Range(0, n).ToArray();
        var shuffleRnd = new Random(seed);
        for (int i = n - 1; i > 0; i--)
        {
            int j = shuffleRnd.Next(i + 1);
            (order[i], order[j]) = (order[j], order[i]);
        }

        double ratio = Math.Clamp(opt.TrainRatio, 0.05, 1.0);
        int nTrain, nVal;
        if (ratio >= 0.999 || n == 1)
        {
            nTrain = n;
            nVal = 0;
        }
        else
        {
            nVal = Math.Max(1, (int)Math.Round(n * (1 - ratio), MidpointRounding.AwayFromZero));
            if (nVal >= n) nVal = n - 1;
            nTrain = n - nVal;
        }
        var isTrain = new bool[n];
        for (int k = 0; k < n; k++)
            isTrain[order[k]] = k < nTrain;

        var book = scan.Book;
        var report = new RunReport
        {
            OutputDir = outDir,
            Task = task,
            SourceImages = n,
            TrainImages = nTrain,
            ValImages = nVal,
            Seed = seed
        };

        if (log != null)
        {
            log.Report($"类别表：{book.Count} 个类别  →  " + (book.Count > 0 ? string.Join(", ", book.Names) : "（无）"));
            if (task == YoloTaskType.Detection && scan.DetectedTask == YoloTaskType.Segmentation)
                log.Report("任务类型 = 目标检测：源数据的分割多边形将转换为外接矩形框");
            if (task == YoloTaskType.Segmentation && scan.DetectedTask == YoloTaskType.Detection)
                log.Report("任务类型 = 实例分割：源数据的矩形框将转换为 4 点多边形");
            log.Report($"划分：训练集 {nTrain} 张原图，验证集 {nVal} 张原图（随机种子 {seed}）");
        }

        int perItem = opt.Copies + (opt.KeepOriginals ? 1 : 0);
        int totalFiles = n * perItem;
        if (totalFiles == 0)
            throw new InvalidOperationException("没有可导出的内容：请至少保留原图或把增生数量设为大于 0。");

        int done = 0;
        var used = new ConcurrentDictionary<string, byte>(StringComparer.OrdinalIgnoreCase);
        int progressStep = Math.Max(1, totalFiles / 200);

        if (log != null)
            log.Report($"开始增生：原图 {n} 张 ×（{opt.Copies} 张增强{(opt.KeepOriginals ? " + 1 张原图" : "")}） = 预计 {totalFiles} 个文件");

        var po = new ParallelOptions
        {
            CancellationToken = ct,
            MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount)
        };

        Parallel.For(0, n, po, i =>
        {
            ct.ThrowIfCancellationRequested();
            var item = scan.Items[i];
            bool train = isTrain[i];
            string imgDir = dirs[(train, true)];
            string lblDir = dirs[(train, false)];
            var itemRnd = new Random(unchecked(seed * 397 + i * 7919));
            string outExt = OutExtension(item.ImagePath, opt.Format);

            Bitmap? src = null;
            try
            {
                src = LoadBitmap(item.ImagePath);
            }
            catch (Exception ex)
            {
                Interlocked.Increment(ref report.Failed);
                AppendWarning(report, $"读取图片失败：{Path.GetFileName(item.ImagePath)} - {ex.Message}");
                Interlocked.Add(ref done, perItem);
                return;
            }

            try
            {
                // 原图
                if (opt.KeepOriginals)
                {
                    string name = UniqueName(used, item.Stem);
                    try
                    {
                        SaveImage(src, Path.Combine(imgDir, name + outExt), opt.Format, item.ImagePath);
                        int cnt = WriteLabel(Path.Combine(lblDir, name + ".txt"), item.Label?.Objects ?? new List<YoloObject>(), task, book);
                        Interlocked.Increment(ref report.FilesWritten);
                        Interlocked.Add(ref report.ObjectsWritten, cnt);
                    }
                    catch (Exception ex)
                    {
                        Interlocked.Increment(ref report.Failed);
                        AppendWarning(report, $"写入原图失败：{Path.GetFileName(item.ImagePath)} - {ex.Message}");
                    }
                    int d1 = Interlocked.Increment(ref done);
                    if (d1 == totalFiles || d1 % progressStep == 0)
                        progress?.Report(new ProgressInfo { Done = d1, Total = totalFiles, Message = $"{name}（原图）" });
                }

                // 增强图
                for (int k = 1; k <= opt.Copies; k++)
                {
                    ct.ThrowIfCancellationRequested();
                    AugmentResult? res = null;
                    try
                    {
                        if (opt.AnyAugment)
                        {
                            res = ImageAugmenter.Apply(src, opt, itemRnd);
                            var (kept, dropped) = LabelTransformer.Transform(
                                item.Label?.Objects ?? new List<YoloObject>(),
                                res.Plan.Matrix, src.Width, src.Height, res.Image.Width, res.Image.Height);
                            if (dropped > 0) Interlocked.Add(ref report.ObjectsDropped, dropped);

                            string name = UniqueName(used, $"{item.Stem}_aug{k:00}");
                            SaveImage(res.Image, Path.Combine(imgDir, name + outExt), opt.Format, item.ImagePath);
                            int cnt = WriteLabel(Path.Combine(lblDir, name + ".txt"), kept, task, book);
                            Interlocked.Increment(ref report.FilesWritten);
                            Interlocked.Add(ref report.ObjectsWritten, cnt);

                            int d2 = Interlocked.Increment(ref done);
                            if (d2 == totalFiles || d2 % progressStep == 0)
                                progress?.Report(new ProgressInfo { Done = d2, Total = totalFiles, Message = $"{name}  [{res.Summary}]" });
                        }
                        else
                        {
                            // 未勾选任何增强：只复制原图
                            string name = UniqueName(used, $"{item.Stem}_copy{k:00}");
                            WritePair(src, item, task, book, Path.Combine(imgDir, name + outExt), Path.Combine(lblDir, name + ".txt"),
                                opt, report, item.ImagePath);
                            int d3 = Interlocked.Increment(ref done);
                            if (d3 == totalFiles || d3 % progressStep == 0)
                                progress?.Report(new ProgressInfo { Done = d3, Total = totalFiles, Message = $"{name}（复制）" });
                        }
                    }
                    catch (OperationCanceledException) { throw; }
                    catch (Exception ex)
                    {
                        Interlocked.Increment(ref report.Failed);
                        AppendWarning(report, $"处理失败：{Path.GetFileName(item.ImagePath)} - {ex.Message}");
                        int d4 = Interlocked.Increment(ref done);
                        if (d4 == totalFiles || d4 % progressStep == 0)
                            progress?.Report(new ProgressInfo { Done = d4, Total = totalFiles, Message = $"{item.Stem}_aug{k:00} 失败" });
                    }
                    finally
                    {
                        res?.Dispose();
                    }
                }
            }
            finally
            {
                src?.Dispose();
            }
        });

        ct.ThrowIfCancellationRequested();

        sw.Stop();
        report.Seconds = sw.Elapsed.TotalSeconds;
        WriteMetadata(outDir, scan, opt, task, report, book);
        progress?.Report(new ProgressInfo { Done = totalFiles, Total = totalFiles, Message = "完成" });
        return report;
    }

    // ---------------------------------------------------------------- 写文件

    private static void WritePair(Bitmap src, ImageItem item, YoloTaskType task, ClassBook book,
        string imgPath, string lblPath, AugmentOptions opt, RunReport report, string sourcePath)
    {
        SaveImage(src, imgPath, opt.Format, sourcePath);
        int cnt = WriteLabel(lblPath, item.Label?.Objects ?? new List<YoloObject>(), task, book);
        Interlocked.Increment(ref report.FilesWritten);
        Interlocked.Add(ref report.ObjectsWritten, cnt);
    }

    private static int WriteLabel(string path, IEnumerable<YoloObject> objects, YoloTaskType task, ClassBook book)
    {
        string text = LabelIO.BuildYoloText(objects, task);
        File.WriteAllText(path, text, new UTF8Encoding(false));
        return LabelIO.CountObjects(text);
    }

    private static string UniqueName(ConcurrentDictionary<string, byte> used, string baseName)
    {
        for (int k = 0; k < 1000; k++)
        {
            string name = k == 0 ? baseName : $"{baseName}_{k}";
            if (used.TryAdd("n:" + name, 0)) return name;
        }
        return baseName + "_" + Guid.NewGuid().ToString("N").Substring(0, 8);
    }

    // ---------------------------------------------------------------- 图片 IO

    public static Bitmap LoadBitmap(string path)
    {
        byte[] bytes = File.ReadAllBytes(path);
        using var ms = new MemoryStream(bytes);
        using var tmp = Image.FromStream(ms, true, true);
        return new Bitmap(tmp); // 复制一份，不占用文件句柄
    }

    public static string OutExtension(string sourcePath, OutImageFormat fmt)
    {
        switch (fmt)
        {
            case OutImageFormat.Jpg: return ".jpg";
            case OutImageFormat.Png: return ".png";
            default:
                var e = Path.GetExtension(sourcePath).ToLowerInvariant();
                return string.IsNullOrEmpty(e) ? ".png" : e;
        }
    }

    public static void SaveImage(Bitmap bmp, string path, OutImageFormat fmt, string sourcePath)
    {
        var dir = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

        string ext = Path.GetExtension(path).ToLowerInvariant();
        if (ext == ".jpg" || ext == ".jpeg")
        {
            using var flat = Flatten(bmp);
            SaveJpeg(flat, path, 95);
        }
        else if (ext == ".png")
        {
            bmp.Save(path, ImageFormat.Png);
        }
        else if (ext == ".bmp")
        {
            bmp.Save(path, ImageFormat.Bmp);
        }
        else if (ext == ".tif" || ext == ".tiff")
        {
            bmp.Save(path, ImageFormat.Tiff);
        }
        else
        {
            bmp.Save(path, ImageFormat.Png);
        }
        _ = fmt;
        _ = sourcePath;
    }

    private static void SaveJpeg(Bitmap bmp, string path, long quality)
    {
        var codec = ImageCodecInfo.GetImageEncoders().FirstOrDefault(c => c.FormatID == ImageFormat.Jpeg.Guid);
        if (codec == null) { bmp.Save(path, ImageFormat.Jpeg); return; }
        using var ps = new EncoderParameters(1);
        ps.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, quality);
        bmp.Save(path, codec, ps);
    }

    /// <summary>给 JPEG 铺白底，避免透明像素变黑（不释放传入的位图）</summary>
    private static Bitmap Flatten(Bitmap src)
    {
        var dst = new Bitmap(src.Width, src.Height, PixelFormat.Format24bppRgb);
        using var g = Graphics.FromImage(dst);
        g.Clear(Color.White);
        g.DrawImage(src, new Rectangle(0, 0, src.Width, src.Height), 0, 0, src.Width, src.Height, GraphicsUnit.Pixel);
        return dst;
    }

    private static void TryCleanDir(string dir)
    {
        try
        {
            foreach (var f in Directory.GetFiles(dir))
            {
                try { File.Delete(f); } catch { /* 被占用的文件跳过 */ }
            }
        }
        catch { /* 忽略 */ }
    }

    private static void AppendWarning(RunReport report, string msg)
    {
        lock (report.Warnings)
        {
            if (report.Warnings.Count < 500) report.Warnings.Add(msg);
        }
    }

    // ---------------------------------------------------------------- 元数据

    /// <summary>YAML 标量：普通路径/类别名原样输出（如 C:\data\ds、sc），含 YAML 特殊字符时用单引号包裹</summary>
    private static string YamlScalar(string s)
    {
        if (string.IsNullOrEmpty(s)) return "''";

        bool plain = true;
        if (char.IsWhiteSpace(s[0]) || char.IsWhiteSpace(s[^1])) plain = false;
        else if ("-?:,[]{}#&*!|>'\"%@`".IndexOf(s[0]) >= 0) plain = false;
        else
        {
            for (int i = 0; i < s.Length && plain; i++)
            {
                char c = s[i];
                if (c == '\n' || c == '\r' || c == '\t' || char.IsControl(c)) plain = false;
                else if (c == '#' && i > 0 && s[i - 1] == ' ') plain = false;
                else if (c == ':' && i + 1 < s.Length && s[i + 1] == ' ') plain = false;
            }
            if (plain && (s.EndsWith(":") || s.Contains("  "))) plain = false;
            if (plain)
            {
                var low = s.ToLowerInvariant();
                if (low == "null" || low == "~" || low == "true" || low == "false" ||
                    low == "yes" || low == "no" || low == "on" || low == "off" || double.TryParse(s, out _))
                    plain = false;
            }
        }
        return plain ? s : "'" + s.Replace("'", "''") + "'";
    }

    private static void WriteMetadata(string outDir, ScanResult scan, AugmentOptions opt, YoloTaskType task,
        RunReport report, ClassBook book)
    {
        // classes.txt
        var cls = new StringBuilder();
        foreach (var n in book.Names) cls.Append(n).Append('\n');
        File.WriteAllText(Path.Combine(outDir, "classes.txt"), cls.ToString(), new UTF8Encoding(false));

        // data.yaml
        // path 写导出目录的绝对路径（Windows 反斜杠），Ultralytics / YOLO 训练时可直接读取
        string root = outDir;
        if (root.Length > 3) root = root.TrimEnd('\\', '/');

        var yaml = new StringBuilder();
        yaml.AppendLine("# 由 DataApp 数据集增生工具生成");
        yaml.AppendLine($"path: {YamlScalar(root)}");
        yaml.AppendLine(@"train: images\train");
        yaml.AppendLine(@"val: images\val");
        yaml.AppendLine("test:  # test images (optional)");
        yaml.AppendLine("# Classes");
        yaml.AppendLine($"nc: {book.Count}");
        if (book.Count == 0)
        {
            yaml.AppendLine("names: []");
        }
        else
        {
            yaml.AppendLine("names:");
            for (int i = 0; i < book.Count; i++)
                yaml.AppendLine($"  {i}: {YamlScalar(book.Names[i])}");
        }
        File.WriteAllText(Path.Combine(outDir, "data.yaml"), yaml.ToString(), new UTF8Encoding(false));

        // 增生报告.txt
        var sb = new StringBuilder();
        sb.AppendLine("==================== DataApp 数据集增生报告 ====================");
        sb.AppendLine($"生成时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        sb.AppendLine($"数据源：{scan.SourceDir}");
        sb.AppendLine($"导出目录：{outDir}");
        sb.AppendLine($"类别文件：{(scan.ClassesFile ?? "（无）")}");
        sb.AppendLine($"源数据识别任务：{scan.TaskText}");
        sb.AppendLine($"源图：{report.SourceImages} 张（有标注 {scan.WithLabel}，无标注 {scan.WithoutLabel}）");
        sb.AppendLine($"标注来源：YOLO txt {scan.TxtLabels} 个，LabelMe json {scan.JsonLabels} 个，源目标总数 {scan.TotalObjects}");
        sb.AppendLine($"类别（{book.Count}）：{(book.Count == 0 ? "无" : string.Join(", ", book.Names))}");
        sb.AppendLine(opt.Describe(task));
        sb.AppendLine($"随机种子：{report.Seed}（填写相同种子可复现同样的增强结果）");
        sb.AppendLine($"划分：训练集 {report.TrainImages} 张原图 / 验证集 {report.ValImages} 张原图（同一原图的增生图不会跨集合）");
        sb.AppendLine($"导出图片文件 {report.FilesWritten} 个，导出目标 {report.ObjectsWritten} 个，增强后越界丢弃 {report.ObjectsDropped} 个，失败 {report.Failed} 个");
        sb.AppendLine($"耗时：{report.Seconds:0.0} 秒");
        sb.AppendLine("目录结构：");
        sb.AppendLine("  images/train, images/val   训练/验证图片");
        sb.AppendLine("  labels/train, labels/val   与图片同名的 YOLO 标注 txt");
        sb.AppendLine("  data.yaml                  可直接用于 ultralytics YOLO 训练");
        sb.AppendLine("  classes.txt                类别名称列表（按行对应类别 ID）");
        if (report.Warnings.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine($"---------------- 警告（{report.Warnings.Count} 条，最多列出 50 条）----------------");
            foreach (var w in report.Warnings.Take(50)) sb.AppendLine("  " + w);
        }
        File.WriteAllText(Path.Combine(outDir, "增生报告.txt"), sb.ToString(), new UTF8Encoding(false));
    }
}
