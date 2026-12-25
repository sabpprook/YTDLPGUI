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
            shellLayout = new TableLayoutPanel();
            headerPanel = new Panel();
            headerGrid = new TableLayoutPanel();
            lblTitle = new Label();
            lblProcBadge = new Label();
            btnTheme = new YTDLPGUI.Controls.M3Button();
            winBtnFlow = new FlowLayoutPanel();
            btnMin = new YTDLPGUI.Controls.M3WindowButton();
            btnClose = new YTDLPGUI.Controls.M3WindowButton();
            filterPanel = new Panel();
            filterGrid = new TableLayoutPanel();
            filterFlow = new FlowLayoutPanel();
            btnFilterAll = new YTDLPGUI.Controls.M3Button();
            btnFilterStdout = new YTDLPGUI.Controls.M3Button();
            btnFilterStderr = new YTDLPGUI.Controls.M3Button();
            lblCounts = new Label();
            bodyHost = new Panel();
            rtbLog = new RichTextBox();
            footerPanel = new Panel();
            footerGrid = new TableLayoutPanel();
            lblLineStats = new Label();
            footerRight = new FlowLayoutPanel();
            lblAutoScroll = new Label();
            swAutoScroll = new YTDLPGUI.Controls.M3ToggleSwitch();
            btnCopy = new YTDLPGUI.Controls.M3Button();
            btnClear = new YTDLPGUI.Controls.M3Button();
            shellLayout.SuspendLayout();
            headerPanel.SuspendLayout();
            headerGrid.SuspendLayout();
            winBtnFlow.SuspendLayout();
            filterPanel.SuspendLayout();
            filterGrid.SuspendLayout();
            filterFlow.SuspendLayout();
            bodyHost.SuspendLayout();
            footerPanel.SuspendLayout();
            footerGrid.SuspendLayout();
            footerRight.SuspendLayout();
            SuspendLayout();
            // 
            // shellLayout
            // 
            shellLayout.BackColor = Color.FromArgb(17, 14, 16);
            shellLayout.ColumnCount = 1;
            shellLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            shellLayout.Controls.Add(headerPanel, 0, 0);
            shellLayout.Controls.Add(filterPanel, 0, 1);
            shellLayout.Controls.Add(bodyHost, 0, 2);
            shellLayout.Controls.Add(footerPanel, 0, 3);
            shellLayout.Dock = DockStyle.Fill;
            shellLayout.Location = new Point(1, 1);
            shellLayout.Margin = new Padding(0);
            shellLayout.Name = "shellLayout";
            shellLayout.RowCount = 4;
            shellLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            shellLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            shellLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            shellLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            shellLayout.Size = new Size(918, 578);
            shellLayout.TabIndex = 0;
            // 
            // headerPanel
            // 
            headerPanel.AutoSize = true;
            headerPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            headerPanel.BackColor = Color.FromArgb(26, 21, 24);
            headerPanel.Controls.Add(headerGrid);
            headerPanel.Dock = DockStyle.Fill;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Margin = new Padding(0);
            headerPanel.Name = "headerPanel";
            headerPanel.Padding = new Padding(18, 12, 14, 13);
            headerPanel.Size = new Size(918, 59);
            headerPanel.TabIndex = 0;
            headerPanel.Paint += headerPanel_Paint;
            // 
            // headerGrid
            // 
            headerGrid.AutoSize = true;
            headerGrid.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            headerGrid.BackColor = Color.Transparent;
            headerGrid.ColumnCount = 4;
            headerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            headerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            headerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            headerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            headerGrid.Controls.Add(lblTitle, 0, 0);
            headerGrid.Controls.Add(lblProcBadge, 1, 0);
            headerGrid.Controls.Add(btnTheme, 2, 0);
            headerGrid.Controls.Add(winBtnFlow, 3, 0);
            headerGrid.Dock = DockStyle.Fill;
            headerGrid.Location = new Point(18, 12);
            headerGrid.Margin = new Padding(0);
            headerGrid.Name = "headerGrid";
            headerGrid.RowCount = 1;
            headerGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            headerGrid.Size = new Size(886, 34);
            headerGrid.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Left;
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Consolas", 11.5F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(223, 215, 219);
            lblTitle.Location = new Point(0, 8);
            lblTitle.Margin = new Padding(0, 0, 12, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(154, 18);
            lblTitle.TabIndex = 0;
            lblTitle.Text = ">_ yt-dlp Console";
            // 
            // lblProcBadge
            // 
            lblProcBadge.Anchor = AnchorStyles.Left;
            lblProcBadge.AutoSize = true;
            lblProcBadge.BackColor = Color.FromArgb(38, 31, 35);
            lblProcBadge.Font = new Font("Consolas", 8.5F);
            lblProcBadge.ForeColor = Color.FromArgb(125, 111, 119);
            lblProcBadge.Location = new Point(166, 6);
            lblProcBadge.Margin = new Padding(0);
            lblProcBadge.Name = "lblProcBadge";
            lblProcBadge.Padding = new Padding(10, 4, 10, 4);
            lblProcBadge.Size = new Size(51, 22);
            lblProcBadge.TabIndex = 1;
            lblProcBadge.Text = "IDLE";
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
            // winBtnFlow
            // 
            winBtnFlow.Anchor = AnchorStyles.Right;
            winBtnFlow.AutoSize = true;
            winBtnFlow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            winBtnFlow.BackColor = Color.Transparent;
            winBtnFlow.Controls.Add(btnMin);
            winBtnFlow.Controls.Add(btnClose);
            winBtnFlow.Location = new Point(810, 0);
            winBtnFlow.Margin = new Padding(0);
            winBtnFlow.Name = "winBtnFlow";
            winBtnFlow.Size = new Size(76, 34);
            winBtnFlow.TabIndex = 3;
            winBtnFlow.WrapContents = false;
            // 
            // btnMin
            // 
            btnMin.BackColor = Color.Transparent;
            btnMin.HoverBackColor = Color.FromArgb(53, 43, 49);
            btnMin.HoverIconColor = Color.FromArgb(236, 229, 232);
            btnMin.IconColor = Color.FromArgb(236, 229, 232);
            btnMin.Kind = YTDLPGUI.Controls.M3WindowButtonKind.Minimize;
            btnMin.Location = new Point(0, 0);
            btnMin.Margin = new Padding(0, 0, 8, 0);
            btnMin.Name = "btnMin";
            btnMin.NormalBackColor = Color.FromArgb(38, 31, 35);
            btnMin.Size = new Size(34, 34);
            btnMin.TabIndex = 0;
            btnMin.Click += btnMin_Click;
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
            // filterPanel
            // 
            filterPanel.AutoSize = true;
            filterPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            filterPanel.BackColor = Color.FromArgb(17, 14, 16);
            filterPanel.Controls.Add(filterGrid);
            filterPanel.Dock = DockStyle.Fill;
            filterPanel.Location = new Point(0, 59);
            filterPanel.Margin = new Padding(0);
            filterPanel.Name = "filterPanel";
            filterPanel.Padding = new Padding(18, 9, 18, 10);
            filterPanel.Size = new Size(918, 49);
            filterPanel.TabIndex = 1;
            filterPanel.Paint += filterPanel_Paint;
            // 
            // filterGrid
            // 
            filterGrid.AutoSize = true;
            filterGrid.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            filterGrid.BackColor = Color.Transparent;
            filterGrid.ColumnCount = 2;
            filterGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            filterGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            filterGrid.Controls.Add(filterFlow, 0, 0);
            filterGrid.Controls.Add(lblCounts, 1, 0);
            filterGrid.Dock = DockStyle.Fill;
            filterGrid.Location = new Point(18, 9);
            filterGrid.Margin = new Padding(0);
            filterGrid.Name = "filterGrid";
            filterGrid.RowCount = 1;
            filterGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            filterGrid.Size = new Size(882, 30);
            filterGrid.TabIndex = 0;
            // 
            // filterFlow
            // 
            filterFlow.Anchor = AnchorStyles.Left;
            filterFlow.AutoSize = true;
            filterFlow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            filterFlow.BackColor = Color.Transparent;
            filterFlow.Controls.Add(btnFilterAll);
            filterFlow.Controls.Add(btnFilterStdout);
            filterFlow.Controls.Add(btnFilterStderr);
            filterFlow.Location = new Point(0, 0);
            filterFlow.Margin = new Padding(0);
            filterFlow.Name = "filterFlow";
            filterFlow.Size = new Size(340, 30);
            filterFlow.TabIndex = 0;
            filterFlow.WrapContents = false;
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
            // lblCounts
            // 
            lblCounts.Anchor = AnchorStyles.Right;
            lblCounts.AutoSize = true;
            lblCounts.BackColor = Color.Transparent;
            lblCounts.Font = new Font("Consolas", 8.5F);
            lblCounts.ForeColor = Color.FromArgb(125, 111, 119);
            lblCounts.Location = new Point(782, 8);
            lblCounts.Margin = new Padding(0);
            lblCounts.Name = "lblCounts";
            lblCounts.Size = new Size(100, 14);
            lblCounts.TabIndex = 1;
            lblCounts.Text = "WARN 0 · ERR 0";
            // 
            // bodyHost
            // 
            bodyHost.BackColor = Color.FromArgb(12, 10, 11);
            bodyHost.Controls.Add(rtbLog);
            bodyHost.Dock = DockStyle.Fill;
            bodyHost.Location = new Point(0, 108);
            bodyHost.Margin = new Padding(0);
            bodyHost.Name = "bodyHost";
            bodyHost.Padding = new Padding(18, 12, 12, 12);
            bodyHost.Size = new Size(918, 412);
            bodyHost.TabIndex = 2;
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
            // footerPanel
            // 
            footerPanel.AutoSize = true;
            footerPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            footerPanel.BackColor = Color.FromArgb(26, 21, 24);
            footerPanel.Controls.Add(footerGrid);
            footerPanel.Dock = DockStyle.Fill;
            footerPanel.Location = new Point(0, 520);
            footerPanel.Margin = new Padding(0);
            footerPanel.Name = "footerPanel";
            footerPanel.Padding = new Padding(18, 12, 18, 12);
            footerPanel.Size = new Size(918, 58);
            footerPanel.TabIndex = 3;
            footerPanel.Paint += footerPanel_Paint;
            // 
            // footerGrid
            // 
            footerGrid.AutoSize = true;
            footerGrid.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            footerGrid.BackColor = Color.Transparent;
            footerGrid.ColumnCount = 2;
            footerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            footerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            footerGrid.Controls.Add(lblLineStats, 0, 0);
            footerGrid.Controls.Add(footerRight, 1, 0);
            footerGrid.Dock = DockStyle.Fill;
            footerGrid.Location = new Point(18, 12);
            footerGrid.Margin = new Padding(0);
            footerGrid.Name = "footerGrid";
            footerGrid.RowCount = 1;
            footerGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            footerGrid.Size = new Size(882, 34);
            footerGrid.TabIndex = 0;
            // 
            // lblLineStats
            // 
            lblLineStats.Anchor = AnchorStyles.Left;
            lblLineStats.AutoSize = true;
            lblLineStats.BackColor = Color.Transparent;
            lblLineStats.Font = new Font("Consolas", 8.5F);
            lblLineStats.ForeColor = Color.FromArgb(125, 111, 119);
            lblLineStats.Location = new Point(0, 10);
            lblLineStats.Margin = new Padding(0);
            lblLineStats.Name = "lblLineStats";
            lblLineStats.Size = new Size(112, 14);
            lblLineStats.TabIndex = 0;
            lblLineStats.Text = "0 / 800 lines";
            // 
            // footerRight
            // 
            footerRight.Anchor = AnchorStyles.Right;
            footerRight.AutoSize = true;
            footerRight.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            footerRight.BackColor = Color.Transparent;
            footerRight.Controls.Add(lblAutoScroll);
            footerRight.Controls.Add(swAutoScroll);
            footerRight.Controls.Add(btnCopy);
            footerRight.Controls.Add(btnClear);
            footerRight.Location = new Point(575, 0);
            footerRight.Margin = new Padding(0);
            footerRight.Name = "footerRight";
            footerRight.Size = new Size(307, 34);
            footerRight.TabIndex = 1;
            footerRight.WrapContents = false;
            // 
            // lblAutoScroll
            // 
            lblAutoScroll.Anchor = AnchorStyles.Left;
            lblAutoScroll.AutoSize = true;
            lblAutoScroll.BackColor = Color.Transparent;
            lblAutoScroll.Font = new Font("Microsoft JhengHei UI", 9.5F);
            lblAutoScroll.ForeColor = Color.FromArgb(125, 111, 119);
            lblAutoScroll.Location = new Point(0, 9);
            lblAutoScroll.Margin = new Padding(0, 0, 8, 0);
            lblAutoScroll.Name = "lblAutoScroll";
            lblAutoScroll.Size = new Size(59, 17);
            lblAutoScroll.TabIndex = 0;
            lblAutoScroll.Text = "自動捲動";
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
            Controls.Add(shellLayout);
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
            footerRight.ResumeLayout(false);
            footerRight.PerformLayout();
            footerGrid.ResumeLayout(false);
            footerGrid.PerformLayout();
            footerPanel.ResumeLayout(false);
            footerPanel.PerformLayout();
            bodyHost.ResumeLayout(false);
            filterFlow.ResumeLayout(false);
            filterFlow.PerformLayout();
            filterGrid.ResumeLayout(false);
            filterGrid.PerformLayout();
            filterPanel.ResumeLayout(false);
            filterPanel.PerformLayout();
            winBtnFlow.ResumeLayout(false);
            winBtnFlow.PerformLayout();
            headerGrid.ResumeLayout(false);
            headerGrid.PerformLayout();
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            shellLayout.ResumeLayout(false);
            shellLayout.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel shellLayout;
        private Panel headerPanel;
        private TableLayoutPanel headerGrid;
        private Label lblTitle;
        private Label lblProcBadge;
        private YTDLPGUI.Controls.M3Button btnTheme;
        private FlowLayoutPanel winBtnFlow;
        private YTDLPGUI.Controls.M3WindowButton btnMin;
        private YTDLPGUI.Controls.M3WindowButton btnClose;
        private Panel filterPanel;
        private TableLayoutPanel filterGrid;
        private FlowLayoutPanel filterFlow;
        private YTDLPGUI.Controls.M3Button btnFilterAll;
        private YTDLPGUI.Controls.M3Button btnFilterStdout;
        private YTDLPGUI.Controls.M3Button btnFilterStderr;
        private Label lblCounts;
        private Panel bodyHost;
        private RichTextBox rtbLog;
        private Panel footerPanel;
        private TableLayoutPanel footerGrid;
        private Label lblLineStats;
        private FlowLayoutPanel footerRight;
        private Label lblAutoScroll;
        private YTDLPGUI.Controls.M3ToggleSwitch swAutoScroll;
        private YTDLPGUI.Controls.M3Button btnCopy;
        private YTDLPGUI.Controls.M3Button btnClear;
    }
}
