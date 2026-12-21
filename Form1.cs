using System.Diagnostics;
using DataApp.Core;

namespace DataApp;

public partial class Form1 : Form
{
    private ScanResult? _scan;
    private string _scanSource = "";
    private int _suggestCopies = 10;
    private bool _busy;
    private CancellationTokenSource? _cts;

    public Form1()
    {
        InitializeComponent();
        WireEvents();
        InitDefaults();
    }

    // ------------------------------------------------------------ 初始化

    private void WireEvents()
    {
        chkRotate.CheckedChanged += (_, _) => numRotate.Enabled = chkRotate.Checked;
        chkScale.CheckedChanged += (_, _) => numScale.Enabled = chkScale.Checked;
        chkTranslate.CheckedChanged += (_, _) => numTranslate.Enabled = chkTranslate.Checked;
        chkBrightness.CheckedChanged += (_, _) => numBrightness.Enabled = chkBrightness.Checked;
        chkContrast.CheckedChanged += (_, _) => numContrast.Enabled = chkContrast.Checked;
        chkSaturation.CheckedChanged += (_, _) => numSaturation.Enabled = chkSaturation.Checked;
        chkHue.CheckedChanged += (_, _) => numHue.Enabled = chkHue.Checked;
        chkNoise.CheckedChanged += (_, _) => numNoise.Enabled = chkNoise.Checked;
        chkBlur.CheckedChanged += (_, _) => numBlur.Enabled = chkBlur.Checked;
        chkGrayscale.CheckedChanged += (_, _) => { /* 无数值 */ };
        chkKeepOriginals.CheckedChanged += (_, _) => UpdateSuggestLabel();
    }

    private void InitDefaults()
    {
        chkRotate.Checked = true;
        chkFlipH.Checked = true;
        chkBrightness.Checked = true;
        chkContrast.Checked = true;
        cboTask.SelectedIndex = 0;
        cboFormat.SelectedIndex = 0;
        txtSource.Text = "";
        txtOutput.Text = "";
        UpdateEnabledStates();
        UpdateRatioLabel();
        UpdateSuggestLabel();

        AppendLog("欢迎使用 DataApp —— YOLO 数据集增生工具");
        AppendLog("步骤：1) 选择原始数据集文件夹 → 2) 勾选增强方式 → 3) 选择导出文件夹 → 4) 点「开始增生并导出」");
        AppendLog("提示：可先点「预览增强效果」查看原标注（绿框）与增强后标注（红框）是否同步。");
    }

    private void UpdateEnabledStates()
    {
        numRotate.Enabled = chkRotate.Checked;
        numScale.Enabled = chkScale.Checked;
        numTranslate.Enabled = chkTranslate.Checked;
        numBrightness.Enabled = chkBrightness.Checked;
        numContrast.Enabled = chkContrast.Checked;
        numSaturation.Enabled = chkSaturation.Checked;
        numHue.Enabled = chkHue.Checked;
        numNoise.Enabled = chkNoise.Checked;
        numBlur.Enabled = chkBlur.Checked;
    }

    // ------------------------------------------------------------ 读界面参数

    private AugmentOptions ReadOptions()
    {
        int? seed = null;
        if (int.TryParse(txtSeed.Text.Trim(), out int s)) seed = s;

        return new AugmentOptions
        {
            Rotate = chkRotate.Checked,
            RotateMaxDeg = (float)numRotate.Value,
            FlipHorizontal = chkFlipH.Checked,
            FlipVertical = chkFlipV.Checked,
            Scale = chkScale.Checked,
            ScaleMax = (float)numScale.Value,
            Translate = chkTranslate.Checked,
            TranslateMax = (float)numTranslate.Value,
            Brightness = chkBrightness.Checked,
            BrightnessMax = (float)numBrightness.Value,
            Contrast = chkContrast.Checked,
            ContrastMax = (float)numContrast.Value,
            Saturation = chkSaturation.Checked,
            SaturationMax = (float)numSaturation.Value,
            Hue = chkHue.Checked,
            HueMaxDeg = (float)numHue.Value,
            Grayscale = chkGrayscale.Checked,
            Noise = chkNoise.Checked,
            NoiseMax = (int)numNoise.Value,
            Blur = chkBlur.Checked,
            BlurMaxRadius = (int)numBlur.Value,
            Copies = (int)numCopies.Value,
            KeepOriginals = chkKeepOriginals.Checked,
            TaskType = cboTask.SelectedIndex switch
            {
                1 => YoloTaskType.Detection,
                2 => YoloTaskType.Segmentation,
                _ => YoloTaskType.Auto
            },
            Format = cboFormat.SelectedIndex switch
            {
                1 => OutImageFormat.Jpg,
                2 => OutImageFormat.Png,
                _ => OutImageFormat.Original
            },
            TrainRatio = (double)numTrainPct.Value / 100.0,
            Seed = seed
        };
    }

