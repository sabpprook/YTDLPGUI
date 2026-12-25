namespace YTDLPGUI
{
    partial class fmUpdate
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
            iconBadge = new YTDLPGUI.Controls.M3IconBadge();
            lblTitle = new Label();
            btnClose = new YTDLPGUI.Controls.M3WindowButton();
            bodyCard = new YTDLPGUI.Controls.M3Card();
            bodyGrid = new TableLayoutPanel();
            lblStatus = new Label();
            lblUpdateApp = new Label();
            sw_UpdateApp = new YTDLPGUI.Controls.M3ToggleSwitch();
            lblUpdateYtDlp = new Label();
            sw_UpdateYtDlp = new YTDLPGUI.Controls.M3ToggleSwitch();
            lblUpdateFfmpeg = new Label();
            sw_UpdateFfmpeg = new YTDLPGUI.Controls.M3ToggleSwitch();
            lblUpdateDeno = new Label();
            sw_UpdateDeno = new YTDLPGUI.Controls.M3ToggleSwitch();
            progressBar = new YTDLPGUI.Controls.M3LinearProgressBar();
            footerFlow = new FlowLayoutPanel();
            btnStart = new YTDLPGUI.Controls.M3Button();
            btnCancel = new YTDLPGUI.Controls.M3Button();
            shellLayout.SuspendLayout();
            headerPanel.SuspendLayout();
            headerGrid.SuspendLayout();
            bodyCard.SuspendLayout();
            bodyGrid.SuspendLayout();
            footerFlow.SuspendLayout();
            SuspendLayout();
            // 
            // shellLayout
            // 
            shellLayout.BackColor = Color.FromArgb(250, 248, 249);
            shellLayout.ColumnCount = 1;
            shellLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            shellLayout.Controls.Add(headerPanel, 0, 0);
            shellLayout.Controls.Add(bodyCard, 0, 1);
            shellLayout.Controls.Add(footerFlow, 0, 2);
            shellLayout.Dock = DockStyle.Fill;
            shellLayout.Location = new Point(1, 1);
            shellLayout.Margin = new Padding(0);
            shellLayout.Name = "shellLayout";
            shellLayout.RowCount = 3;
            shellLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            shellLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            shellLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            shellLayout.Size = new Size(474, 390);
            shellLayout.TabIndex = 0;
            // 
            // headerPanel
            // 
            headerPanel.AutoSize = true;
            headerPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            headerPanel.BackColor = Color.White;
            headerPanel.Controls.Add(headerGrid);
            headerPanel.Dock = DockStyle.Fill;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Margin = new Padding(0);
            headerPanel.Name = "headerPanel";
            headerPanel.Padding = new Padding(16, 12, 12, 13);
            headerPanel.Size = new Size(474, 59);
            headerPanel.TabIndex = 0;
            headerPanel.Paint += headerPanel_Paint;
            // 
            // headerGrid
            // 
            headerGrid.AutoSize = true;
            headerGrid.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            headerGrid.BackColor = Color.Transparent;
            headerGrid.ColumnCount = 3;
            headerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            headerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            headerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            headerGrid.Controls.Add(iconBadge, 0, 0);
            headerGrid.Controls.Add(lblTitle, 1, 0);
            headerGrid.Controls.Add(btnClose, 2, 0);
            headerGrid.Dock = DockStyle.Fill;
            headerGrid.Location = new Point(16, 12);
            headerGrid.Margin = new Padding(0);
            headerGrid.Name = "headerGrid";
            headerGrid.RowCount = 1;
            headerGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            headerGrid.Size = new Size(446, 34);
            headerGrid.TabIndex = 0;
            // 
            // iconBadge
            // 
            iconBadge.Anchor = AnchorStyles.Left;
            iconBadge.BackColor = Color.Transparent;
            iconBadge.Font = new Font("Microsoft JhengHei UI", 11F, FontStyle.Bold);
            iconBadge.Glyph = "↓";
            iconBadge.Location = new Point(0, 2);
            iconBadge.Margin = new Padding(0, 0, 8, 0);
            iconBadge.Name = "iconBadge";
            iconBadge.Size = new Size(30, 30);
            iconBadge.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Left;
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Microsoft JhengHei UI", 11.5F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(24, 20, 22);
            lblTitle.Location = new Point(41, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(121, 20);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "程式與核心更新";
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Right;
            btnClose.BackColor = Color.Transparent;
            btnClose.Location = new Point(396, 11);
            btnClose.Margin = new Padding(0);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(34, 34);
            btnClose.TabIndex = 2;
            btnClose.Click += btnCancel_Click;
            // 
            // bodyCard
            // 
            bodyCard.BackColor = Color.Transparent;
            bodyCard.Controls.Add(bodyGrid);
            bodyCard.CornerRadius = 18;
            bodyCard.Dock = DockStyle.Fill;
            bodyCard.Location = new Point(16, 73);
            bodyCard.Margin = new Padding(16, 14, 16, 4);
            bodyCard.Name = "bodyCard";
            bodyCard.Padding = new Padding(18, 14, 18, 14);
            bodyCard.Size = new Size(442, 249);
            bodyCard.TabIndex = 1;
            // 
            // bodyGrid
            // 
            bodyGrid.BackColor = Color.Transparent;
            bodyGrid.ColumnCount = 2;
            bodyGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            bodyGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            bodyGrid.Controls.Add(lblStatus, 0, 0);
            bodyGrid.Controls.Add(lblUpdateApp, 0, 1);
            bodyGrid.Controls.Add(sw_UpdateApp, 1, 1);
            bodyGrid.Controls.Add(lblUpdateYtDlp, 0, 2);
            bodyGrid.Controls.Add(sw_UpdateYtDlp, 1, 2);
            bodyGrid.Controls.Add(lblUpdateFfmpeg, 0, 3);
            bodyGrid.Controls.Add(sw_UpdateFfmpeg, 1, 3);
            bodyGrid.Controls.Add(lblUpdateDeno, 0, 4);
            bodyGrid.Controls.Add(sw_UpdateDeno, 1, 4);
            bodyGrid.Controls.Add(progressBar, 0, 5);
            bodyGrid.Dock = DockStyle.Fill;
            bodyGrid.Location = new Point(18, 14);
            bodyGrid.Name = "bodyGrid";
            bodyGrid.RowCount = 6;
            bodyGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            bodyGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            bodyGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            bodyGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            bodyGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            bodyGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            bodyGrid.Size = new Size(406, 221);
            bodyGrid.TabIndex = 0;
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.AutoEllipsis = true;
            lblStatus.BackColor = Color.Transparent;
            bodyGrid.SetColumnSpan(lblStatus, 2);
            lblStatus.Font = new Font("Microsoft JhengHei UI", 9.5F);
            lblStatus.ForeColor = Color.FromArgb(108, 97, 102);
            lblStatus.Location = new Point(0, 0);
            lblStatus.Margin = new Padding(0, 0, 0, 6);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(406, 26);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "請選擇要更新的項目（僅更新核心檔免重啟程式）。";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblUpdateApp
            // 
            lblUpdateApp.Anchor = AnchorStyles.Left;
            lblUpdateApp.AutoSize = true;
            lblUpdateApp.BackColor = Color.Transparent;
            lblUpdateApp.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lblUpdateApp.ForeColor = Color.FromArgb(24, 20, 22);
            lblUpdateApp.Location = new Point(0, 43);
            lblUpdateApp.Margin = new Padding(0, 5, 0, 5);
            lblUpdateApp.Name = "lblUpdateApp";
            lblUpdateApp.Size = new Size(101, 18);
            lblUpdateApp.TabIndex = 1;
            lblUpdateApp.Text = "更新 UI 主程式";
            // 
            // sw_UpdateApp
            // 
            sw_UpdateApp.Anchor = AnchorStyles.Right;
            sw_UpdateApp.BackColor = Color.Transparent;
            sw_UpdateApp.Checked = false;
            sw_UpdateApp.Location = new Point(358, 38);
            sw_UpdateApp.Margin = new Padding(0, 6, 0, 6);
            sw_UpdateApp.MinimumSize = new Size(48, 28);
            sw_UpdateApp.Name = "sw_UpdateApp";
            sw_UpdateApp.Size = new Size(48, 28);
            sw_UpdateApp.TabIndex = 2;
            // 
            // lblUpdateYtDlp
            // 
            lblUpdateYtDlp.Anchor = AnchorStyles.Left;
            lblUpdateYtDlp.AutoSize = true;
            lblUpdateYtDlp.BackColor = Color.Transparent;
            lblUpdateYtDlp.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lblUpdateYtDlp.ForeColor = Color.FromArgb(24, 20, 22);
            lblUpdateYtDlp.Location = new Point(0, 83);
            lblUpdateYtDlp.Margin = new Padding(0, 5, 0, 5);
            lblUpdateYtDlp.Name = "lblUpdateYtDlp";
            lblUpdateYtDlp.Size = new Size(88, 18);
            lblUpdateYtDlp.TabIndex = 3;
            lblUpdateYtDlp.Text = "更新 yt-dlp";
            // 
            // sw_UpdateYtDlp
            // 
            sw_UpdateYtDlp.Anchor = AnchorStyles.Right;
            sw_UpdateYtDlp.BackColor = Color.Transparent;
            sw_UpdateYtDlp.Checked = true;
            sw_UpdateYtDlp.Location = new Point(358, 78);
            sw_UpdateYtDlp.Margin = new Padding(0, 6, 0, 6);
            sw_UpdateYtDlp.MinimumSize = new Size(48, 28);
            sw_UpdateYtDlp.Name = "sw_UpdateYtDlp";
            sw_UpdateYtDlp.Size = new Size(48, 28);
            sw_UpdateYtDlp.TabIndex = 4;
            // 
            // lblUpdateFfmpeg
            // 
            lblUpdateFfmpeg.Anchor = AnchorStyles.Left;
            lblUpdateFfmpeg.AutoSize = true;
            lblUpdateFfmpeg.BackColor = Color.Transparent;
            lblUpdateFfmpeg.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lblUpdateFfmpeg.ForeColor = Color.FromArgb(24, 20, 22);
            lblUpdateFfmpeg.Location = new Point(0, 123);
            lblUpdateFfmpeg.Margin = new Padding(0, 5, 0, 5);
            lblUpdateFfmpeg.Name = "lblUpdateFfmpeg";
            lblUpdateFfmpeg.Size = new Size(92, 18);
            lblUpdateFfmpeg.TabIndex = 5;
            lblUpdateFfmpeg.Text = "更新 FFmpeg";
            // 
            // sw_UpdateFfmpeg
            // 
            sw_UpdateFfmpeg.Anchor = AnchorStyles.Right;
            sw_UpdateFfmpeg.BackColor = Color.Transparent;
            sw_UpdateFfmpeg.Checked = false;
            sw_UpdateFfmpeg.Location = new Point(358, 118);
            sw_UpdateFfmpeg.Margin = new Padding(0, 6, 0, 6);
            sw_UpdateFfmpeg.MinimumSize = new Size(48, 28);
            sw_UpdateFfmpeg.Name = "sw_UpdateFfmpeg";
            sw_UpdateFfmpeg.Size = new Size(48, 28);
            sw_UpdateFfmpeg.TabIndex = 6;
            // 
            // lblUpdateDeno
            // 
            lblUpdateDeno.Anchor = AnchorStyles.Left;
            lblUpdateDeno.AutoSize = true;
            lblUpdateDeno.BackColor = Color.Transparent;
            lblUpdateDeno.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lblUpdateDeno.ForeColor = Color.FromArgb(24, 20, 22);
            lblUpdateDeno.Location = new Point(0, 163);
            lblUpdateDeno.Margin = new Padding(0, 5, 0, 5);
            lblUpdateDeno.Name = "lblUpdateDeno";
            lblUpdateDeno.Size = new Size(76, 18);
            lblUpdateDeno.TabIndex = 7;
            lblUpdateDeno.Text = "更新 Deno";
            // 
            // sw_UpdateDeno
            // 
            sw_UpdateDeno.Anchor = AnchorStyles.Right;
            sw_UpdateDeno.BackColor = Color.Transparent;
            sw_UpdateDeno.Checked = false;
            sw_UpdateDeno.Location = new Point(358, 158);
            sw_UpdateDeno.Margin = new Padding(0, 6, 0, 6);
            sw_UpdateDeno.MinimumSize = new Size(48, 28);
            sw_UpdateDeno.Name = "sw_UpdateDeno";
            sw_UpdateDeno.Size = new Size(48, 28);
            sw_UpdateDeno.TabIndex = 8;
            // 
            // progressBar
            // 
            progressBar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            progressBar.BackColor = Color.White;
            bodyGrid.SetColumnSpan(progressBar, 2);
            progressBar.Location = new Point(0, 204);
            progressBar.Margin = new Padding(0, 12, 0, 2);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(406, 10);
            progressBar.TabIndex = 9;
            // 
            // footerFlow
            // 
            footerFlow.AutoSize = true;
            footerFlow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            footerFlow.BackColor = Color.FromArgb(250, 248, 249);
            footerFlow.Controls.Add(btnStart);
            footerFlow.Controls.Add(btnCancel);
            footerFlow.Dock = DockStyle.Fill;
            footerFlow.FlowDirection = FlowDirection.RightToLeft;
            footerFlow.Location = new Point(0, 326);
            footerFlow.Margin = new Padding(0);
            footerFlow.Name = "footerFlow";
            footerFlow.Padding = new Padding(16, 10, 16, 14);
            footerFlow.Size = new Size(474, 64);
            footerFlow.TabIndex = 2;
            footerFlow.WrapContents = false;
            // 
            // btnStart
            // 
            btnStart.BackColor = Color.Transparent;
            btnStart.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            btnStart.Location = new Point(314, 10);
            btnStart.Margin = new Padding(8, 0, 0, 0);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(112, 40);
            btnStart.TabIndex = 0;
            btnStart.Text = "開始更新";
            btnStart.Click += btnStart_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Transparent;
            btnCancel.ButtonStyle = YTDLPGUI.Controls.M3ButtonStyle.Outlined;
            btnCancel.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            btnCancel.Location = new Point(214, 10);
            btnCancel.Margin = new Padding(8, 0, 0, 0);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(92, 40);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "取消";
            btnCancel.Click += btnCancel_Click;
            // 
            // fmUpdate
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(236, 229, 232);
            ClientSize = new Size(476, 392);
            ControlBox = false;
            Controls.Add(shellLayout);
            Font = new Font("Microsoft JhengHei UI", 9.5F);
            FormBorderStyle = FormBorderStyle.None;
            KeyPreview = true;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "fmUpdate";
            Padding = new Padding(1);
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "程式與核心更新";
            FormClosing += fmUpdate_FormClosing;
            shellLayout.ResumeLayout(false);
            headerPanel.ResumeLayout(false);
            headerGrid.ResumeLayout(false);
            headerGrid.PerformLayout();
            bodyCard.ResumeLayout(false);
            bodyGrid.ResumeLayout(false);
            bodyGrid.PerformLayout();
            footerFlow.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel shellLayout;
        private Panel headerPanel;
        private TableLayoutPanel headerGrid;
        private YTDLPGUI.Controls.M3IconBadge iconBadge;
        private Label lblTitle;
        private YTDLPGUI.Controls.M3WindowButton btnClose;
        private YTDLPGUI.Controls.M3Card bodyCard;
        private TableLayoutPanel bodyGrid;
        private Label lblStatus;
        private Label lblUpdateApp;
        private YTDLPGUI.Controls.M3ToggleSwitch sw_UpdateApp;
        private Label lblUpdateYtDlp;
        private YTDLPGUI.Controls.M3ToggleSwitch sw_UpdateYtDlp;
        private Label lblUpdateFfmpeg;
        private YTDLPGUI.Controls.M3ToggleSwitch sw_UpdateFfmpeg;
        private Label lblUpdateDeno;
        private YTDLPGUI.Controls.M3ToggleSwitch sw_UpdateDeno;
        private YTDLPGUI.Controls.M3LinearProgressBar progressBar;
        private FlowLayoutPanel footerFlow;
        private YTDLPGUI.Controls.M3Button btnStart;
        private YTDLPGUI.Controls.M3Button btnCancel;
    }
}
