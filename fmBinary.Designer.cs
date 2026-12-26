namespace YTDLPGUI
{
    partial class fmBinary
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tlpShell = new TableLayoutPanel();
            pnlHeader = new Panel();
            tlpHeader = new TableLayoutPanel();
            lbTitle = new Label();
            btnClose = new YTDLPGUI.Controls.M3WindowButton();
            cardBody = new YTDLPGUI.Controls.M3Card();
            tlpBody = new TableLayoutPanel();
            lbYtDlp = new Label();
            lbFFmpeg = new Label();
            lbDeno = new Label();
            progYtDlp = new YTDLPGUI.Controls.M3LinearProgressBar();
            progFFmpeg = new YTDLPGUI.Controls.M3LinearProgressBar();
            progDeno = new YTDLPGUI.Controls.M3LinearProgressBar();
            lbYtDlpPct = new Label();
            lbFFmpegPct = new Label();
            lbDenoPct = new Label();

            tlpShell.SuspendLayout();
            pnlHeader.SuspendLayout();
            tlpHeader.SuspendLayout();
            cardBody.SuspendLayout();
            tlpBody.SuspendLayout();
            SuspendLayout();

            //
            // tlpShell
            //
            tlpShell.BackColor = Color.FromArgb(250, 248, 249);
            tlpShell.ColumnCount = 1;
            tlpShell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpShell.Controls.Add(pnlHeader, 0, 0);
            tlpShell.Controls.Add(cardBody, 0, 1);
            tlpShell.Dock = DockStyle.Fill;
            tlpShell.Name = "tlpShell";
            tlpShell.Padding = new Padding(1);
            tlpShell.RowCount = 2;
            tlpShell.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tlpShell.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            //
            // pnlHeader
            //
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(tlpHeader);
            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.Margin = new Padding(0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(18, 0, 12, 1);
            pnlHeader.Paint += pnlHeader_Paint;

            //
            // tlpHeader
            //
            tlpHeader.BackColor = Color.Transparent;
            tlpHeader.ColumnCount = 2;
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpHeader.Controls.Add(lbTitle, 0, 0);
            tlpHeader.Controls.Add(btnClose, 1, 0);
            tlpHeader.Dock = DockStyle.Fill;
            tlpHeader.Name = "tlpHeader";
            tlpHeader.RowCount = 1;
            tlpHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            //
            // lbTitle
            //
            lbTitle.Anchor = AnchorStyles.Left;
            lbTitle.AutoSize = true;
            lbTitle.Font = new Font("Microsoft JhengHei UI", 12.5F, FontStyle.Bold, GraphicsUnit.Point);
            lbTitle.ForeColor = Color.FromArgb(255, 0, 51);
            lbTitle.Name = "lbTitle";
            lbTitle.Text = "下載必要執行檔";

            //
            // btnClose
            //
            btnClose.Anchor = AnchorStyles.Right;
            btnClose.Kind = YTDLPGUI.Controls.M3WindowButtonKind.Close;
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(34, 34);
            btnClose.Click += btnClose_Click;

            //
            // cardBody
            //
            cardBody.Controls.Add(tlpBody);
            cardBody.Dock = DockStyle.Fill;
            cardBody.Margin = new Padding(16);
            cardBody.Name = "cardBody";
            cardBody.Padding = new Padding(18, 16, 18, 16);

            //
            // tlpBody
            //
            tlpBody.BackColor = Color.Transparent;
            tlpBody.ColumnCount = 3;
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpBody.Controls.Add(lbYtDlp, 0, 0);
            tlpBody.Controls.Add(progYtDlp, 1, 0);
            tlpBody.Controls.Add(lbYtDlpPct, 2, 0);
            tlpBody.Controls.Add(lbFFmpeg, 0, 1);
            tlpBody.Controls.Add(progFFmpeg, 1, 1);
            tlpBody.Controls.Add(lbFFmpegPct, 2, 1);
            tlpBody.Controls.Add(lbDeno, 0, 2);
            tlpBody.Controls.Add(progDeno, 1, 2);
            tlpBody.Controls.Add(lbDenoPct, 2, 2);
            tlpBody.Dock = DockStyle.Fill;
            tlpBody.Name = "tlpBody";
            tlpBody.RowCount = 3;
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Percent, 33.34F));

            //
            // lbYtDlp
            //
            lbYtDlp.Anchor = AnchorStyles.Left;
            lbYtDlp.AutoSize = true;
            lbYtDlp.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            lbYtDlp.ForeColor = Color.FromArgb(24, 20, 22);
            lbYtDlp.Margin = new Padding(0, 0, 12, 0);
            lbYtDlp.Name = "lbYtDlp";
            lbYtDlp.Text = "yt-dlp";

            //
            // lbFFmpeg
            //
            lbFFmpeg.Anchor = AnchorStyles.Left;
            lbFFmpeg.AutoSize = true;
            lbFFmpeg.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            lbFFmpeg.ForeColor = Color.FromArgb(24, 20, 22);
            lbFFmpeg.Margin = new Padding(0, 0, 12, 0);
            lbFFmpeg.Name = "lbFFmpeg";
            lbFFmpeg.Text = "FFmpeg";

            //
            // lbDeno
            //
            lbDeno.Anchor = AnchorStyles.Left;
            lbDeno.AutoSize = true;
            lbDeno.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            lbDeno.ForeColor = Color.FromArgb(24, 20, 22);
            lbDeno.Margin = new Padding(0, 0, 12, 0);
            lbDeno.Name = "lbDeno";
            lbDeno.Text = "Deno";

            //
            // progYtDlp
            //
            progYtDlp.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            progYtDlp.Margin = new Padding(6, 0, 10, 0);
            progYtDlp.Name = "progYtDlp";
            progYtDlp.Size = new Size(200, 10);
            progYtDlp.Value = 0;

            //
            // progFFmpeg
            //
            progFFmpeg.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            progFFmpeg.Margin = new Padding(6, 0, 10, 0);
            progFFmpeg.Name = "progFFmpeg";
            progFFmpeg.Size = new Size(200, 10);
            progFFmpeg.Value = 0;

            //
            // progDeno
            //
            progDeno.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            progDeno.Margin = new Padding(6, 0, 10, 0);
            progDeno.Name = "progDeno";
            progDeno.Size = new Size(200, 10);
            progDeno.Value = 0;

            //
            // lbYtDlpPct
            //
            lbYtDlpPct.Anchor = AnchorStyles.Right;
            lbYtDlpPct.AutoSize = true;
            lbYtDlpPct.Font = new Font("Microsoft JhengHei UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lbYtDlpPct.ForeColor = Color.FromArgb(108, 97, 102);
            lbYtDlpPct.Margin = new Padding(8, 0, 0, 0);
            lbYtDlpPct.Name = "lbYtDlpPct";
            lbYtDlpPct.Text = "0%";

            //
            // lbFFmpegPct
            //
            lbFFmpegPct.Anchor = AnchorStyles.Right;
            lbFFmpegPct.AutoSize = true;
            lbFFmpegPct.Font = new Font("Microsoft JhengHei UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lbFFmpegPct.ForeColor = Color.FromArgb(108, 97, 102);
            lbFFmpegPct.Margin = new Padding(8, 0, 0, 0);
            lbFFmpegPct.Name = "lbFFmpegPct";
            lbFFmpegPct.Text = "0%";

            //
            // lbDenoPct
            //
            lbDenoPct.Anchor = AnchorStyles.Right;
            lbDenoPct.AutoSize = true;
            lbDenoPct.Font = new Font("Microsoft JhengHei UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lbDenoPct.ForeColor = Color.FromArgb(108, 97, 102);
            lbDenoPct.Margin = new Padding(8, 0, 0, 0);
            lbDenoPct.Name = "lbDenoPct";
            lbDenoPct.Text = "0%";

            //
            // fmBinary
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(236, 229, 232);
            ClientSize = new Size(420, 250);
            Controls.Add(tlpShell);
            Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "fmBinary";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            FormClosing += fmBinary_FormClosing;
            Load += fmBinary_Load;

            tlpBody.ResumeLayout(false);
            tlpBody.PerformLayout();
            cardBody.ResumeLayout(false);
            tlpHeader.ResumeLayout(false);
            tlpHeader.PerformLayout();
            pnlHeader.ResumeLayout(false);
            tlpShell.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpShell;
        private Panel pnlHeader;
        private TableLayoutPanel tlpHeader;
        private Label lbTitle;
        private YTDLPGUI.Controls.M3WindowButton btnClose;
        private YTDLPGUI.Controls.M3Card cardBody;
        private TableLayoutPanel tlpBody;
        private Label lbYtDlp;
        private Label lbFFmpeg;
        private Label lbDeno;
        private YTDLPGUI.Controls.M3LinearProgressBar progYtDlp;
        private YTDLPGUI.Controls.M3LinearProgressBar progFFmpeg;
        private YTDLPGUI.Controls.M3LinearProgressBar progDeno;
        private Label lbYtDlpPct;
        private Label lbFFmpegPct;
        private Label lbDenoPct;
    }
}
