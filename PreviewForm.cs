using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using DataApp.Core;

namespace DataApp;

/// <summary>增强效果预览：1 张原图（绿框=原标注） + N 张增强图（红框=变换后的标注）</summary>
public partial class PreviewForm : Form
{
    private readonly ImageItem _item;
    private readonly AugmentOptions _opt;
    private readonly YoloTaskType _task;
    private readonly IReadOnlyList<string> _classNames;
    private readonly int _count;
    private readonly List<Bitmap> _bitmaps = new();
    private bool _busy;

    public PreviewForm(ImageItem item, AugmentOptions opt, YoloTaskType task, IReadOnlyList<string> classNames, int count = 8)
    {
        InitializeComponent();
        _item = item;
        _opt = opt.Clone();
        _task = task == YoloTaskType.Auto ? YoloTaskType.Detection : task;
        _classNames = classNames;
        _count = count;

        lblTitle.Text = $"预览：{Path.GetFileName(item.ImagePath)}（{item.ImageWidth}×{item.ImageHeight}）    绿框 = 原标注    红框 = 变换后的标注    任务：{(_task == YoloTaskType.Segmentation ? "实例分割" : "目标检测")}";
        Shown += async (_, _) => await BuildAsync();
        FormClosed += (_, _) =>
        {
            foreach (var b in _bitmaps) b.Dispose();
            _bitmaps.Clear();
        };
    }

    private async void btnRefresh_Click(object? sender, EventArgs e)
    {
        await BuildAsync();
    }

    private void btnClose_Click(object? sender, EventArgs e)
    {
        Close();
    }

    private async Task BuildAsync()
    {
        if (_busy) return;
        _busy = true;
        btnRefresh.Enabled = false;
        flow.SuspendLayout();
        flow.Controls.Clear();
        foreach (var b in _bitmaps) b.Dispose();
        _bitmaps.Clear();
        flow.ResumeLayout();
        lblStatus.Text = "正在生成预览…";

        var item = _item;
        var opt = _opt;
        var task = _task;
        var names = _classNames;
        int count = _count;
        var seed = opt.Seed ?? Environment.TickCount;

        try
        {
            var cards = await Task.Run(() => Generate(item, opt, task, names, count, seed));
            flow.SuspendLayout();
            foreach (var (title, bmp) in cards)
            {
                _bitmaps.Add(bmp);
                flow.Controls.Add(MakeCard(title, bmp));
            }
            flow.ResumeLayout();
            lblStatus.Text = $"已生成 {cards.Count} 张预览（原图 1 张 + 增强 {count} 张），随机种子 {seed}";
        }
        catch (Exception ex)
        {
            lblStatus.Text = "预览生成失败：" + ex.Message;
        }
        finally
        {
            _busy = false;
            btnRefresh.Enabled = true;
        }
    }

    private static List<(string Title, Bitmap Bmp)> Generate(ImageItem item, AugmentOptions opt, YoloTaskType task,
        IReadOnlyList<string> names, int count, int seed)
    {
        var list = new List<(string, Bitmap)>();
        using var src = DatasetExporter.LoadBitmap(item.ImagePath);
        var objects = item.Label?.Objects ?? new List<YoloObject>();

        list.Add(($"原图（{item.ImageWidth}×{item.ImageHeight}，绿框 = 原标注）", WithOverlay(src, objects, Color.Lime, task, names)));

        for (int k = 1; k <= count; k++)
        {
            var rnd = new Random(unchecked(seed * 397 + k * 7919));
            if (opt.AnyAugment)
            {
                using var res = ImageAugmenter.Apply(src, opt, rnd);
                var (kept, dropped) = LabelTransformer.Transform(objects, res.Plan.Matrix, src.Width, src.Height, res.Image.Width, res.Image.Height);
                var bmp = WithOverlay(res.Image, kept, Color.Red, task, names);
                string title = $"增强 {k}：{res.Summary}（{res.Image.Width}×{res.Image.Height}）" + (dropped > 0 ? $"，丢弃越界目标 {dropped}" : "");
                list.Add((title, bmp));
            }
            else
            {
                var bmp = WithOverlay(src, objects, Color.Red, task, names);
                list.Add(($"复制 {k}（未勾选任何增强方式）", bmp));
            }
        }
        return list;
    }

    private static Bitmap WithOverlay(Bitmap img, IReadOnlyList<YoloObject> objects, Color color, YoloTaskType task,
        IReadOnlyList<string> names)
    {
        var bmp = new Bitmap(img.Width, img.Height, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(bmp))
        {
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.DrawImage(img, new Rectangle(0, 0, img.Width, img.Height), 0, 0, img.Width, img.Height, GraphicsUnit.Pixel);

            float scale = Math.Max(1f, Math.Min(img.Width, img.Height) / 500f);
            using var pen = new Pen(color, 2f * scale) { LineJoin = LineJoin.Round };
            using var brush = new SolidBrush(color);
            using var bg = new SolidBrush(Color.FromArgb(150, 0, 0, 0));
            using var font = new Font("微软雅黑", 7.5f * Math.Min(2f, scale));

            foreach (var o in objects)
            {
                if (o.Points.Count == 0) continue;
                var pts = new PointF[o.Points.Count];
                for (int i = 0; i < pts.Length; i++)
                    pts[i] = new PointF(o.Points[i].X * img.Width, o.Points[i].Y * img.Height);

                RectangleF box;
                if (task == YoloTaskType.Segmentation)
                {
                    if (pts.Length < 3) continue;
                    g.DrawPolygon(pen, pts);
                    var b = o.Bounds();
                    box = new RectangleF(b.X * img.Width, b.Y * img.Height, b.Width * img.Width, b.Height * img.Height);
                }
                else
                {
                    var b = o.Bounds();
                    box = new RectangleF(b.X * img.Width, b.Y * img.Height, b.Width * img.Width, b.Height * img.Height);
                    g.DrawRectangle(pen, box.X, box.Y, box.Width, box.Height);
                }

                string name = o.ClassId >= 0 && o.ClassId < names.Count ? names[o.ClassId] : $"cls{o.ClassId}";
                var size = g.MeasureString(name, font);
                float tx = Math.Clamp(box.X, 0, Math.Max(0, img.Width - size.Width));
                float ty = box.Y - size.Height - 1;
                if (ty < 0) ty = Math.Min(box.Y + 1, Math.Max(0, img.Height - size.Height));
                g.FillRectangle(bg, tx, ty, size.Width, size.Height);
                g.DrawString(name, font, brush, tx, ty);
            }
        }
        return bmp;
    }

    private static Panel MakeCard(string title, Bitmap bmp)
    {
        var card = new Panel
        {
            Width = 342,
            Height = 322,
            Margin = new Padding(8),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };
        var pb = new PictureBox
        {
            Location = new Point(6, 6),
            Size = new Size(328, 272),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.FromArgb(32, 32, 32),
            Image = bmp
        };
        var lbl = new Label
        {
            Location = new Point(6, 282),
            Size = new Size(328, 34),
            Text = title,
            AutoEllipsis = true,
            Font = new Font("微软雅黑", 8.5f),
            TextAlign = ContentAlignment.MiddleLeft
        };
        card.Controls.Add(pb);
        card.Controls.Add(lbl);
        return card;
    }
}
