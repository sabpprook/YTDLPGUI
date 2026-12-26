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
            tlpShell = new TableLayoutPanel();
            pnlHeader = new Panel();
            tlpHeader = new TableLayoutPanel();
            badgeIcon = new YTDLPGUI.Controls.M3IconBadge();
            lbTitle = new Label();
            btnClose = new YTDLPGUI.Controls.M3WindowButton();
            cardBody = new YTDLPGUI.Controls.M3Card();
            tlpBody = new TableLayoutPanel();
            lbStatus = new Label();
            lbUpdateApp = new Label();
            swUpdateApp = new YTDLPGUI.Controls.M3ToggleSwitch();
            lbUpdateYtDlp = new Label();
            swUpdateYtDlp = new YTDLPGUI.Controls.M3ToggleSwitch();
            lbUpdateFFmpeg = new Label();
            swUpdateFFmpeg = new YTDLPGUI.Controls.M3ToggleSwitch();
            lbUpdateDeno = new Label();
            swUpdateDeno = new YTDLPGUI.Controls.M3ToggleSwitch();
            progUpdate = new YTDLPGUI.Controls.M3LinearProgressBar();
            flpFooter = new FlowLayoutPanel();
            btnStart = new YTDLPGUI.Controls.M3Button();
            btnCancel = new YTDLPGUI.Controls.M3Button();
            tlpShell.SuspendLayout();
            pnlHeader.SuspendLayout();
            tlpHeader.SuspendLayout();
            cardBody.SuspendLayout();
            tlpBody.SuspendLayout();
            flpFooter.SuspendLayout();
            SuspendLayout();
            // 
            // tlpShell
            // 
            tlpShell.BackColor = Color.FromArgb(250, 248, 249);
            tlpShell.ColumnCount = 1;
            tlpShell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpShell.Controls.Add(pnlHeader, 0, 0);
            tlpShell.Controls.Add(cardBody, 0, 1);
            tlpShell.Controls.Add(flpFooter, 0, 2);
            tlpShell.Dock = DockStyle.Fill;
            tlpShell.Location = new Point(1, 1);
            tlpShell.Margin = new Padding(0);
            tlpShell.Name = "tlpShell";
            tlpShell.RowCount = 3;
            tlpShell.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpShell.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpShell.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpShell.Size = new Size(474, 390);
            tlpShell.TabIndex = 0;
            // 
            // pnlHeader
            // 
            pnlHeader.AutoSize = true;
            pnlHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(tlpHeader);
            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(16, 12, 12, 13);
            pnlHeader.Size = new Size(474, 59);
            pnlHeader.TabIndex = 0;
            pnlHeader.Paint += pnlHeader_Paint;
            // 
            // tlpHeader
            // 
            tlpHeader.AutoSize = true;
            tlpHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpHeader.BackColor = Color.Transparent;
            tlpHeader.ColumnCount = 3;
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpHeader.Controls.Add(badgeIcon, 0, 0);
            tlpHeader.Controls.Add(lbTitle, 1, 0);
            tlpHeader.Controls.Add(btnClose, 2, 0);
            tlpHeader.Dock = DockStyle.Fill;
            tlpHeader.Location = new Point(16, 12);
            tlpHeader.Margin = new Padding(0);
            tlpHeader.Name = "tlpHeader";
            tlpHeader.RowCount = 1;
            tlpHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpHeader.Size = new Size(446, 34);
            tlpHeader.TabIndex = 0;
            // 
            // badgeIcon
            // 
            badgeIcon.Anchor = AnchorStyles.Left;
            badgeIcon.BackColor = Color.Transparent;
            badgeIcon.Font = new Font("Microsoft JhengHei UI", 11F, FontStyle.Bold);
            badgeIcon.Glyph = "↓";
            badgeIcon.Location = new Point(0, 2);
            badgeIcon.Margin = new Padding(0, 0, 8, 0);
            badgeIcon.Name = "badgeIcon";
            badgeIcon.Size = new Size(30, 30);
            badgeIcon.TabIndex = 0;
            // 
            // lbTitle
            // 
            lbTitle.Anchor = AnchorStyles.Left;
            lbTitle.AutoSize = true;
            lbTitle.BackColor = Color.Transparent;
            lbTitle.Font = new Font("Microsoft JhengHei UI", 11.5F, FontStyle.Bold);
            lbTitle.ForeColor = Color.FromArgb(24, 20, 22);
            lbTitle.Location = new Point(41, 18);
            lbTitle.Name = "lbTitle";
            lbTitle.Size = new Size(121, 20);
            lbTitle.TabIndex = 1;
            lbTitle.Text = "程式與核心更新";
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
            // cardBody
            // 
            cardBody.BackColor = Color.Transparent;
            cardBody.Controls.Add(tlpBody);
            cardBody.CornerRadius = 18;
            cardBody.Dock = DockStyle.Fill;
            cardBody.Location = new Point(16, 73);
            cardBody.Margin = new Padding(16, 14, 16, 4);
            cardBody.Name = "cardBody";
            cardBody.Padding = new Padding(18, 14, 18, 14);
            cardBody.Size = new Size(442, 249);
            cardBody.TabIndex = 1;
            // 
            // tlpBody
            // 
            tlpBody.BackColor = Color.Transparent;
            tlpBody.ColumnCount = 2;
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpBody.Controls.Add(lbStatus, 0, 0);
            tlpBody.Controls.Add(lbUpdateApp, 0, 1);
            tlpBody.Controls.Add(swUpdateApp, 1, 1);
            tlpBody.Controls.Add(lbUpdateYtDlp, 0, 2);
            tlpBody.Controls.Add(swUpdateYtDlp, 1, 2);
            tlpBody.Controls.Add(lbUpdateFFmpeg, 0, 3);
            tlpBody.Controls.Add(swUpdateFFmpeg, 1, 3);
            tlpBody.Controls.Add(lbUpdateDeno, 0, 4);
            tlpBody.Controls.Add(swUpdateDeno, 1, 4);
            tlpBody.Controls.Add(progUpdate, 0, 5);
            tlpBody.Dock = DockStyle.Fill;
            tlpBody.Location = new Point(18, 14);
            tlpBody.Name = "tlpBody";
            tlpBody.RowCount = 6;
            tlpBody.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpBody.Size = new Size(406, 221);
            tlpBody.TabIndex = 0;
            // 
            // lbStatus
            // 
            lbStatus.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lbStatus.AutoEllipsis = true;
            lbStatus.BackColor = Color.Transparent;
            tlpBody.SetColumnSpan(lbStatus, 2);
            lbStatus.Font = new Font("Microsoft JhengHei UI", 9.5F);
            lbStatus.ForeColor = Color.FromArgb(108, 97, 102);
            lbStatus.Location = new Point(0, 0);
            lbStatus.Margin = new Padding(0, 0, 0, 6);
            lbStatus.Name = "lbStatus";
            lbStatus.Size = new Size(406, 26);
            lbStatus.TabIndex = 0;
            lbStatus.Text = "請選擇要更新的項目（僅更新核心檔免重啟程式）。";
            lbStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbUpdateApp
            // 
            lbUpdateApp.Anchor = AnchorStyles.Left;
            lbUpdateApp.AutoSize = true;
            lbUpdateApp.BackColor = Color.Transparent;
            lbUpdateApp.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lbUpdateApp.ForeColor = Color.FromArgb(24, 20, 22);
            lbUpdateApp.Location = new Point(0, 43);
            lbUpdateApp.Margin = new Padding(0, 5, 0, 5);
            lbUpdateApp.Name = "lbUpdateApp";
            lbUpdateApp.Size = new Size(101, 18);
            lbUpdateApp.TabIndex = 1;
            lbUpdateApp.Text = "更新 UI 主程式";
            // 
            // swUpdateApp
            // 
            swUpdateApp.Anchor = AnchorStyles.Right;
            swUpdateApp.BackColor = Color.Transparent;
            swUpdateApp.Checked = false;
            swUpdateApp.Location = new Point(358, 38);
            swUpdateApp.Margin = new Padding(0, 6, 0, 6);
            swUpdateApp.MinimumSize = new Size(48, 28);
            swUpdateApp.Name = "swUpdateApp";
            swUpdateApp.Size = new Size(48, 28);
            swUpdateApp.TabIndex = 2;
            // 
            // lbUpdateYtDlp
            // 
            lbUpdateYtDlp.Anchor = AnchorStyles.Left;
            lbUpdateYtDlp.AutoSize = true;
            lbUpdateYtDlp.BackColor = Color.Transparent;
            lbUpdateYtDlp.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lbUpdateYtDlp.ForeColor = Color.FromArgb(24, 20, 22);
            lbUpdateYtDlp.Location = new Point(0, 83);
            lbUpdateYtDlp.Margin = new Padding(0, 5, 0, 5);
            lbUpdateYtDlp.Name = "lbUpdateYtDlp";
            lbUpdateYtDlp.Size = new Size(88, 18);
            lbUpdateYtDlp.TabIndex = 3;
            lbUpdateYtDlp.Text = "更新 yt-dlp";
            // 
            // swUpdateYtDlp
            // 
            swUpdateYtDlp.Anchor = AnchorStyles.Right;
            swUpdateYtDlp.BackColor = Color.Transparent;
            swUpdateYtDlp.Checked = true;
            swUpdateYtDlp.Location = new Point(358, 78);
            swUpdateYtDlp.Margin = new Padding(0, 6, 0, 6);
            swUpdateYtDlp.MinimumSize = new Size(48, 28);
            swUpdateYtDlp.Name = "swUpdateYtDlp";
            swUpdateYtDlp.Size = new Size(48, 28);
            swUpdateYtDlp.TabIndex = 4;
            // 
            // lbUpdateFFmpeg
            // 
            lbUpdateFFmpeg.Anchor = AnchorStyles.Left;
            lbUpdateFFmpeg.AutoSize = true;
            lbUpdateFFmpeg.BackColor = Color.Transparent;
            lbUpdateFFmpeg.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lbUpdateFFmpeg.ForeColor = Color.FromArgb(24, 20, 22);
            lbUpdateFFmpeg.Location = new Point(0, 123);
            lbUpdateFFmpeg.Margin = new Padding(0, 5, 0, 5);
            lbUpdateFFmpeg.Name = "lbUpdateFFmpeg";
            lbUpdateFFmpeg.Size = new Size(92, 18);
            lbUpdateFFmpeg.TabIndex = 5;
            lbUpdateFFmpeg.Text = "更新 FFmpeg";
            // 
            // swUpdateFFmpeg
            // 
            swUpdateFFmpeg.Anchor = AnchorStyles.Right;
            swUpdateFFmpeg.BackColor = Color.Transparent;
            swUpdateFFmpeg.Checked = false;
            swUpdateFFmpeg.Location = new Point(358, 118);
            swUpdateFFmpeg.Margin = new Padding(0, 6, 0, 6);
            swUpdateFFmpeg.MinimumSize = new Size(48, 28);
            swUpdateFFmpeg.Name = "swUpdateFFmpeg";
            swUpdateFFmpeg.Size = new Size(48, 28);
            swUpdateFFmpeg.TabIndex = 6;
            // 
            // lbUpdateDeno
            // 
            lbUpdateDeno.Anchor = AnchorStyles.Left;
            lbUpdateDeno.AutoSize = true;
            lbUpdateDeno.BackColor = Color.Transparent;
            lbUpdateDeno.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lbUpdateDeno.ForeColor = Color.FromArgb(24, 20, 22);
            lbUpdateDeno.Location = new Point(0, 163);
            lbUpdateDeno.Margin = new Padding(0, 5, 0, 5);
            lbUpdateDeno.Name = "lbUpdateDeno";
            lbUpdateDeno.Size = new Size(76, 18);
            lbUpdateDeno.TabIndex = 7;
            lbUpdateDeno.Text = "更新 Deno";
            // 
            // swUpdateDeno
            // 
            swUpdateDeno.Anchor = AnchorStyles.Right;
            swUpdateDeno.BackColor = Color.Transparent;
            swUpdateDeno.Checked = false;
            swUpdateDeno.Location = new Point(358, 158);
            swUpdateDeno.Margin = new Padding(0, 6, 0, 6);
            swUpdateDeno.MinimumSize = new Size(48, 28);
            swUpdateDeno.Name = "swUpdateDeno";
            swUpdateDeno.Size = new Size(48, 28);
            swUpdateDeno.TabIndex = 8;
            // 
            // progUpdate
            // 
            progUpdate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            progUpdate.BackColor = Color.White;
            tlpBody.SetColumnSpan(progUpdate, 2);
            progUpdate.Location = new Point(0, 204);
            progUpdate.Margin = new Padding(0, 12, 0, 2);
            progUpdate.Name = "progUpdate";
            progUpdate.Size = new Size(406, 10);
            progUpdate.TabIndex = 9;
            // 
            // flpFooter
            // 
            flpFooter.AutoSize = true;
            flpFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpFooter.BackColor = Color.FromArgb(250, 248, 249);
            flpFooter.Controls.Add(btnStart);
            flpFooter.Controls.Add(btnCancel);
            flpFooter.Dock = DockStyle.Fill;
            flpFooter.FlowDirection = FlowDirection.RightToLeft;
            flpFooter.Location = new Point(0, 326);
            flpFooter.Margin = new Padding(0);
            flpFooter.Name = "flpFooter";
            flpFooter.Padding = new Padding(16, 10, 16, 14);
            flpFooter.Size = new Size(474, 64);
            flpFooter.TabIndex = 2;
            flpFooter.WrapContents = false;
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
            Controls.Add(tlpShell);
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
            tlpShell.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            tlpHeader.ResumeLayout(false);
            tlpHeader.PerformLayout();
            cardBody.ResumeLayout(false);
            tlpBody.ResumeLayout(false);
            tlpBody.PerformLayout();
            flpFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpShell;
        private Panel pnlHeader;
        private TableLayoutPanel tlpHeader;
        private YTDLPGUI.Controls.M3IconBadge badgeIcon;
        private Label lbTitle;
        private YTDLPGUI.Controls.M3WindowButton btnClose;
        private YTDLPGUI.Controls.M3Card cardBody;
        private TableLayoutPanel tlpBody;
        private Label lbStatus;
        private Label lbUpdateApp;
        private YTDLPGUI.Controls.M3ToggleSwitch swUpdateApp;
        private Label lbUpdateYtDlp;
        private YTDLPGUI.Controls.M3ToggleSwitch swUpdateYtDlp;
        private Label lbUpdateFFmpeg;
        private YTDLPGUI.Controls.M3ToggleSwitch swUpdateFFmpeg;
        private Label lbUpdateDeno;
        private YTDLPGUI.Controls.M3ToggleSwitch swUpdateDeno;
        private YTDLPGUI.Controls.M3LinearProgressBar progUpdate;
        private FlowLayoutPanel flpFooter;
        private YTDLPGUI.Controls.M3Button btnStart;
        private YTDLPGUI.Controls.M3Button btnCancel;
    }
}
