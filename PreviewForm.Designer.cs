#nullable disable
namespace DataApp;

partial class PreviewForm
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
        this.pnlTop = new System.Windows.Forms.Panel();
        this.lblTitle = new System.Windows.Forms.Label();
        this.btnRefresh = new System.Windows.Forms.Button();
        this.btnClose = new System.Windows.Forms.Button();
        this.pnlBottom = new System.Windows.Forms.Panel();
        this.lblStatus = new System.Windows.Forms.Label();
        this.flow = new System.Windows.Forms.FlowLayoutPanel();
        this.pnlTop.SuspendLayout();
        this.pnlBottom.SuspendLayout();
        this.SuspendLayout();
        // 
        // pnlTop
        // 
        this.pnlTop.Controls.Add(this.lblTitle);
        this.pnlTop.Controls.Add(this.btnRefresh);
        this.pnlTop.Controls.Add(this.btnClose);
        this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlTop.Location = new System.Drawing.Point(0, 0);
        this.pnlTop.Name = "pnlTop";
        this.pnlTop.Size = new System.Drawing.Size(1120, 52);
        this.pnlTop.TabIndex = 0;
        // 
        // lblTitle
        // 
        this.lblTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblTitle.AutoSize = true;
        this.lblTitle.Location = new System.Drawing.Point(12, 17);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(95, 17);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "增强效果预览";
        // 
        // btnRefresh
        // 
        this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.btnRefresh.Location = new System.Drawing.Point(898, 10);
        this.btnRefresh.Name = "btnRefresh";
        this.btnRefresh.Size = new System.Drawing.Size(110, 32);
        this.btnRefresh.TabIndex = 1;
        this.btnRefresh.Text = "换一批";
        this.btnRefresh.UseVisualStyleBackColor = true;
        this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
        // 
        // btnClose
        // 
        this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.btnClose.Location = new System.Drawing.Point(1014, 10);
        this.btnClose.Name = "btnClose";
        this.btnClose.Size = new System.Drawing.Size(94, 32);
        this.btnClose.TabIndex = 2;
        this.btnClose.Text = "关闭";
        this.btnClose.UseVisualStyleBackColor = true;
        this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
        // 
        // pnlBottom
        // 
        this.pnlBottom.Controls.Add(this.lblStatus);
        this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.pnlBottom.Location = new System.Drawing.Point(0, 772);
        this.pnlBottom.Name = "pnlBottom";
        this.pnlBottom.Size = new System.Drawing.Size(1120, 28);
        this.pnlBottom.TabIndex = 1;
        // 
        // lblStatus
        // 
        this.lblStatus.AutoSize = true;
        this.lblStatus.Location = new System.Drawing.Point(12, 6);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new System.Drawing.Size(70, 17);
        this.lblStatus.TabIndex = 0;
        this.lblStatus.Text = "准备中…";
        // 
        // flow
        // 
        this.flow.AutoScroll = true;
        this.flow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(240)))), ((int)(((byte)(244)))));
        this.flow.Dock = System.Windows.Forms.DockStyle.Fill;
        this.flow.Location = new System.Drawing.Point(0, 52);
        this.flow.Name = "flow";
        this.flow.Padding = new System.Windows.Forms.Padding(8);
        this.flow.Size = new System.Drawing.Size(1120, 720);
        this.flow.TabIndex = 2;
        // 
        // PreviewForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        this.ClientSize = new System.Drawing.Size(1120, 800);
        this.Controls.Add(this.flow);
        this.Controls.Add(this.pnlBottom);
        this.Controls.Add(this.pnlTop);
        this.Font = new System.Drawing.Font("微软雅黑", 9F);
        this.MinimumSize = new System.Drawing.Size(900, 600);
        this.Name = "PreviewForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "增强效果预览";
        this.pnlTop.ResumeLayout(false);
        this.pnlTop.PerformLayout();
        this.pnlBottom.ResumeLayout(false);
        this.pnlBottom.PerformLayout();
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel pnlTop;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Button btnRefresh;
    private System.Windows.Forms.Button btnClose;
    private System.Windows.Forms.Panel pnlBottom;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.FlowLayoutPanel flow;
}