    private static int SuggestCopies(int imageCount)
    {
        if (imageCount <= 0) return 10;
        if (imageCount <= 20) return 20;
        if (imageCount <= 50) return 15;
        if (imageCount <= 100) return 10;
        if (imageCount <= 300) return 6;
        if (imageCount <= 800) return 4;
        if (imageCount <= 2000) return 2;
        return 1;
    }

    private void UpdateSuggestLabel()
    {
        if (_scan == null || _scan.Items.Count == 0)
        {
            lblSuggest.Text = "建议值：扫描后按样本量给出";
            return;
        }
        int n = _scan.Items.Count;
        _suggestCopies = SuggestCopies(n);
        int copies = (int)numCopies.Value;
        int per = copies + (chkKeepOriginals.Checked ? 1 : 0);
        lblSuggest.Text = $"建议值：{_suggestCopies} 张/张原图（当前设置将导出约 {n * per} 张图）";
    }

    private void UpdateRatioLabel()
    {
        int val = 100 - (int)numTrainPct.Value;
        lblValPct.Text = $"验证集 {val}%";
    }

    // ------------------------------------------------------------ 日志

    private void AppendLog(string msg)
    {
        if (InvokeRequired) { BeginInvoke(new Action<string>(AppendLog), msg); return; }
        txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {msg}{Environment.NewLine}");
    }

    // ------------------------------------------------------------ 浏览

    private void btnBrowseSource_Click(object? sender, EventArgs e)
    {
        using var dlg = new FolderBrowserDialog
        {
            Description = "选择原始数据集文件夹（图片与标注文件所在目录，可包含子文件夹）",
            UseDescriptionForTitle = true,
            ShowNewFolderButton = false
        };
        if (Directory.Exists(txtSource.Text)) dlg.SelectedPath = txtSource.Text;
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        txtSource.Text = dlg.SelectedPath;
        var cf = DatasetScanner.FindClassesFile(dlg.SelectedPath);
        txtClasses.Text = cf ?? "";
        _ = ScanSourceAsync();
    }

    private void btnBrowseClasses_Click(object? sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog
        {
            Title = "选择类别文件（classes.txt / data.yaml 等）",
            Filter = "类别文件 (*.txt;*.yaml;*.yml)|*.txt;*.yaml;*.yml|所有文件 (*.*)|*.*"
        };
        if (txtClasses.Text.Length > 0)
        {
            try { dlg.InitialDirectory = Path.GetDirectoryName(Path.GetFullPath(txtClasses.Text)); } catch { }
        }
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        txtClasses.Text = dlg.FileName;
        if (Directory.Exists(txtSource.Text)) _ = ScanSourceAsync();
    }

    private void btnBrowseOutput_Click(object? sender, EventArgs e)
    {
        using var dlg = new FolderBrowserDialog
        {
            Description = "选择导出文件夹（建议选一个空文件夹）",
            UseDescriptionForTitle = true,
            ShowNewFolderButton = true
        };
        if (Directory.Exists(txtOutput.Text)) dlg.SelectedPath = txtOutput.Text;
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        txtOutput.Text = dlg.SelectedPath;
    }

    // ------------------------------------------------------------ 扫描

    private async void btnScan_Click(object? sender, EventArgs e)
    {
        await ScanSourceAsync();
    }

