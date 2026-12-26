namespace YTDLPGUI
{
    partial class fmLog
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tlpShell = new TableLayoutPanel();
            pnlHeader = new Panel();
            tlpHeader = new TableLayoutPanel();
            lbTitle = new Label();
            lbProcBadge = new Label();
            btnTheme = new YTDLPGUI.Controls.M3Button();
            flpWindowButtons = new FlowLayoutPanel();
            btnMinimize = new YTDLPGUI.Controls.M3WindowButton();
            btnClose = new YTDLPGUI.Controls.M3WindowButton();
            pnlFilter = new Panel();
            tlpFilter = new TableLayoutPanel();
            flpFilter = new FlowLayoutPanel();
            btnFilterAll = new YTDLPGUI.Controls.M3Button();
            btnFilterStdout = new YTDLPGUI.Controls.M3Button();
            btnFilterStderr = new YTDLPGUI.Controls.M3Button();
            lbCounts = new Label();
            pnlBody = new Panel();
            rtbLog = new RichTextBox();
            pnlFooter = new Panel();
            tlpFooter = new TableLayoutPanel();
            lbLineStats = new Label();
            flpFooterRight = new FlowLayoutPanel();
            lbAutoScroll = new Label();
            swAutoScroll = new YTDLPGUI.Controls.M3ToggleSwitch();
            btnCopy = new YTDLPGUI.Controls.M3Button();
            btnClear = new YTDLPGUI.Controls.M3Button();
            tlpShell.SuspendLayout();
            pnlHeader.SuspendLayout();
            tlpHeader.SuspendLayout();
            flpWindowButtons.SuspendLayout();
            pnlFilter.SuspendLayout();
            tlpFilter.SuspendLayout();
            flpFilter.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlFooter.SuspendLayout();
            tlpFooter.SuspendLayout();
            flpFooterRight.SuspendLayout();
            SuspendLayout();
            // 
            // tlpShell
            // 
            tlpShell.BackColor = Color.FromArgb(17, 14, 16);
            tlpShell.ColumnCount = 1;
            tlpShell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpShell.Controls.Add(pnlHeader, 0, 0);
            tlpShell.Controls.Add(pnlFilter, 0, 1);
            tlpShell.Controls.Add(pnlBody, 0, 2);
            tlpShell.Controls.Add(pnlFooter, 0, 3);
            tlpShell.Dock = DockStyle.Fill;
            tlpShell.Location = new Point(1, 1);
            tlpShell.Margin = new Padding(0);
            tlpShell.Name = "tlpShell";
            tlpShell.RowCount = 4;
            tlpShell.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpShell.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpShell.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpShell.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpShell.Size = new Size(918, 578);
            tlpShell.TabIndex = 0;
            // 
            // pnlHeader
            // 
            pnlHeader.AutoSize = true;
            pnlHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlHeader.BackColor = Color.FromArgb(26, 21, 24);
            pnlHeader.Controls.Add(tlpHeader);
            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(18, 12, 14, 13);
            pnlHeader.Size = new Size(918, 59);
            pnlHeader.TabIndex = 0;
            pnlHeader.Paint += pnlHeader_Paint;
            // 
            // tlpHeader
            // 
            tlpHeader.AutoSize = true;
            tlpHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpHeader.BackColor = Color.Transparent;
            tlpHeader.ColumnCount = 4;
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpHeader.Controls.Add(lbTitle, 0, 0);
            tlpHeader.Controls.Add(lbProcBadge, 1, 0);
            tlpHeader.Controls.Add(btnTheme, 2, 0);
            tlpHeader.Controls.Add(flpWindowButtons, 3, 0);
            tlpHeader.Dock = DockStyle.Fill;
            tlpHeader.Location = new Point(18, 12);
            tlpHeader.Margin = new Padding(0);
            tlpHeader.Name = "tlpHeader";
            tlpHeader.RowCount = 1;
            tlpHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpHeader.Size = new Size(886, 34);
            tlpHeader.TabIndex = 0;
            // 
            // lbTitle
            // 
            lbTitle.Anchor = AnchorStyles.Left;
            lbTitle.AutoSize = true;
            lbTitle.BackColor = Color.Transparent;
            lbTitle.Font = new Font("Consolas", 11.5F, FontStyle.Bold);
            lbTitle.ForeColor = Color.FromArgb(223, 215, 219);
            lbTitle.Location = new Point(0, 8);
            lbTitle.Margin = new Padding(0, 0, 12, 0);
            lbTitle.Name = "lbTitle";
            lbTitle.Size = new Size(154, 18);
            lbTitle.TabIndex = 0;
            lbTitle.Text = ">_ yt-dlp Console";
            // 
            // lbProcBadge
            // 
            lbProcBadge.Anchor = AnchorStyles.Left;
            lbProcBadge.AutoSize = true;
            lbProcBadge.BackColor = Color.FromArgb(38, 31, 35);
            lbProcBadge.Font = new Font("Consolas", 8.5F);
            lbProcBadge.ForeColor = Color.FromArgb(125, 111, 119);
            lbProcBadge.Location = new Point(166, 6);
            lbProcBadge.Margin = new Padding(0);
            lbProcBadge.Name = "lbProcBadge";
            lbProcBadge.Padding = new Padding(10, 4, 10, 4);
            lbProcBadge.Size = new Size(51, 22);
            lbProcBadge.TabIndex = 1;
            lbProcBadge.Text = "IDLE";
            // 
            // btnTheme
            // 
            btnTheme.Anchor = AnchorStyles.Right;
            btnTheme.BackColor = Color.Transparent;
            btnTheme.ButtonStyle = YTDLPGUI.Controls.M3ButtonStyle.NeutralTonal;
            btnTheme.CustomFillColor = Color.FromArgb(38, 31, 35);
            btnTheme.CustomTextColor = Color.FromArgb(255, 0, 51);
            btnTheme.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            btnTheme.HoverFillColor = Color.FromArgb(53, 43, 49);
            btnTheme.Location = new Point(662, 0);
            btnTheme.Margin = new Padding(0, 0, 12, 0);
            btnTheme.Name = "btnTheme";
            btnTheme.PressedFillColor = Color.FromArgb(46, 37, 42);
            btnTheme.Size = new Size(136, 34);
            btnTheme.TabIndex = 2;
            btnTheme.Text = "主題：黑曜緋紅";
            btnTheme.Click += btnTheme_Click;
            // 
            // flpWindowButtons
            // 
            flpWindowButtons.Anchor = AnchorStyles.Right;
            flpWindowButtons.AutoSize = true;
            flpWindowButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpWindowButtons.BackColor = Color.Transparent;
            flpWindowButtons.Controls.Add(btnMinimize);
            flpWindowButtons.Controls.Add(btnClose);
            flpWindowButtons.Location = new Point(810, 0);
            flpWindowButtons.Margin = new Padding(0);
            flpWindowButtons.Name = "flpWindowButtons";
            flpWindowButtons.Size = new Size(76, 34);
            flpWindowButtons.TabIndex = 3;
            flpWindowButtons.WrapContents = false;
            // 
            // btnMinimize
            // 
            btnMinimize.BackColor = Color.Transparent;
            btnMinimize.HoverBackColor = Color.FromArgb(53, 43, 49);
            btnMinimize.HoverIconColor = Color.FromArgb(236, 229, 232);
            btnMinimize.IconColor = Color.FromArgb(236, 229, 232);
            btnMinimize.Kind = YTDLPGUI.Controls.M3WindowButtonKind.Minimize;
            btnMinimize.Location = new Point(0, 0);
            btnMinimize.Margin = new Padding(0, 0, 8, 0);
            btnMinimize.Name = "btnMinimize";
            btnMinimize.NormalBackColor = Color.FromArgb(38, 31, 35);
            btnMinimize.Size = new Size(34, 34);
            btnMinimize.TabIndex = 0;
            btnMinimize.Click += btnMinimize_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.Transparent;
            btnClose.HoverBackColor = Color.FromArgb(255, 77, 109);
            btnClose.HoverIconColor = Color.White;
            btnClose.IconColor = Color.FromArgb(236, 229, 232);
            btnClose.Kind = YTDLPGUI.Controls.M3WindowButtonKind.Close;
            btnClose.Location = new Point(42, 0);
            btnClose.Margin = new Padding(0);
            btnClose.Name = "btnClose";
            btnClose.NormalBackColor = Color.FromArgb(38, 31, 35);
            btnClose.Size = new Size(34, 34);
            btnClose.TabIndex = 1;
            btnClose.Click += btnClose_Click;
            // 
            // pnlFilter
            // 
            pnlFilter.AutoSize = true;
            pnlFilter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlFilter.BackColor = Color.FromArgb(17, 14, 16);
            pnlFilter.Controls.Add(tlpFilter);
            pnlFilter.Dock = DockStyle.Fill;
            pnlFilter.Location = new Point(0, 59);
            pnlFilter.Margin = new Padding(0);
            pnlFilter.Name = "pnlFilter";
            pnlFilter.Padding = new Padding(18, 9, 18, 10);
            pnlFilter.Size = new Size(918, 49);
            pnlFilter.TabIndex = 1;
            pnlFilter.Paint += pnlFilter_Paint;
            // 
            // tlpFilter
            // 
            tlpFilter.AutoSize = true;
            tlpFilter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpFilter.BackColor = Color.Transparent;
            tlpFilter.ColumnCount = 2;
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpFilter.Controls.Add(flpFilter, 0, 0);
            tlpFilter.Controls.Add(lbCounts, 1, 0);
            tlpFilter.Dock = DockStyle.Fill;
            tlpFilter.Location = new Point(18, 9);
            tlpFilter.Margin = new Padding(0);
            tlpFilter.Name = "tlpFilter";
            tlpFilter.RowCount = 1;
            tlpFilter.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpFilter.Size = new Size(882, 30);
            tlpFilter.TabIndex = 0;
            // 
            // flpFilter
            // 
            flpFilter.Anchor = AnchorStyles.Left;
            flpFilter.AutoSize = true;
            flpFilter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpFilter.BackColor = Color.Transparent;
            flpFilter.Controls.Add(btnFilterAll);
            flpFilter.Controls.Add(btnFilterStdout);
            flpFilter.Controls.Add(btnFilterStderr);
            flpFilter.Location = new Point(0, 0);
            flpFilter.Margin = new Padding(0);
            flpFilter.Name = "flpFilter";
            flpFilter.Size = new Size(340, 30);
            flpFilter.TabIndex = 0;
            flpFilter.WrapContents = false;
            // 
            // btnFilterAll
            // 
            btnFilterAll.BackColor = Color.Transparent;
            btnFilterAll.ButtonStyle = YTDLPGUI.Controls.M3ButtonStyle.NeutralTonal;
            btnFilterAll.CustomFillColor = Color.FromArgb(255, 0, 51);
            btnFilterAll.CustomTextColor = Color.White;
            btnFilterAll.Font = new Font("Consolas", 8.5F);
            btnFilterAll.HoverFillColor = Color.FromArgb(255, 0, 51);
            btnFilterAll.Location = new Point(0, 0);
            btnFilterAll.Margin = new Padding(0);
            btnFilterAll.Name = "btnFilterAll";
            btnFilterAll.PressedFillColor = Color.FromArgb(255, 0, 51);
            btnFilterAll.Size = new Size(108, 30);
            btnFilterAll.TabIndex = 0;
            btnFilterAll.Text = "ALL (0)";
            btnFilterAll.Click += btnFilterAll_Click;
            // 
            // btnFilterStdout
            // 
            btnFilterStdout.BackColor = Color.Transparent;
            btnFilterStdout.ButtonStyle = YTDLPGUI.Controls.M3ButtonStyle.NeutralTonal;
            btnFilterStdout.CustomFillColor = Color.FromArgb(38, 31, 35);
            btnFilterStdout.CustomTextColor = Color.FromArgb(125, 111, 119);
            btnFilterStdout.Font = new Font("Consolas", 8.5F);
            btnFilterStdout.HoverFillColor = Color.FromArgb(53, 43, 49);
            btnFilterStdout.Location = new Point(116, 0);
            btnFilterStdout.Margin = new Padding(8, 0, 0, 0);
            btnFilterStdout.Name = "btnFilterStdout";
            btnFilterStdout.PressedFillColor = Color.FromArgb(46, 37, 42);
            btnFilterStdout.Size = new Size(108, 30);
            btnFilterStdout.TabIndex = 1;
            btnFilterStdout.Text = "OUT (0)";
            btnFilterStdout.Click += btnFilterStdout_Click;
            // 
            // btnFilterStderr
            // 
            btnFilterStderr.BackColor = Color.Transparent;
            btnFilterStderr.ButtonStyle = YTDLPGUI.Controls.M3ButtonStyle.NeutralTonal;
            btnFilterStderr.CustomFillColor = Color.FromArgb(38, 31, 35);
            btnFilterStderr.CustomTextColor = Color.FromArgb(125, 111, 119);
            btnFilterStderr.Font = new Font("Consolas", 8.5F);
            btnFilterStderr.HoverFillColor = Color.FromArgb(53, 43, 49);
            btnFilterStderr.Location = new Point(232, 0);
            btnFilterStderr.Margin = new Padding(8, 0, 0, 0);
            btnFilterStderr.Name = "btnFilterStderr";
            btnFilterStderr.PressedFillColor = Color.FromArgb(46, 37, 42);
            btnFilterStderr.Size = new Size(108, 30);
            btnFilterStderr.TabIndex = 2;
            btnFilterStderr.Text = "ERR (0)";
            btnFilterStderr.Click += btnFilterStderr_Click;
            // 
            // lbCounts
            // 
            lbCounts.Anchor = AnchorStyles.Right;
            lbCounts.AutoSize = true;
            lbCounts.BackColor = Color.Transparent;
            lbCounts.Font = new Font("Consolas", 8.5F);
            lbCounts.ForeColor = Color.FromArgb(125, 111, 119);
            lbCounts.Location = new Point(782, 8);
            lbCounts.Margin = new Padding(0);
            lbCounts.Name = "lbCounts";
            lbCounts.Size = new Size(100, 14);
            lbCounts.TabIndex = 1;
            lbCounts.Text = "WARN 0 · ERR 0";
            // 
            // pnlBody
            // 
            pnlBody.BackColor = Color.FromArgb(12, 10, 11);
            pnlBody.Controls.Add(rtbLog);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 108);
            pnlBody.Margin = new Padding(0);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(18, 12, 12, 12);
            pnlBody.Size = new Size(918, 412);
            pnlBody.TabIndex = 2;
            // 
            // rtbLog
            // 
            rtbLog.BackColor = Color.FromArgb(12, 10, 11);
            rtbLog.BorderStyle = BorderStyle.None;
            rtbLog.DetectUrls = false;
            rtbLog.Dock = DockStyle.Fill;
            rtbLog.Font = new Font("Consolas", 10F);
            rtbLog.ForeColor = Color.FromArgb(223, 215, 219);
            rtbLog.HideSelection = false;
            rtbLog.Location = new Point(18, 12);
            rtbLog.Name = "rtbLog";
            rtbLog.ReadOnly = true;
            rtbLog.Size = new Size(888, 388);
            rtbLog.TabIndex = 0;
            rtbLog.Text = "";
            rtbLog.WordWrap = false;
            // 
            // pnlFooter
            // 
            pnlFooter.AutoSize = true;
            pnlFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlFooter.BackColor = Color.FromArgb(26, 21, 24);
            pnlFooter.Controls.Add(tlpFooter);
            pnlFooter.Dock = DockStyle.Fill;
            pnlFooter.Location = new Point(0, 520);
            pnlFooter.Margin = new Padding(0);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Padding = new Padding(18, 12, 18, 12);
            pnlFooter.Size = new Size(918, 58);
            pnlFooter.TabIndex = 3;
            pnlFooter.Paint += pnlFooter_Paint;
            // 
            // tlpFooter
            // 
            tlpFooter.AutoSize = true;
            tlpFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpFooter.BackColor = Color.Transparent;
            tlpFooter.ColumnCount = 2;
            tlpFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpFooter.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpFooter.Controls.Add(lbLineStats, 0, 0);
            tlpFooter.Controls.Add(flpFooterRight, 1, 0);
            tlpFooter.Dock = DockStyle.Fill;
            tlpFooter.Location = new Point(18, 12);
            tlpFooter.Margin = new Padding(0);
            tlpFooter.Name = "tlpFooter";
            tlpFooter.RowCount = 1;
            tlpFooter.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpFooter.Size = new Size(882, 34);
            tlpFooter.TabIndex = 0;
            // 
            // lbLineStats
            // 
            lbLineStats.Anchor = AnchorStyles.Left;
            lbLineStats.AutoSize = true;
            lbLineStats.BackColor = Color.Transparent;
            lbLineStats.Font = new Font("Consolas", 8.5F);
            lbLineStats.ForeColor = Color.FromArgb(125, 111, 119);
            lbLineStats.Location = new Point(0, 10);
            lbLineStats.Margin = new Padding(0);
            lbLineStats.Name = "lbLineStats";
            lbLineStats.Size = new Size(112, 14);
            lbLineStats.TabIndex = 0;
            lbLineStats.Text = "0 / 800 lines";
            // 
            // flpFooterRight
            // 
            flpFooterRight.Anchor = AnchorStyles.Right;
            flpFooterRight.AutoSize = true;
            flpFooterRight.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpFooterRight.BackColor = Color.Transparent;
            flpFooterRight.Controls.Add(lbAutoScroll);
            flpFooterRight.Controls.Add(swAutoScroll);
            flpFooterRight.Controls.Add(btnCopy);
            flpFooterRight.Controls.Add(btnClear);
            flpFooterRight.Location = new Point(575, 0);
            flpFooterRight.Margin = new Padding(0);
            flpFooterRight.Name = "flpFooterRight";
            flpFooterRight.Size = new Size(307, 34);
            flpFooterRight.TabIndex = 1;
            flpFooterRight.WrapContents = false;
            // 
            // lbAutoScroll
            // 
            lbAutoScroll.Anchor = AnchorStyles.Left;
            lbAutoScroll.AutoSize = true;
            lbAutoScroll.BackColor = Color.Transparent;
            lbAutoScroll.Font = new Font("Microsoft JhengHei UI", 9.5F);
            lbAutoScroll.ForeColor = Color.FromArgb(125, 111, 119);
            lbAutoScroll.Location = new Point(0, 9);
            lbAutoScroll.Margin = new Padding(0, 0, 8, 0);
            lbAutoScroll.Name = "lbAutoScroll";
            lbAutoScroll.Size = new Size(59, 17);
            lbAutoScroll.TabIndex = 0;
            lbAutoScroll.Text = "自動捲動";
            // 
            // swAutoScroll
            // 
            swAutoScroll.Anchor = AnchorStyles.None;
            swAutoScroll.BackColor = Color.Transparent;
            swAutoScroll.Checked = true;
            swAutoScroll.Location = new Point(67, 3);
            swAutoScroll.Margin = new Padding(0, 0, 14, 0);
            swAutoScroll.MinimumSize = new Size(48, 28);
            swAutoScroll.Name = "swAutoScroll";
            swAutoScroll.OffColor = Color.FromArgb(46, 37, 42);
            swAutoScroll.Size = new Size(48, 28);
            swAutoScroll.TabIndex = 1;
            // 
            // btnCopy
            // 
            btnCopy.BackColor = Color.Transparent;
            btnCopy.ButtonStyle = YTDLPGUI.Controls.M3ButtonStyle.NeutralTonal;
            btnCopy.CustomFillColor = Color.FromArgb(38, 31, 35);
            btnCopy.CustomTextColor = Color.FromArgb(236, 229, 232);
            btnCopy.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            btnCopy.HoverFillColor = Color.FromArgb(53, 43, 49);
            btnCopy.Location = new Point(129, 0);
            btnCopy.Margin = new Padding(0, 0, 10, 0);
            btnCopy.Name = "btnCopy";
            btnCopy.PressedFillColor = Color.FromArgb(46, 37, 42);
            btnCopy.Size = new Size(98, 34);
            btnCopy.TabIndex = 2;
            btnCopy.Text = "複製紀錄";
            btnCopy.Click += btnCopy_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Transparent;
            btnClear.ButtonStyle = YTDLPGUI.Controls.M3ButtonStyle.NeutralTonal;
            btnClear.CustomFillColor = Color.FromArgb(38, 31, 35);
            btnClear.CustomTextColor = Color.FromArgb(236, 229, 232);
            btnClear.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            btnClear.HoverFillColor = Color.FromArgb(53, 43, 49);
            btnClear.Location = new Point(237, 0);
            btnClear.Margin = new Padding(0);
            btnClear.Name = "btnClear";
            btnClear.PressedFillColor = Color.FromArgb(46, 37, 42);
            btnClear.Size = new Size(74, 34);
            btnClear.TabIndex = 3;
            btnClear.Text = "清除";
            btnClear.Click += btnClear_Click;
            // 
            // fmLog
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(46, 37, 42);
            ClientSize = new Size(920, 580);
            ControlBox = false;
            Controls.Add(tlpShell);
            Font = new Font("Microsoft JhengHei UI", 10F);
            FormBorderStyle = FormBorderStyle.None;
            KeyPreview = true;
            MinimumSize = new Size(660, 420);
            Name = "fmLog";
            Padding = new Padding(1);
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "yt-dlp Console";
            FormClosing += fmLog_FormClosing;
            flpFooterRight.ResumeLayout(false);
            flpFooterRight.PerformLayout();
            tlpFooter.ResumeLayout(false);
            tlpFooter.PerformLayout();
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            pnlBody.ResumeLayout(false);
            flpFilter.ResumeLayout(false);
            flpFilter.PerformLayout();
            tlpFilter.ResumeLayout(false);
            tlpFilter.PerformLayout();
            pnlFilter.ResumeLayout(false);
            pnlFilter.PerformLayout();
            flpWindowButtons.ResumeLayout(false);
            flpWindowButtons.PerformLayout();
            tlpHeader.ResumeLayout(false);
            tlpHeader.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tlpShell.ResumeLayout(false);
            tlpShell.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpShell;
        private Panel pnlHeader;
        private TableLayoutPanel tlpHeader;
        private Label lbTitle;
        private Label lbProcBadge;
        private YTDLPGUI.Controls.M3Button btnTheme;
        private FlowLayoutPanel flpWindowButtons;
        private YTDLPGUI.Controls.M3WindowButton btnMinimize;
        private YTDLPGUI.Controls.M3WindowButton btnClose;
        private Panel pnlFilter;
        private TableLayoutPanel tlpFilter;
        private FlowLayoutPanel flpFilter;
        private YTDLPGUI.Controls.M3Button btnFilterAll;
        private YTDLPGUI.Controls.M3Button btnFilterStdout;
        private YTDLPGUI.Controls.M3Button btnFilterStderr;
        private Label lbCounts;
        private Panel pnlBody;
        private RichTextBox rtbLog;
        private Panel pnlFooter;
        private TableLayoutPanel tlpFooter;
        private Label lbLineStats;
        private FlowLayoutPanel flpFooterRight;
        private Label lbAutoScroll;
        private YTDLPGUI.Controls.M3ToggleSwitch swAutoScroll;
        private YTDLPGUI.Controls.M3Button btnCopy;
        private YTDLPGUI.Controls.M3Button btnClear;
    }
}
