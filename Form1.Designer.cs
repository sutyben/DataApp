#nullable disable
namespace DataApp;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.root = new System.Windows.Forms.TableLayoutPanel();
        this.grpSource = new System.Windows.Forms.GroupBox();
        this.tlpSource = new System.Windows.Forms.TableLayoutPanel();
        this.lblSource = new System.Windows.Forms.Label();
        this.txtSource = new System.Windows.Forms.TextBox();
        this.btnBrowseSource = new System.Windows.Forms.Button();
        this.lblClasses = new System.Windows.Forms.Label();
        this.txtClasses = new System.Windows.Forms.TextBox();
        this.btnBrowseClasses = new System.Windows.Forms.Button();
        this.btnScan = new System.Windows.Forms.Button();
        this.lblScanInfo = new System.Windows.Forms.Label();
        this.grpAug = new System.Windows.Forms.GroupBox();
        this.tlpAug = new System.Windows.Forms.TableLayoutPanel();
        this.chkRotate = new System.Windows.Forms.CheckBox();
        this.numRotate = new System.Windows.Forms.NumericUpDown();
        this.lblRotateUnit = new System.Windows.Forms.Label();
        this.chkFlipH = new System.Windows.Forms.CheckBox();
        this.chkFlipV = new System.Windows.Forms.CheckBox();
        this.chkScale = new System.Windows.Forms.CheckBox();
        this.numScale = new System.Windows.Forms.NumericUpDown();
        this.lblScaleUnit = new System.Windows.Forms.Label();
        this.chkTranslate = new System.Windows.Forms.CheckBox();
        this.numTranslate = new System.Windows.Forms.NumericUpDown();
        this.lblTranslateUnit = new System.Windows.Forms.Label();
        this.chkBrightness = new System.Windows.Forms.CheckBox();
        this.numBrightness = new System.Windows.Forms.NumericUpDown();
        this.lblBrightnessUnit = new System.Windows.Forms.Label();
        this.chkContrast = new System.Windows.Forms.CheckBox();
        this.numContrast = new System.Windows.Forms.NumericUpDown();
        this.lblContrastUnit = new System.Windows.Forms.Label();
        this.chkSaturation = new System.Windows.Forms.CheckBox();
        this.numSaturation = new System.Windows.Forms.NumericUpDown();
        this.lblSaturationUnit = new System.Windows.Forms.Label();
        this.chkHue = new System.Windows.Forms.CheckBox();
        this.numHue = new System.Windows.Forms.NumericUpDown();
        this.lblHueUnit = new System.Windows.Forms.Label();
        this.chkGrayscale = new System.Windows.Forms.CheckBox();
        this.chkNoise = new System.Windows.Forms.CheckBox();
        this.numNoise = new System.Windows.Forms.NumericUpDown();
        this.lblNoiseUnit = new System.Windows.Forms.Label();
        this.chkBlur = new System.Windows.Forms.CheckBox();
        this.numBlur = new System.Windows.Forms.NumericUpDown();
        this.lblBlurUnit = new System.Windows.Forms.Label();
        this.pnlAugBottom = new System.Windows.Forms.FlowLayoutPanel();
        this.btnPreview = new System.Windows.Forms.Button();
        this.chkKeepOriginals = new System.Windows.Forms.CheckBox();
        this.lblSeed = new System.Windows.Forms.Label();
        this.txtSeed = new System.Windows.Forms.TextBox();
        this.grpExport = new System.Windows.Forms.GroupBox();
        this.tlpExport = new System.Windows.Forms.TableLayoutPanel();
        this.lblCopies = new System.Windows.Forms.Label();
        this.numCopies = new System.Windows.Forms.NumericUpDown();
        this.lblSuggest = new System.Windows.Forms.Label();
        this.btnApplySuggest = new System.Windows.Forms.Button();
        this.lblTask = new System.Windows.Forms.Label();
        this.cboTask = new System.Windows.Forms.ComboBox();
        this.lblDetected = new System.Windows.Forms.Label();
        this.lblOutput = new System.Windows.Forms.Label();
        this.txtOutput = new System.Windows.Forms.TextBox();
        this.btnBrowseOutput = new System.Windows.Forms.Button();
        this.lblRatio = new System.Windows.Forms.Label();
        this.numTrainPct = new System.Windows.Forms.NumericUpDown();
        this.lblValPct = new System.Windows.Forms.Label();
        this.lblFormat = new System.Windows.Forms.Label();
        this.cboFormat = new System.Windows.Forms.ComboBox();
        this.pnlBottom = new System.Windows.Forms.Panel();
        this.btnStart = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.Button();
        this.progressBar = new System.Windows.Forms.ProgressBar();
        this.lblStatus = new System.Windows.Forms.Label();
        this.txtLog = new System.Windows.Forms.TextBox();
        this.root.SuspendLayout();
        this.grpSource.SuspendLayout();
        this.tlpSource.SuspendLayout();
        this.grpAug.SuspendLayout();
        this.tlpAug.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numRotate)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numScale)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numTranslate)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numBrightness)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numContrast)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numSaturation)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numHue)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numNoise)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numBlur)).BeginInit();
        this.pnlAugBottom.SuspendLayout();
        this.grpExport.SuspendLayout();
        this.tlpExport.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numCopies)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numTrainPct)).BeginInit();
        this.pnlBottom.SuspendLayout();
        this.SuspendLayout();
        // 
        // root
        // 
        this.root.ColumnCount = 1;
        this.root.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.root.Controls.Add(this.grpSource, 0, 0);
        this.root.Controls.Add(this.grpAug, 0, 1);
        this.root.Controls.Add(this.grpExport, 0, 2);
        this.root.Controls.Add(this.pnlBottom, 0, 3);
        this.root.Controls.Add(this.txtLog, 0, 4);
        this.root.Dock = System.Windows.Forms.DockStyle.Fill;
        this.root.Location = new System.Drawing.Point(0, 0);
        this.root.Name = "root";
        this.root.Padding = new System.Windows.Forms.Padding(10, 8, 10, 10);
        this.root.RowCount = 5;
        this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.root.Size = new System.Drawing.Size(1130, 880);
        this.root.TabIndex = 0;
        // 
        // grpSource
        // 
        this.grpSource.AutoSize = true;
        this.grpSource.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        this.grpSource.Controls.Add(this.tlpSource);
        this.grpSource.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpSource.Location = new System.Drawing.Point(13, 11);
        this.grpSource.Name = "grpSource";
        this.grpSource.Padding = new System.Windows.Forms.Padding(8, 4, 8, 6);
        this.grpSource.Size = new System.Drawing.Size(1104, 120);
        this.grpSource.TabIndex = 0;
        this.grpSource.TabStop = false;
        this.grpSource.Text = "1. 数据源（原始图片 + 标注文件，支持 YOLO txt 与 LabelMe / X-AnyLabeling JSON）";
        // 
        // tlpSource
        // 
        this.tlpSource.AutoSize = true;
        this.tlpSource.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        this.tlpSource.ColumnCount = 4;
        this.tlpSource.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
        this.tlpSource.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpSource.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
        this.tlpSource.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
        this.tlpSource.Controls.Add(this.lblSource, 0, 0);
        this.tlpSource.Controls.Add(this.txtSource, 1, 0);
        this.tlpSource.SetColumnSpan(this.txtSource, 2);
        this.tlpSource.Controls.Add(this.btnBrowseSource, 3, 0);
        this.tlpSource.Controls.Add(this.lblClasses, 0, 1);
        this.tlpSource.Controls.Add(this.txtClasses, 1, 1);
        this.tlpSource.SetColumnSpan(this.txtClasses, 2);
        this.tlpSource.Controls.Add(this.btnBrowseClasses, 3, 1);
        this.tlpSource.Controls.Add(this.btnScan, 0, 2);
        this.tlpSource.Controls.Add(this.lblScanInfo, 1, 2);
        this.tlpSource.SetColumnSpan(this.lblScanInfo, 3);
        this.tlpSource.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpSource.Location = new System.Drawing.Point(8, 24);
        this.tlpSource.Name = "tlpSource";
        this.tlpSource.RowCount = 3;
        this.tlpSource.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpSource.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpSource.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpSource.Size = new System.Drawing.Size(1088, 90);
        this.tlpSource.TabIndex = 0;
        // 
        // lblSource
        // 
        this.lblSource.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblSource.AutoSize = true;
        this.lblSource.Location = new System.Drawing.Point(3, 8);
        this.lblSource.Name = "lblSource";
        this.lblSource.Size = new System.Drawing.Size(98, 17);
        this.lblSource.TabIndex = 0;
        this.lblSource.Text = "原始数据集文件夹：";
        // 
        // txtSource
        // 
        this.txtSource.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
        this.txtSource.Location = new System.Drawing.Point(140, 4);
        this.txtSource.Name = "txtSource";
        this.txtSource.Size = new System.Drawing.Size(778, 25);
        this.txtSource.TabIndex = 1;
        // 
        // btnBrowseSource
        // 
        this.btnBrowseSource.Anchor = System.Windows.Forms.AnchorStyles.Right;
        this.btnBrowseSource.Location = new System.Drawing.Point(925, 3);
        this.btnBrowseSource.Name = "btnBrowseSource";
        this.btnBrowseSource.Size = new System.Drawing.Size(100, 28);
        this.btnBrowseSource.TabIndex = 2;
        this.btnBrowseSource.Text = "浏览...";
        this.btnBrowseSource.UseVisualStyleBackColor = true;
        this.btnBrowseSource.Click += new System.EventHandler(this.btnBrowseSource_Click);
        // 
        // lblClasses
        // 
        this.lblClasses.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblClasses.AutoSize = true;
        this.lblClasses.Location = new System.Drawing.Point(3, 40);
        this.lblClasses.Name = "lblClasses";
        this.lblClasses.Size = new System.Drawing.Size(131, 17);
        this.lblClasses.TabIndex = 3;
        this.lblClasses.Text = "类别文件（可选，自动查找）：";
        // 
        // txtClasses
        // 
        this.txtClasses.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
        this.txtClasses.Location = new System.Drawing.Point(140, 36);
        this.txtClasses.Name = "txtClasses";
        this.txtClasses.PlaceholderText = "留空则自动在数据源目录及上级目录查找 classes.txt / class.txt / data.yaml";
        this.txtClasses.Size = new System.Drawing.Size(778, 25);
        this.txtClasses.TabIndex = 4;
        // 
        // btnBrowseClasses
        // 
        this.btnBrowseClasses.Anchor = System.Windows.Forms.AnchorStyles.Right;
        this.btnBrowseClasses.Location = new System.Drawing.Point(925, 35);
        this.btnBrowseClasses.Name = "btnBrowseClasses";
        this.btnBrowseClasses.Size = new System.Drawing.Size(100, 28);
        this.btnBrowseClasses.TabIndex = 5;
        this.btnBrowseClasses.Text = "浏览...";
        this.btnBrowseClasses.UseVisualStyleBackColor = true;
        this.btnBrowseClasses.Click += new System.EventHandler(this.btnBrowseClasses_Click);
        // 
        // btnScan
        // 
        this.btnScan.Location = new System.Drawing.Point(3, 64);
        this.btnScan.Name = "btnScan";
        this.btnScan.Size = new System.Drawing.Size(120, 30);
        this.btnScan.TabIndex = 6;
        this.btnScan.Text = "扫描数据集";
        this.btnScan.UseVisualStyleBackColor = true;
        this.btnScan.Click += new System.EventHandler(this.btnScan_Click);
        // 
        // lblScanInfo
        // 
        this.lblScanInfo.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblScanInfo.AutoSize = true;
        this.lblScanInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
        this.lblScanInfo.Location = new System.Drawing.Point(140, 71);
        this.lblScanInfo.Name = "lblScanInfo";
        this.lblScanInfo.Size = new System.Drawing.Size(131, 17);
        this.lblScanInfo.TabIndex = 7;
        this.lblScanInfo.Text = "尚未扫描数据集";
        // 
        // grpAug
        // 
        this.grpAug.AutoSize = true;
        this.grpAug.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        this.grpAug.Controls.Add(this.tlpAug);
        this.grpAug.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpAug.Location = new System.Drawing.Point(13, 137);
        this.grpAug.Name = "grpAug";
        this.grpAug.Padding = new System.Windows.Forms.Padding(8, 4, 8, 6);
        this.grpAug.Size = new System.Drawing.Size(1104, 230);
        this.grpAug.TabIndex = 1;
        this.grpAug.TabStop = false;
        this.grpAug.Text = "2. 增强方式（每项单独勾选，右侧为该方式的随机幅度上限）";
        // 
        // tlpAug
        // 
        this.tlpAug.AutoSize = true;
        this.tlpAug.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        this.tlpAug.ColumnCount = 6;
        this.tlpAug.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
        this.tlpAug.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
        this.tlpAug.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
        this.tlpAug.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
        this.tlpAug.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
        this.tlpAug.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpAug.Controls.Add(this.chkRotate, 0, 0);
        this.tlpAug.Controls.Add(this.numRotate, 1, 0);
        this.tlpAug.Controls.Add(this.lblRotateUnit, 2, 0);
        this.tlpAug.Controls.Add(this.chkFlipH, 3, 0);
        this.tlpAug.Controls.Add(this.chkFlipV, 0, 1);
        this.tlpAug.Controls.Add(this.chkScale, 3, 1);
        this.tlpAug.Controls.Add(this.numScale, 4, 1);
        this.tlpAug.Controls.Add(this.lblScaleUnit, 5, 1);
        this.tlpAug.Controls.Add(this.chkTranslate, 0, 2);
        this.tlpAug.Controls.Add(this.numTranslate, 1, 2);
        this.tlpAug.Controls.Add(this.lblTranslateUnit, 2, 2);
        this.tlpAug.Controls.Add(this.chkBrightness, 3, 2);
        this.tlpAug.Controls.Add(this.numBrightness, 4, 2);
        this.tlpAug.Controls.Add(this.lblBrightnessUnit, 5, 2);
        this.tlpAug.Controls.Add(this.chkContrast, 0, 3);
        this.tlpAug.Controls.Add(this.numContrast, 1, 3);
        this.tlpAug.Controls.Add(this.lblContrastUnit, 2, 3);
        this.tlpAug.Controls.Add(this.chkSaturation, 3, 3);
        this.tlpAug.Controls.Add(this.numSaturation, 4, 3);
        this.tlpAug.Controls.Add(this.lblSaturationUnit, 5, 3);
        this.tlpAug.Controls.Add(this.chkHue, 0, 4);
        this.tlpAug.Controls.Add(this.numHue, 1, 4);
        this.tlpAug.Controls.Add(this.lblHueUnit, 2, 4);
        this.tlpAug.Controls.Add(this.chkGrayscale, 3, 4);
        this.tlpAug.Controls.Add(this.chkNoise, 0, 5);
        this.tlpAug.Controls.Add(this.numNoise, 1, 5);
        this.tlpAug.Controls.Add(this.lblNoiseUnit, 2, 5);
        this.tlpAug.Controls.Add(this.chkBlur, 3, 5);
        this.tlpAug.Controls.Add(this.numBlur, 4, 5);
        this.tlpAug.Controls.Add(this.lblBlurUnit, 5, 5);
        this.tlpAug.Controls.Add(this.pnlAugBottom, 0, 6);
        this.tlpAug.SetColumnSpan(this.pnlAugBottom, 6);
        this.tlpAug.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpAug.Location = new System.Drawing.Point(8, 24);
        this.tlpAug.Name = "tlpAug";
        this.tlpAug.RowCount = 7;
        this.tlpAug.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpAug.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpAug.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpAug.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpAug.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpAug.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpAug.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpAug.Size = new System.Drawing.Size(1088, 200);
        this.tlpAug.TabIndex = 0;
        // 
        // chkRotate
        // 
        this.chkRotate.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.chkRotate.AutoSize = true;
        this.chkRotate.Location = new System.Drawing.Point(3, 3);
        this.chkRotate.Name = "chkRotate";
        this.chkRotate.Size = new System.Drawing.Size(122, 21);
        this.chkRotate.TabIndex = 0;
        this.chkRotate.Text = "旋转（扩边不变形）";
        this.chkRotate.UseVisualStyleBackColor = true;
        // 
        // numRotate
        // 
        this.numRotate.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.numRotate.DecimalPlaces = 0;
        this.numRotate.Increment = new decimal(new int[] { 1, 0, 0, 0 });
        this.numRotate.Location = new System.Drawing.Point(160, 1);
        this.numRotate.Maximum = new decimal(new int[] { 180, 0, 0, 0 });
        this.numRotate.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.numRotate.Name = "numRotate";
        this.numRotate.Size = new System.Drawing.Size(70, 25);
        this.numRotate.TabIndex = 1;
        this.numRotate.Value = new decimal(new int[] { 15, 0, 0, 0 });
        // 
        // lblRotateUnit
        // 
        this.lblRotateUnit.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblRotateUnit.AutoSize = true;
        this.lblRotateUnit.Location = new System.Drawing.Point(236, 5);
        this.lblRotateUnit.Margin = new System.Windows.Forms.Padding(3, 0, 24, 0);
        this.lblRotateUnit.Name = "lblRotateUnit";
        this.lblRotateUnit.Size = new System.Drawing.Size(44, 17);
        this.lblRotateUnit.TabIndex = 2;
        this.lblRotateUnit.Text = "± 度";
        // 
        // chkFlipH
        // 
        this.chkFlipH.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.chkFlipH.AutoSize = true;
        this.chkFlipH.Location = new System.Drawing.Point(310, 3);
        this.chkFlipH.Name = "chkFlipH";
        this.chkFlipH.Size = new System.Drawing.Size(75, 21);
        this.chkFlipH.TabIndex = 3;
        this.chkFlipH.Text = "水平翻转";
        this.chkFlipH.UseVisualStyleBackColor = true;
        // 
        // chkFlipV
        // 
        this.chkFlipV.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.chkFlipV.AutoSize = true;
        this.chkFlipV.Location = new System.Drawing.Point(3, 29);
        this.chkFlipV.Name = "chkFlipV";
        this.chkFlipV.Size = new System.Drawing.Size(75, 21);
        this.chkFlipV.TabIndex = 4;
        this.chkFlipV.Text = "垂直翻转";
        this.chkFlipV.UseVisualStyleBackColor = true;
        // 
        // chkScale
        // 
        this.chkScale.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.chkScale.AutoSize = true;
        this.chkScale.Location = new System.Drawing.Point(310, 29);
        this.chkScale.Name = "chkScale";
        this.chkScale.Size = new System.Drawing.Size(51, 21);
        this.chkScale.TabIndex = 5;
        this.chkScale.Text = "缩放";
        this.chkScale.UseVisualStyleBackColor = true;
        // 
        // numScale
        // 
        this.numScale.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.numScale.DecimalPlaces = 2;
        this.numScale.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
        this.numScale.Location = new System.Drawing.Point(367, 27);
        this.numScale.Maximum = new decimal(new int[] { 9, 0, 0, 65536 });
        this.numScale.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
        this.numScale.Name = "numScale";
        this.numScale.Size = new System.Drawing.Size(70, 25);
        this.numScale.TabIndex = 6;
        this.numScale.Value = new decimal(new int[] { 15, 0, 0, 131072 });
        // 
        // lblScaleUnit
        // 
        this.lblScaleUnit.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblScaleUnit.AutoSize = true;
        this.lblScaleUnit.Location = new System.Drawing.Point(443, 31);
        this.lblScaleUnit.Name = "lblScaleUnit";
        this.lblScaleUnit.Size = new System.Drawing.Size(50, 17);
        this.lblScaleUnit.TabIndex = 7;
        this.lblScaleUnit.Text = "± 比例";
        // 
        // chkTranslate
        // 
        this.chkTranslate.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.chkTranslate.AutoSize = true;
        this.chkTranslate.Location = new System.Drawing.Point(3, 55);
        this.chkTranslate.Name = "chkTranslate";
        this.chkTranslate.Size = new System.Drawing.Size(51, 21);
        this.chkTranslate.TabIndex = 8;
        this.chkTranslate.Text = "平移";
        this.chkTranslate.UseVisualStyleBackColor = true;
        // 
        // numTranslate
        // 
        this.numTranslate.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.numTranslate.DecimalPlaces = 2;
        this.numTranslate.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
        this.numTranslate.Location = new System.Drawing.Point(160, 53);
        this.numTranslate.Maximum = new decimal(new int[] { 45, 0, 0, 131072 });
        this.numTranslate.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
        this.numTranslate.Name = "numTranslate";
        this.numTranslate.Size = new System.Drawing.Size(70, 25);
        this.numTranslate.TabIndex = 9;
        this.numTranslate.Value = new decimal(new int[] { 10, 0, 0, 131072 });
        // 
        // lblTranslateUnit
        // 
        this.lblTranslateUnit.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblTranslateUnit.AutoSize = true;
        this.lblTranslateUnit.Location = new System.Drawing.Point(236, 57);
        this.lblTranslateUnit.Margin = new System.Windows.Forms.Padding(3, 0, 24, 0);
        this.lblTranslateUnit.Name = "lblTranslateUnit";
        this.lblTranslateUnit.Size = new System.Drawing.Size(50, 17);
        this.lblTranslateUnit.TabIndex = 10;
        this.lblTranslateUnit.Text = "± 比例";
        // 
        // chkBrightness
        // 
        this.chkBrightness.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.chkBrightness.AutoSize = true;
        this.chkBrightness.Location = new System.Drawing.Point(310, 55);
        this.chkBrightness.Name = "chkBrightness";
        this.chkBrightness.Size = new System.Drawing.Size(51, 21);
        this.chkBrightness.TabIndex = 11;
        this.chkBrightness.Text = "亮度";
        this.chkBrightness.UseVisualStyleBackColor = true;
        // 
        // numBrightness
        // 
        this.numBrightness.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.numBrightness.DecimalPlaces = 2;
        this.numBrightness.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
        this.numBrightness.Location = new System.Drawing.Point(367, 53);
        this.numBrightness.Maximum = new decimal(new int[] { 8, 0, 0, 65536 });
        this.numBrightness.Minimum = new decimal(new int[] { 5, 0, 0, 131072 });
        this.numBrightness.Name = "numBrightness";
        this.numBrightness.Size = new System.Drawing.Size(70, 25);
        this.numBrightness.TabIndex = 12;
        this.numBrightness.Value = new decimal(new int[] { 25, 0, 0, 131072 });
        // 
        // lblBrightnessUnit
        // 
        this.lblBrightnessUnit.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblBrightnessUnit.AutoSize = true;
        this.lblBrightnessUnit.Location = new System.Drawing.Point(443, 57);
        this.lblBrightnessUnit.Name = "lblBrightnessUnit";
        this.lblBrightnessUnit.Size = new System.Drawing.Size(50, 17);
        this.lblBrightnessUnit.TabIndex = 13;
        this.lblBrightnessUnit.Text = "± 幅度";
        // 
        // chkContrast
        // 
        this.chkContrast.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.chkContrast.AutoSize = true;
        this.chkContrast.Location = new System.Drawing.Point(3, 81);
        this.chkContrast.Name = "chkContrast";
        this.chkContrast.Size = new System.Drawing.Size(63, 21);
        this.chkContrast.TabIndex = 14;
        this.chkContrast.Text = "对比度";
        this.chkContrast.UseVisualStyleBackColor = true;
        // 
        // numContrast
        // 
        this.numContrast.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.numContrast.DecimalPlaces = 2;
        this.numContrast.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
        this.numContrast.Location = new System.Drawing.Point(160, 79);
        this.numContrast.Maximum = new decimal(new int[] { 8, 0, 0, 65536 });
        this.numContrast.Minimum = new decimal(new int[] { 5, 0, 0, 131072 });
        this.numContrast.Name = "numContrast";
        this.numContrast.Size = new System.Drawing.Size(70, 25);
        this.numContrast.TabIndex = 15;
        this.numContrast.Value = new decimal(new int[] { 25, 0, 0, 131072 });
        // 
        // lblContrastUnit
        // 
        this.lblContrastUnit.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblContrastUnit.AutoSize = true;
        this.lblContrastUnit.Location = new System.Drawing.Point(236, 83);
        this.lblContrastUnit.Margin = new System.Windows.Forms.Padding(3, 0, 24, 0);
        this.lblContrastUnit.Name = "lblContrastUnit";
        this.lblContrastUnit.Size = new System.Drawing.Size(50, 17);
        this.lblContrastUnit.TabIndex = 16;
        this.lblContrastUnit.Text = "± 幅度";
        // 
        // chkSaturation
        // 
        this.chkSaturation.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.chkSaturation.AutoSize = true;
        this.chkSaturation.Location = new System.Drawing.Point(310, 81);
        this.chkSaturation.Name = "chkSaturation";
        this.chkSaturation.Size = new System.Drawing.Size(63, 21);
        this.chkSaturation.TabIndex = 17;
        this.chkSaturation.Text = "饱和度";
        this.chkSaturation.UseVisualStyleBackColor = true;
        // 
        // numSaturation
        // 
        this.numSaturation.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.numSaturation.DecimalPlaces = 2;
        this.numSaturation.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
        this.numSaturation.Location = new System.Drawing.Point(367, 79);
        this.numSaturation.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
        this.numSaturation.Minimum = new decimal(new int[] { 5, 0, 0, 131072 });
        this.numSaturation.Name = "numSaturation";
        this.numSaturation.Size = new System.Drawing.Size(70, 25);
        this.numSaturation.TabIndex = 18;
        this.numSaturation.Value = new decimal(new int[] { 30, 0, 0, 131072 });
        // 
        // lblSaturationUnit
        // 
        this.lblSaturationUnit.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblSaturationUnit.AutoSize = true;
        this.lblSaturationUnit.Location = new System.Drawing.Point(443, 83);
        this.lblSaturationUnit.Name = "lblSaturationUnit";
        this.lblSaturationUnit.Size = new System.Drawing.Size(50, 17);
        this.lblSaturationUnit.TabIndex = 19;
        this.lblSaturationUnit.Text = "± 幅度";
        // 
        // chkHue
        // 
        this.chkHue.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.chkHue.AutoSize = true;
        this.chkHue.Location = new System.Drawing.Point(3, 107);
        this.chkHue.Name = "chkHue";
        this.chkHue.Size = new System.Drawing.Size(51, 21);
        this.chkHue.TabIndex = 20;
        this.chkHue.Text = "色相";
        this.chkHue.UseVisualStyleBackColor = true;
        // 
        // numHue
        // 
        this.numHue.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.numHue.DecimalPlaces = 0;
        this.numHue.Increment = new decimal(new int[] { 5, 0, 0, 0 });
        this.numHue.Location = new System.Drawing.Point(160, 105);
        this.numHue.Maximum = new decimal(new int[] { 180, 0, 0, 0 });
        this.numHue.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.numHue.Name = "numHue";
        this.numHue.Size = new System.Drawing.Size(70, 25);
        this.numHue.TabIndex = 21;
        this.numHue.Value = new decimal(new int[] { 15, 0, 0, 0 });
        // 
        // lblHueUnit
        // 
        this.lblHueUnit.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblHueUnit.AutoSize = true;
        this.lblHueUnit.Location = new System.Drawing.Point(236, 109);
        this.lblHueUnit.Margin = new System.Windows.Forms.Padding(3, 0, 24, 0);
        this.lblHueUnit.Name = "lblHueUnit";
        this.lblHueUnit.Size = new System.Drawing.Size(44, 17);
        this.lblHueUnit.TabIndex = 22;
        this.lblHueUnit.Text = "± 度";
        // 
        // chkGrayscale
        // 
        this.chkGrayscale.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.chkGrayscale.AutoSize = true;
        this.chkGrayscale.Location = new System.Drawing.Point(310, 107);
        this.chkGrayscale.Name = "chkGrayscale";
        this.chkGrayscale.Size = new System.Drawing.Size(63, 21);
        this.chkGrayscale.TabIndex = 23;
        this.chkGrayscale.Text = "灰度化";
        this.chkGrayscale.UseVisualStyleBackColor = true;
        // 
        // chkNoise
        // 
        this.chkNoise.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.chkNoise.AutoSize = true;
        this.chkNoise.Location = new System.Drawing.Point(3, 133);
        this.chkNoise.Name = "chkNoise";
        this.chkNoise.Size = new System.Drawing.Size(87, 21);
        this.chkNoise.TabIndex = 24;
        this.chkNoise.Text = "高斯噪声";
        this.chkNoise.UseVisualStyleBackColor = true;
        // 
        // numNoise
        // 
        this.numNoise.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.numNoise.DecimalPlaces = 0;
        this.numNoise.Location = new System.Drawing.Point(160, 131);
        this.numNoise.Maximum = new decimal(new int[] { 80, 0, 0, 0 });
        this.numNoise.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.numNoise.Name = "numNoise";
        this.numNoise.Size = new System.Drawing.Size(70, 25);
        this.numNoise.TabIndex = 25;
        this.numNoise.Value = new decimal(new int[] { 20, 0, 0, 0 });
        // 
        // lblNoiseUnit
        // 
        this.lblNoiseUnit.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblNoiseUnit.AutoSize = true;
        this.lblNoiseUnit.Location = new System.Drawing.Point(236, 135);
        this.lblNoiseUnit.Margin = new System.Windows.Forms.Padding(3, 0, 24, 0);
        this.lblNoiseUnit.Name = "lblNoiseUnit";
        this.lblNoiseUnit.Size = new System.Drawing.Size(50, 17);
        this.lblNoiseUnit.TabIndex = 26;
        this.lblNoiseUnit.Text = "σ 上限";
        // 
        // chkBlur
        // 
        this.chkBlur.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.chkBlur.AutoSize = true;
        this.chkBlur.Location = new System.Drawing.Point(310, 133);
        this.chkBlur.Name = "chkBlur";
        this.chkBlur.Size = new System.Drawing.Size(87, 21);
        this.chkBlur.TabIndex = 27;
        this.chkBlur.Text = "高斯模糊";
        this.chkBlur.UseVisualStyleBackColor = true;
        // 
        // numBlur
        // 
        this.numBlur.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.numBlur.DecimalPlaces = 0;
        this.numBlur.Location = new System.Drawing.Point(367, 131);
        this.numBlur.Maximum = new decimal(new int[] { 15, 0, 0, 0 });
        this.numBlur.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.numBlur.Name = "numBlur";
        this.numBlur.Size = new System.Drawing.Size(70, 25);
        this.numBlur.TabIndex = 28;
        this.numBlur.Value = new decimal(new int[] { 2, 0, 0, 0 });
        // 
        // lblBlurUnit
        // 
        this.lblBlurUnit.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblBlurUnit.AutoSize = true;
        this.lblBlurUnit.Location = new System.Drawing.Point(443, 135);
        this.lblBlurUnit.Name = "lblBlurUnit";
        this.lblBlurUnit.Size = new System.Drawing.Size(56, 17);
        this.lblBlurUnit.TabIndex = 29;
        this.lblBlurUnit.Text = "半径 px";
        // 
        // pnlAugBottom
        // 
        this.pnlAugBottom.AutoSize = true;
        this.pnlAugBottom.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        this.pnlAugBottom.Controls.Add(this.btnPreview);
        this.pnlAugBottom.Controls.Add(this.chkKeepOriginals);
        this.pnlAugBottom.Controls.Add(this.lblSeed);
        this.pnlAugBottom.Controls.Add(this.txtSeed);
        this.pnlAugBottom.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlAugBottom.Location = new System.Drawing.Point(3, 162);
        this.pnlAugBottom.Name = "pnlAugBottom";
        this.pnlAugBottom.Size = new System.Drawing.Size(1082, 35);
        this.pnlAugBottom.TabIndex = 30;
        this.pnlAugBottom.WrapContents = false;
        // 
        // btnPreview
        // 
        this.btnPreview.Location = new System.Drawing.Point(3, 3);
        this.btnPreview.Name = "btnPreview";
        this.btnPreview.Size = new System.Drawing.Size(140, 30);
        this.btnPreview.TabIndex = 0;
        this.btnPreview.Text = "预览增强效果";
        this.btnPreview.UseVisualStyleBackColor = true;
        this.btnPreview.Click += new System.EventHandler(this.btnPreview_Click);
        // 
        // chkKeepOriginals
        // 
        this.chkKeepOriginals.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.chkKeepOriginals.AutoSize = true;
        this.chkKeepOriginals.Checked = true;
        this.chkKeepOriginals.CheckState = System.Windows.Forms.CheckState.Checked;
        this.chkKeepOriginals.Location = new System.Drawing.Point(160, 8);
        this.chkKeepOriginals.Margin = new System.Windows.Forms.Padding(14, 3, 14, 3);
        this.chkKeepOriginals.Name = "chkKeepOriginals";
        this.chkKeepOriginals.Size = new System.Drawing.Size(135, 21);
        this.chkKeepOriginals.TabIndex = 1;
        this.chkKeepOriginals.Text = "保留原图（不增强）";
        this.chkKeepOriginals.UseVisualStyleBackColor = true;
        // 
        // lblSeed
        // 
        this.lblSeed.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblSeed.AutoSize = true;
        this.lblSeed.Location = new System.Drawing.Point(323, 9);
        this.lblSeed.Name = "lblSeed";
        this.lblSeed.Size = new System.Drawing.Size(176, 17);
        this.lblSeed.TabIndex = 2;
        this.lblSeed.Text = "随机种子（留空=每次随机，填数字可复现）：";
        // 
        // txtSeed
        // 
        this.txtSeed.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.txtSeed.Location = new System.Drawing.Point(505, 5);
        this.txtSeed.Name = "txtSeed";
        this.txtSeed.Size = new System.Drawing.Size(110, 25);
        this.txtSeed.TabIndex = 3;
        // 
        // grpExport
        // 
        this.grpExport.AutoSize = true;
        this.grpExport.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        this.grpExport.Controls.Add(this.tlpExport);
        this.grpExport.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpExport.Location = new System.Drawing.Point(13, 370);
        this.grpExport.Name = "grpExport";
        this.grpExport.Padding = new System.Windows.Forms.Padding(8, 4, 8, 6);
        this.grpExport.Size = new System.Drawing.Size(1104, 150);
        this.grpExport.TabIndex = 2;
        this.grpExport.TabStop = false;
        this.grpExport.Text = "3. 增生数量与导出（导出标准 YOLO 数据集目录结构）";
        // 
        // tlpExport
        // 
        this.tlpExport.AutoSize = true;
        this.tlpExport.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        this.tlpExport.ColumnCount = 6;
        this.tlpExport.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
        this.tlpExport.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34F));
        this.tlpExport.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
        this.tlpExport.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
        this.tlpExport.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
        this.tlpExport.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
        this.tlpExport.Controls.Add(this.lblCopies, 0, 0);
        this.tlpExport.Controls.Add(this.numCopies, 1, 0);
        this.tlpExport.Controls.Add(this.lblSuggest, 2, 0);
        this.tlpExport.Controls.Add(this.btnApplySuggest, 3, 0);
        this.tlpExport.Controls.Add(this.lblTask, 0, 1);
        this.tlpExport.Controls.Add(this.cboTask, 1, 1);
        this.tlpExport.Controls.Add(this.lblDetected, 2, 1);
        this.tlpExport.SetColumnSpan(this.lblDetected, 4);
        this.tlpExport.Controls.Add(this.lblOutput, 0, 2);
        this.tlpExport.Controls.Add(this.txtOutput, 1, 2);
        this.tlpExport.SetColumnSpan(this.txtOutput, 4);
        this.tlpExport.Controls.Add(this.btnBrowseOutput, 5, 2);
        this.tlpExport.Controls.Add(this.lblRatio, 0, 3);
        this.tlpExport.Controls.Add(this.numTrainPct, 1, 3);
        this.tlpExport.Controls.Add(this.lblValPct, 2, 3);
        this.tlpExport.Controls.Add(this.lblFormat, 3, 3);
        this.tlpExport.Controls.Add(this.cboFormat, 4, 3);
        this.tlpExport.SetColumnSpan(this.cboFormat, 2);
        this.tlpExport.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpExport.Location = new System.Drawing.Point(8, 24);
        this.tlpExport.Name = "tlpExport";
        this.tlpExport.RowCount = 4;
        this.tlpExport.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpExport.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpExport.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpExport.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpExport.Size = new System.Drawing.Size(1088, 120);
        this.tlpExport.TabIndex = 0;
        // 
        // lblCopies
        // 
        this.lblCopies.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblCopies.AutoSize = true;
        this.lblCopies.Location = new System.Drawing.Point(3, 8);
        this.lblCopies.Name = "lblCopies";
        this.lblCopies.Size = new System.Drawing.Size(128, 17);
        this.lblCopies.TabIndex = 0;
        this.lblCopies.Text = "每张原图增生数量（张）：";
        // 
        // numCopies
        // 
        this.numCopies.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.numCopies.DecimalPlaces = 0;
        this.numCopies.Location = new System.Drawing.Point(170, 4);
        this.numCopies.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
        this.numCopies.Name = "numCopies";
        this.numCopies.Size = new System.Drawing.Size(70, 25);
        this.numCopies.TabIndex = 1;
        this.numCopies.Value = new decimal(new int[] { 10, 0, 0, 0 });
        this.numCopies.ValueChanged += new System.EventHandler(this.numCopies_ValueChanged);
        // 
        // lblSuggest
        // 
        this.lblSuggest.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblSuggest.AutoSize = true;
        this.lblSuggest.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
        this.lblSuggest.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(204)))));
        this.lblSuggest.Location = new System.Drawing.Point(265, 8);
        this.lblSuggest.Name = "lblSuggest";
        this.lblSuggest.Size = new System.Drawing.Size(200, 17);
        this.lblSuggest.TabIndex = 2;
        this.lblSuggest.Text = "建议值：扫描后按样本量给出";
        // 
        // btnApplySuggest
        // 
        this.btnApplySuggest.Location = new System.Drawing.Point(471, 3);
        this.btnApplySuggest.Name = "btnApplySuggest";
        this.btnApplySuggest.Size = new System.Drawing.Size(100, 28);
        this.btnApplySuggest.TabIndex = 3;
        this.btnApplySuggest.Text = "套用建议值";
        this.btnApplySuggest.UseVisualStyleBackColor = true;
        this.btnApplySuggest.Click += new System.EventHandler(this.btnApplySuggest_Click);
        // 
        // lblTask
        // 
        this.lblTask.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblTask.AutoSize = true;
        this.lblTask.Location = new System.Drawing.Point(3, 40);
        this.lblTask.Name = "lblTask";
        this.lblTask.Size = new System.Drawing.Size(70, 17);
        this.lblTask.TabIndex = 4;
        this.lblTask.Text = "任务类型：";
        // 
        // cboTask
        // 
        this.cboTask.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
        this.cboTask.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cboTask.FormattingEnabled = true;
        this.cboTask.Items.AddRange(new object[] {
        "自动识别（推荐）",
        "目标检测（矩形框）",
        "实例分割（多边形）"});
        this.cboTask.Location = new System.Drawing.Point(170, 35);
        this.cboTask.Name = "cboTask";
        this.cboTask.Size = new System.Drawing.Size(250, 25);
        this.cboTask.TabIndex = 5;
        // 
        // lblDetected
        // 
        this.lblDetected.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblDetected.AutoSize = true;
        this.lblDetected.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
        this.lblDetected.Location = new System.Drawing.Point(429, 40);
        this.lblDetected.Name = "lblDetected";
        this.lblDetected.Size = new System.Drawing.Size(169, 17);
        this.lblDetected.TabIndex = 6;
        this.lblDetected.Text = "（扫描后显示自动识别的任务类型）";
        // 
        // lblOutput
        // 
        this.lblOutput.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblOutput.AutoSize = true;
        this.lblOutput.Location = new System.Drawing.Point(3, 72);
        this.lblOutput.Name = "lblOutput";
        this.lblOutput.Size = new System.Drawing.Size(94, 17);
        this.lblOutput.TabIndex = 7;
        this.lblOutput.Text = "导出文件夹：";
        // 
        // txtOutput
        // 
        this.txtOutput.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
        this.txtOutput.Location = new System.Drawing.Point(170, 68);
        this.txtOutput.Name = "txtOutput";
        this.txtOutput.PlaceholderText = "选择导出的空文件夹（将生成 images/train、images/val、labels/train、labels/val、data.yaml）";
        this.txtOutput.Size = new System.Drawing.Size(760, 25);
        this.txtOutput.TabIndex = 8;
        // 
        // btnBrowseOutput
        // 
        this.btnBrowseOutput.Anchor = System.Windows.Forms.AnchorStyles.Right;
        this.btnBrowseOutput.Location = new System.Drawing.Point(985, 67);
        this.btnBrowseOutput.Name = "btnBrowseOutput";
        this.btnBrowseOutput.Size = new System.Drawing.Size(100, 28);
        this.btnBrowseOutput.TabIndex = 9;
        this.btnBrowseOutput.Text = "浏览...";
        this.btnBrowseOutput.UseVisualStyleBackColor = true;
        this.btnBrowseOutput.Click += new System.EventHandler(this.btnBrowseOutput_Click);
        // 
        // lblRatio
        // 
        this.lblRatio.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblRatio.AutoSize = true;
        this.lblRatio.Location = new System.Drawing.Point(3, 104);
        this.lblRatio.Name = "lblRatio";
        this.lblRatio.Size = new System.Drawing.Size(94, 17);
        this.lblRatio.TabIndex = 10;
        this.lblRatio.Text = "训练集比例：";
        // 
        // numTrainPct
        // 
        this.numTrainPct.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.numTrainPct.DecimalPlaces = 0;
        this.numTrainPct.Increment = new decimal(new int[] { 5, 0, 0, 0 });
        this.numTrainPct.Location = new System.Drawing.Point(170, 100);
        this.numTrainPct.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
        this.numTrainPct.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
        this.numTrainPct.Name = "numTrainPct";
        this.numTrainPct.Size = new System.Drawing.Size(70, 25);
        this.numTrainPct.TabIndex = 11;
        this.numTrainPct.Value = new decimal(new int[] { 80, 0, 0, 0 });
        this.numTrainPct.ValueChanged += new System.EventHandler(this.numTrainPct_ValueChanged);
        // 
        // lblValPct
        // 
        this.lblValPct.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblValPct.AutoSize = true;
        this.lblValPct.Location = new System.Drawing.Point(265, 104);
        this.lblValPct.Name = "lblValPct";
        this.lblValPct.Size = new System.Drawing.Size(78, 17);
        this.lblValPct.TabIndex = 12;
        this.lblValPct.Text = "验证集 20%";
        // 
        // lblFormat
        // 
        this.lblFormat.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblFormat.AutoSize = true;
        this.lblFormat.Location = new System.Drawing.Point(429, 104);
        this.lblFormat.Name = "lblFormat";
        this.lblFormat.Size = new System.Drawing.Size(70, 17);
        this.lblFormat.TabIndex = 13;
        this.lblFormat.Text = "图片格式：";
        // 
        // cboFormat
        // 
        this.cboFormat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
        this.cboFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cboFormat.FormattingEnabled = true;
        this.cboFormat.Items.AddRange(new object[] {
        "保持原格式",
        "JPG（体积小，推荐）",
        "PNG（无损）"});
        this.cboFormat.Location = new System.Drawing.Point(505, 100);
        this.cboFormat.Name = "cboFormat";
        this.cboFormat.Size = new System.Drawing.Size(250, 25);
        this.cboFormat.TabIndex = 14;
        // 
        // pnlBottom
        // 
        this.pnlBottom.Controls.Add(this.btnStart);
        this.pnlBottom.Controls.Add(this.btnCancel);
        this.pnlBottom.Controls.Add(this.progressBar);
        this.pnlBottom.Controls.Add(this.lblStatus);
        this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlBottom.Location = new System.Drawing.Point(13, 526);
        this.pnlBottom.Name = "pnlBottom";
        this.pnlBottom.Size = new System.Drawing.Size(1104, 58);
        this.pnlBottom.TabIndex = 3;
        // 
        // btnStart
        // 
        this.btnStart.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
        this.btnStart.Location = new System.Drawing.Point(0, 6);
        this.btnStart.Name = "btnStart";
        this.btnStart.Size = new System.Drawing.Size(170, 44);
        this.btnStart.TabIndex = 0;
        this.btnStart.Text = "开始增生并导出";
        this.btnStart.UseVisualStyleBackColor = true;
        this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
        // 
        // btnCancel
        // 
        this.btnCancel.Enabled = false;
        this.btnCancel.Location = new System.Drawing.Point(180, 12);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new System.Drawing.Size(90, 36);
        this.btnCancel.TabIndex = 1;
        this.btnCancel.Text = "取消";
        this.btnCancel.UseVisualStyleBackColor = true;
        this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
        // 
        // progressBar
        // 
        this.progressBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
        | System.Windows.Forms.AnchorStyles.Right)));
        this.progressBar.Location = new System.Drawing.Point(290, 8);
        this.progressBar.Name = "progressBar";
        this.progressBar.Size = new System.Drawing.Size(814, 22);
        this.progressBar.TabIndex = 2;
        // 
        // lblStatus
        // 
        this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
        | System.Windows.Forms.AnchorStyles.Right)));
        this.lblStatus.AutoEllipsis = true;
        this.lblStatus.Location = new System.Drawing.Point(290, 35);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new System.Drawing.Size(814, 20);
        this.lblStatus.TabIndex = 3;
        this.lblStatus.Text = "就绪";
        // 
        // txtLog
        // 
        this.txtLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
        this.txtLog.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtLog.Location = new System.Drawing.Point(13, 590);
        this.txtLog.Multiline = true;
        this.txtLog.Name = "txtLog";
        this.txtLog.ReadOnly = true;
        this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtLog.Size = new System.Drawing.Size(1104, 280);
        this.txtLog.TabIndex = 4;
        this.txtLog.WordWrap = false;
        // 
        // Form1
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        this.ClientSize = new System.Drawing.Size(1130, 880);
        this.Controls.Add(this.root);
        this.Font = new System.Drawing.Font("微软雅黑", 9F);
        this.MinimumSize = new System.Drawing.Size(1000, 760);
        this.Name = "Form1";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "DataApp —— YOLO 数据集增生与扩充工具";
        this.root.ResumeLayout(false);
        this.root.PerformLayout();
        this.grpSource.ResumeLayout(false);
        this.grpSource.PerformLayout();
        this.tlpSource.ResumeLayout(false);
        this.tlpSource.PerformLayout();
        this.grpAug.ResumeLayout(false);
        this.grpAug.PerformLayout();
        this.tlpAug.ResumeLayout(false);
        this.tlpAug.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numRotate)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numScale)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numTranslate)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numBrightness)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numContrast)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numSaturation)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numHue)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numNoise)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numBlur)).EndInit();
        this.pnlAugBottom.ResumeLayout(false);
        this.pnlAugBottom.PerformLayout();
        this.grpExport.ResumeLayout(false);
        this.grpExport.PerformLayout();
        this.tlpExport.ResumeLayout(false);
        this.tlpExport.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numCopies)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numTrainPct)).EndInit();
        this.pnlBottom.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.TableLayoutPanel root;
    private System.Windows.Forms.GroupBox grpSource;
    private System.Windows.Forms.TableLayoutPanel tlpSource;
    private System.Windows.Forms.Label lblSource;
    private System.Windows.Forms.TextBox txtSource;
    private System.Windows.Forms.Button btnBrowseSource;
    private System.Windows.Forms.Label lblClasses;
    private System.Windows.Forms.TextBox txtClasses;
    private System.Windows.Forms.Button btnBrowseClasses;
    private System.Windows.Forms.Button btnScan;
    private System.Windows.Forms.Label lblScanInfo;
    private System.Windows.Forms.GroupBox grpAug;
    private System.Windows.Forms.TableLayoutPanel tlpAug;
    private System.Windows.Forms.CheckBox chkRotate;
    private System.Windows.Forms.NumericUpDown numRotate;
    private System.Windows.Forms.Label lblRotateUnit;
    private System.Windows.Forms.CheckBox chkFlipH;
    private System.Windows.Forms.CheckBox chkFlipV;
    private System.Windows.Forms.CheckBox chkScale;
    private System.Windows.Forms.NumericUpDown numScale;
    private System.Windows.Forms.Label lblScaleUnit;
    private System.Windows.Forms.CheckBox chkTranslate;
    private System.Windows.Forms.NumericUpDown numTranslate;
    private System.Windows.Forms.Label lblTranslateUnit;
    private System.Windows.Forms.CheckBox chkBrightness;
    private System.Windows.Forms.NumericUpDown numBrightness;
    private System.Windows.Forms.Label lblBrightnessUnit;
    private System.Windows.Forms.CheckBox chkContrast;
    private System.Windows.Forms.NumericUpDown numContrast;
    private System.Windows.Forms.Label lblContrastUnit;
    private System.Windows.Forms.CheckBox chkSaturation;
    private System.Windows.Forms.NumericUpDown numSaturation;
    private System.Windows.Forms.Label lblSaturationUnit;
    private System.Windows.Forms.CheckBox chkHue;
    private System.Windows.Forms.NumericUpDown numHue;
    private System.Windows.Forms.Label lblHueUnit;
    private System.Windows.Forms.CheckBox chkGrayscale;
    private System.Windows.Forms.CheckBox chkNoise;
    private System.Windows.Forms.NumericUpDown numNoise;
    private System.Windows.Forms.Label lblNoiseUnit;
    private System.Windows.Forms.CheckBox chkBlur;
    private System.Windows.Forms.NumericUpDown numBlur;
    private System.Windows.Forms.Label lblBlurUnit;
    private System.Windows.Forms.FlowLayoutPanel pnlAugBottom;
    private System.Windows.Forms.Button btnPreview;
    private System.Windows.Forms.CheckBox chkKeepOriginals;
    private System.Windows.Forms.Label lblSeed;
    private System.Windows.Forms.TextBox txtSeed;
    private System.Windows.Forms.GroupBox grpExport;
    private System.Windows.Forms.TableLayoutPanel tlpExport;
    private System.Windows.Forms.Label lblCopies;
    private System.Windows.Forms.NumericUpDown numCopies;
    private System.Windows.Forms.Label lblSuggest;
    private System.Windows.Forms.Button btnApplySuggest;
    private System.Windows.Forms.Label lblTask;
    private System.Windows.Forms.ComboBox cboTask;
    private System.Windows.Forms.Label lblDetected;
    private System.Windows.Forms.Label lblOutput;
    private System.Windows.Forms.TextBox txtOutput;
    private System.Windows.Forms.Button btnBrowseOutput;
    private System.Windows.Forms.Label lblRatio;
    private System.Windows.Forms.NumericUpDown numTrainPct;
    private System.Windows.Forms.Label lblValPct;
    private System.Windows.Forms.Label lblFormat;
    private System.Windows.Forms.ComboBox cboFormat;
    private System.Windows.Forms.Panel pnlBottom;
    private System.Windows.Forms.Button btnStart;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.ProgressBar progressBar;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.TextBox txtLog;
}