    private async Task<bool> ScanSourceAsync()
    {
        if (_busy) return false;
        string src = txtSource.Text.Trim();
        if (src.Length == 0 || !Directory.Exists(src))
        {
            MessageBox.Show(this, "请先选择有效的原始数据集文件夹。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        SetBusy(true, "正在扫描数据集…");
        lblScanInfo.Text = "正在扫描数据集…";
        string cls = txtClasses.Text.Trim();
        AppendLog($"正在扫描：{src}");
        try
        {
            var scan = await Task.Run(() => DatasetScanner.Scan(src, cls.Length > 0 ? cls : null, m => AppendLog(m)));
            _scan = scan;
            _scanSource = src;
            lblScanInfo.Text = scan.BuildSummary();
            lblDetected.Text = scan.Items.Count == 0
                ? "数据源中未找到图片"
                : $"自动识别：{scan.TaskText}（源数据 {scan.WithLabel} 张有标注）";
            AppendLog("扫描完成：" + scan.BuildSummary());
            if (scan.WithoutLabel > 0 && scan.WithLabel == 0 && scan.Items.Count > 0)
                AppendLog("警告：所有图片都没有找到标注文件（同目录同名 .txt/.json 或同级 labels 目录），导出后标注将为空。");
            UpdateSuggestLabel();
            return scan.Items.Count > 0;
        }
        catch (Exception ex)
        {
            AppendLog("扫描失败：" + ex.Message);
            MessageBox.Show(this, "扫描失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async Task<ScanResult?> EnsureScanAsync()
    {
        string src = txtSource.Text.Trim();
        if (_scan != null && string.Equals(_scanSource, src, StringComparison.OrdinalIgnoreCase) && _scan.Items.Count > 0)
            return _scan;
        if (!await ScanSourceAsync()) return null;
        return _scan;
    }

    private void SetBusy(bool busy, string? status = null)
    {
        _busy = busy;
        btnStart.Enabled = !busy;
        btnScan.Enabled = !busy;
        btnPreview.Enabled = !busy;
        btnBrowseSource.Enabled = !busy;
        btnBrowseClasses.Enabled = !busy;
        btnBrowseOutput.Enabled = !busy;
        btnCancel.Enabled = busy;
        UseWaitCursor = busy;
        if (status != null) lblStatus.Text = status;
    }

    // ------------------------------------------------------------ 建议值 / 比例

    private void btnApplySuggest_Click(object? sender, EventArgs e)
    {
        if (_scan == null || _scan.Items.Count == 0)
        {
            MessageBox.Show(this, "请先扫描数据集，再套用建议值。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        int copies = SuggestCopies(_scan.Items.Count);
        numCopies.Value = Math.Clamp(copies, (int)numCopies.Minimum, (int)numCopies.Maximum);
        UpdateSuggestLabel();
        AppendLog($"已套用建议值：每张原图增生 {copies} 张（源图 {_scan.Items.Count} 张）");
    }

    private void numCopies_ValueChanged(object? sender, EventArgs e)
    {
        UpdateSuggestLabel();
    }

    private void numTrainPct_ValueChanged(object? sender, EventArgs e)
    {
        UpdateRatioLabel();
    }

    // ------------------------------------------------------------ 预览

    private async void btnPreview_Click(object? sender, EventArgs e)
    {
        if (_busy) return;
        var scan = await EnsureScanAsync();
        if (scan == null) return;

        var candidates = scan.Items.Where(i => i.Label != null && i.Label.Objects.Count > 0).ToList();
        if (candidates.Count == 0) candidates = scan.Items.Where(i => i.Label != null).ToList();
        if (candidates.Count == 0) candidates = scan.Items;
        if (candidates.Count == 0) { MessageBox.Show(this, "没有可预览的图片。", "提示"); return; }

        var item = candidates[Random.Shared.Next(candidates.Count)];
        var opt = ReadOptions();
        var task = ResolveTask(scan, opt);

        using var frm = new PreviewForm(item, opt, task, scan.Book.Names, 8);
        frm.ShowDialog(this);
    }

    private static YoloTaskType ResolveTask(ScanResult scan, AugmentOptions opt)
    {
        if (opt.TaskType != YoloTaskType.Auto) return opt.TaskType;
        return scan.DetectedTask == YoloTaskType.Auto ? YoloTaskType.Detection : scan.DetectedTask;
    }

    // ------------------------------------------------------------ 开始导出

    private async void btnStart_Click(object? sender, EventArgs e)
    {
        if (_busy) return;

        string src = txtSource.Text.Trim();
        if (src.Length == 0 || !Directory.Exists(src))
        {
            MessageBox.Show(this, "请先选择有效的原始数据集文件夹。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        string outDir = txtOutput.Text.Trim();
        if (outDir.Length == 0)
        {
            MessageBox.Show(this, "请先选择导出文件夹。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        string fullOut, fullSrc;
        try
        {
            fullOut = Path.GetFullPath(outDir);
            fullSrc = Path.GetFullPath(src);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "路径无效：" + ex.Message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (string.Equals(fullOut.TrimEnd('\\', '/'), fullSrc.TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase)
            || fullOut.StartsWith(fullSrc.TrimEnd('\\', '/') + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show(this, "导出文件夹不能是数据源文件夹本身或其子文件夹，请另选一个目录（例如 D:\\yolo_dataset）。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var opt = ReadOptions();
        if (!opt.KeepOriginals && opt.Copies <= 0)
        {
            MessageBox.Show(this, "未保留原图且增生数量为 0，将没有任何内容可导出。请把增生数量设为大于 0，或勾选「保留原图」。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var scan = await EnsureScanAsync();
        if (scan == null) return;

        // 如果导出目录里已有上次导出的内容，先确认
        var staleDirs = new[]
        {
            Path.Combine(fullOut, "images", "train"), Path.Combine(fullOut, "images", "val"),
            Path.Combine(fullOut, "labels", "train"), Path.Combine(fullOut, "labels", "val")
        };
        int stale = staleDirs.Where(Directory.Exists).Sum(d => { try { return Directory.GetFiles(d).Length; } catch { return 0; } });
        if (stale > 0)
        {
            var r = MessageBox.Show(this,
                $"导出目录中已有上次导出的 {stale} 个文件。\n继续将先清空其中的 images/train、images/val、labels/train、labels/val 旧文件（不会动其他文件）。\n\n是否继续？",
                "确认覆盖", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (r != DialogResult.OK) return;
        }

        try
        {
            Directory.CreateDirectory(fullOut);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "无法创建导出文件夹：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        int perItem = opt.Copies + (opt.KeepOriginals ? 1 : 0);
        int totalFiles = scan.Items.Count * perItem;
        progressBar.Style = ProgressBarStyle.Continuous;
        progressBar.Maximum = Math.Max(1, totalFiles);
        progressBar.Value = 0;

        _cts = new CancellationTokenSource();
        SetBusy(true, "准备开始…");

        AppendLog("────────────── 开始增生导出 ──────────────");
        AppendLog($"数据源：{src}");
        AppendLog($"导出目录：{fullOut}");
        AppendLog(opt.Describe(ResolveTask(scan, opt)));

        var progress = new Progress<ProgressInfo>(p =>
        {
            progressBar.Value = Math.Clamp(p.Done, 0, progressBar.Maximum);
            lblStatus.Text = $"{p.Done}/{p.Total}  {p.Message}";
        });
        var logProg = new Progress<string>(AppendLog);

        try
        {
            var ct = _cts.Token;
            var report = await Task.Run(() => DatasetExporter.Export(scan, opt, fullOut, progress, logProg, ct));

            progressBar.Value = progressBar.Maximum;
            lblStatus.Text = $"完成：导出 {report.FilesWritten} 个文件（{report.Seconds:0.0} 秒）";
            AppendLog($"完成！导出图片 {report.FilesWritten} 个，目标 {report.ObjectsWritten} 个，越界丢弃 {report.ObjectsDropped} 个，失败 {report.Failed} 个，耗时 {report.Seconds:0.0} 秒");
            AppendLog($"目录结构：{Path.Combine(fullOut, "images", "train")} 等；data.yaml 已生成，可直接用于 ultralytics YOLO 训练");
            if (report.Warnings.Count > 0) AppendLog($"有 {report.Warnings.Count} 条警告，详见导出目录下的「增生报告.txt」");

            string msg = $"增生导出完成！\n\n" +
                         $"源图：{report.SourceImages} 张（训练集 {report.TrainImages} / 验证集 {report.ValImages}）\n" +
                         $"导出图片：{report.FilesWritten} 个\n" +
                         $"导出标注目标：{report.ObjectsWritten} 个\n" +
                         $"越界丢弃目标：{report.ObjectsDropped} 个\n" +
                         $"失败：{report.Failed} 个\n" +
                         $"耗时：{report.Seconds:0.0} 秒\n\n" +
                         $"输出目录：\n{fullOut}\n\n是否打开输出目录？";
            var ans = MessageBox.Show(this, msg, "完成", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (ans == DialogResult.Yes) OpenFolder(fullOut);
        }
        catch (OperationCanceledException)
        {
            lblStatus.Text = "已取消";
            AppendLog("已取消导出。已写入的部分文件会留在导出目录中。");
        }
        catch (Exception ex)
        {
            lblStatus.Text = "导出失败";
            AppendLog("导出失败：" + ex.Message);
            MessageBox.Show(this, "导出失败：\n" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _cts?.Dispose();
            _cts = null;
            SetBusy(false);
        }
    }

    private void btnCancel_Click(object? sender, EventArgs e)
    {
        if (_cts != null && !_cts.IsCancellationRequested)
        {
            _cts.Cancel();
            lblStatus.Text = "正在取消…";
            AppendLog("正在取消，请稍候…");
        }
    }

    private static void OpenFolder(string path)
    {
        try
        {
            Process.Start(new ProcessStartInfo("explorer.exe", $"\"{path}\"") { UseShellExecute = true });
        }
        catch { /* 忽略 */ }
    }
}
