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
            rootLayout = new TableLayoutPanel();
            panelTitle = new Panel();
            titleLayout = new TableLayoutPanel();
            label4 = new Label();
            btnClose = new YTDLPGUI.Controls.M3WindowButton();
            contentCard = new YTDLPGUI.Controls.M3Card();
            contentLayout = new TableLayoutPanel();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            progressBar1 = new YTDLPGUI.Controls.M3LinearProgressBar();
            progressBar2 = new YTDLPGUI.Controls.M3LinearProgressBar();
            progressBar3 = new YTDLPGUI.Controls.M3LinearProgressBar();
            lblPct1 = new Label();
            lblPct2 = new Label();
            lblPct3 = new Label();

            rootLayout.SuspendLayout();
            panelTitle.SuspendLayout();
            titleLayout.SuspendLayout();
            contentCard.SuspendLayout();
            contentLayout.SuspendLayout();
            SuspendLayout();

            //
            // rootLayout
            //
            rootLayout.BackColor = Color.FromArgb(250, 248, 249);
            rootLayout.ColumnCount = 1;
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.Controls.Add(panelTitle, 0, 0);
            rootLayout.Controls.Add(contentCard, 0, 1);
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.Name = "rootLayout";
            rootLayout.Padding = new Padding(1);
            rootLayout.RowCount = 2;
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            //
            // panelTitle
            //
            panelTitle.BackColor = Color.White;
            panelTitle.Controls.Add(titleLayout);
            panelTitle.Dock = DockStyle.Fill;
            panelTitle.Margin = new Padding(0);
            panelTitle.Name = "panelTitle";
            panelTitle.Padding = new Padding(18, 0, 12, 1);
            panelTitle.Paint += panelTitle_Paint;

            //
            // titleLayout
            //
            titleLayout.BackColor = Color.Transparent;
            titleLayout.ColumnCount = 2;
            titleLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            titleLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            titleLayout.Controls.Add(label4, 0, 0);
            titleLayout.Controls.Add(btnClose, 1, 0);
            titleLayout.Dock = DockStyle.Fill;
            titleLayout.Name = "titleLayout";
            titleLayout.RowCount = 1;
            titleLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            //
            // label4
            //
            label4.Anchor = AnchorStyles.Left;
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft JhengHei UI", 12.5F, FontStyle.Bold, GraphicsUnit.Point);
            label4.ForeColor = Color.FromArgb(255, 0, 51);
            label4.Name = "label4";
            label4.Text = "下載必要執行檔";

            //
            // btnClose
            //
            btnClose.Anchor = AnchorStyles.Right;
            btnClose.Kind = YTDLPGUI.Controls.M3WindowButtonKind.Close;
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(34, 34);
            btnClose.Click += btnClose_Click;

            //
            // contentCard
            //
            contentCard.Controls.Add(contentLayout);
            contentCard.Dock = DockStyle.Fill;
            contentCard.Margin = new Padding(16);
            contentCard.Name = "contentCard";
            contentCard.Padding = new Padding(18, 16, 18, 16);

            //
            // contentLayout
            //
            contentLayout.BackColor = Color.Transparent;
            contentLayout.ColumnCount = 3;
            contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            contentLayout.Controls.Add(label1, 0, 0);
            contentLayout.Controls.Add(progressBar1, 1, 0);
            contentLayout.Controls.Add(lblPct1, 2, 0);
            contentLayout.Controls.Add(label2, 0, 1);
            contentLayout.Controls.Add(progressBar2, 1, 1);
            contentLayout.Controls.Add(lblPct2, 2, 1);
            contentLayout.Controls.Add(label3, 0, 2);
            contentLayout.Controls.Add(progressBar3, 1, 2);
            contentLayout.Controls.Add(lblPct3, 2, 2);
            contentLayout.Dock = DockStyle.Fill;
            contentLayout.Name = "contentLayout";
            contentLayout.RowCount = 3;
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33.34F));

            //
            // label1
            //
            label1.Anchor = AnchorStyles.Left;
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.FromArgb(24, 20, 22);
            label1.Margin = new Padding(0, 0, 12, 0);
            label1.Name = "label1";
            label1.Text = "yt-dlp";

            //
            // label2
            //
            label2.Anchor = AnchorStyles.Left;
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            label2.ForeColor = Color.FromArgb(24, 20, 22);
            label2.Margin = new Padding(0, 0, 12, 0);
            label2.Name = "label2";
            label2.Text = "FFmpeg";

            //
            // label3
            //
            label3.Anchor = AnchorStyles.Left;
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            label3.ForeColor = Color.FromArgb(24, 20, 22);
            label3.Margin = new Padding(0, 0, 12, 0);
            label3.Name = "label3";
            label3.Text = "Deno";

            //
            // progressBar1
            //
            progressBar1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            progressBar1.Margin = new Padding(6, 0, 10, 0);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(200, 10);
            progressBar1.Value = 0;

            //
            // progressBar2
            //
            progressBar2.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            progressBar2.Margin = new Padding(6, 0, 10, 0);
            progressBar2.Name = "progressBar2";
            progressBar2.Size = new Size(200, 10);
            progressBar2.Value = 0;

            //
            // progressBar3
            //
            progressBar3.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            progressBar3.Margin = new Padding(6, 0, 10, 0);
            progressBar3.Name = "progressBar3";
            progressBar3.Size = new Size(200, 10);
            progressBar3.Value = 0;

            //
            // lblPct1
            //
            lblPct1.Anchor = AnchorStyles.Right;
            lblPct1.AutoSize = true;
            lblPct1.Font = new Font("Microsoft JhengHei UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblPct1.ForeColor = Color.FromArgb(108, 97, 102);
            lblPct1.Margin = new Padding(8, 0, 0, 0);
            lblPct1.Name = "lblPct1";
            lblPct1.Text = "0%";

            //
            // lblPct2
            //
            lblPct2.Anchor = AnchorStyles.Right;
            lblPct2.AutoSize = true;
            lblPct2.Font = new Font("Microsoft JhengHei UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblPct2.ForeColor = Color.FromArgb(108, 97, 102);
            lblPct2.Margin = new Padding(8, 0, 0, 0);
            lblPct2.Name = "lblPct2";
            lblPct2.Text = "0%";

            //
            // lblPct3
            //
            lblPct3.Anchor = AnchorStyles.Right;
            lblPct3.AutoSize = true;
            lblPct3.Font = new Font("Microsoft JhengHei UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblPct3.ForeColor = Color.FromArgb(108, 97, 102);
            lblPct3.Margin = new Padding(8, 0, 0, 0);
            lblPct3.Name = "lblPct3";
            lblPct3.Text = "0%";

            //
            // fmBinary
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(236, 229, 232);
            ClientSize = new Size(420, 250);
            Controls.Add(rootLayout);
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

            contentLayout.ResumeLayout(false);
            contentLayout.PerformLayout();
            contentCard.ResumeLayout(false);
            titleLayout.ResumeLayout(false);
            titleLayout.PerformLayout();
            panelTitle.ResumeLayout(false);
            rootLayout.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel rootLayout;
        private Panel panelTitle;
        private TableLayoutPanel titleLayout;
        private Label label4;
        private YTDLPGUI.Controls.M3WindowButton btnClose;
        private YTDLPGUI.Controls.M3Card contentCard;
        private TableLayoutPanel contentLayout;
        private Label label1;
        private Label label2;
        private Label label3;
        private YTDLPGUI.Controls.M3LinearProgressBar progressBar1;
        private YTDLPGUI.Controls.M3LinearProgressBar progressBar2;
        private YTDLPGUI.Controls.M3LinearProgressBar progressBar3;
        private Label lblPct1;
        private Label lblPct2;
        private Label lblPct3;
    }
}
