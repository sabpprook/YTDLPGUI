namespace YTDLPGUI
{
    partial class fmGUI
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
            mainShell = new TableLayoutPanel();
            headerPanel = new Panel();
            headerLayout = new TableLayoutPanel();
            brandRow = new FlowLayoutPanel();
            iconBadge = new YTDLPGUI.Controls.M3Card();
            iconBadgePic = new PictureBox();
            labelAppTitle = new Label();
            tabSelector = new YTDLPGUI.Controls.M3SegmentedTabs();
            rightHeaderFlow = new FlowLayoutPanel();
            btn_TopUpdate = new YTDLPGUI.Controls.M3Button();
            btn_Minimize = new YTDLPGUI.Controls.M3WindowButton();
            btn_Close = new YTDLPGUI.Controls.M3WindowButton();
            contentLayout = new TableLayoutPanel();
            topRow = new TableLayoutPanel();
            leftCol = new TableLayoutPanel();
            cardUrl = new YTDLPGUI.Controls.M3Card();
            urlCardLayout = new TableLayoutPanel();
            urlHeaderLayout = new TableLayoutPanel();
            label1 = new Label();
            btn_Paste = new YTDLPGUI.Controls.M3Button();
            urlInputBox = new YTDLPGUI.Controls.M3Card();
            tb_URL = new TextBox();
            cardPath = new YTDLPGUI.Controls.M3Card();
            pathCardLayout = new TableLayoutPanel();
            label_DownloadPath = new Label();
            pathRowLayout = new TableLayoutPanel();
            pathInputBox = new YTDLPGUI.Controls.M3Card();
            tb_DownloadPath = new TextBox();
            btn_OpenFolder = new YTDLPGUI.Controls.M3Button();
            btn_ChangeFolder = new YTDLPGUI.Controls.M3Button();
            cardOptions = new YTDLPGUI.Controls.M3Card();
            panelVideoTab = new TableLayoutPanel();
            headerVideo = new YTDLPGUI.Controls.M3SectionHeader();
            formatCardsRow = new TableLayoutPanel();
            cardDefault = new YTDLPGUI.Controls.M3OptionCard();
            cardCustom = new YTDLPGUI.Controls.M3OptionCard();
            panel_Codec = new TableLayoutPanel();
            label3 = new Label();
            combo_MaxRes = new YTDLPGUI.Controls.M3ComboBox();
            label4 = new Label();
            combo_VCodec = new YTDLPGUI.Controls.M3ComboBox();
            label9 = new Label();
            combo_ACodec = new YTDLPGUI.Controls.M3ComboBox();
            lblUseMkv = new Label();
            sw_UseMkv = new YTDLPGUI.Controls.M3ToggleSwitch();
            panelAudioTab = new TableLayoutPanel();
            headerAudio = new YTDLPGUI.Controls.M3SectionHeader();
            label10 = new Label();
            combo_ConvertCodec = new YTDLPGUI.Controls.M3ComboBox();
            label11 = new Label();
            combo_ConvertBitrate = new YTDLPGUI.Controls.M3ComboBox();
            lblSplitChapters = new Label();
            sw_SplitChapters = new YTDLPGUI.Controls.M3ToggleSwitch();
            lblNormalizeLoudness = new Label();
            sw_NormalizeLoudness = new YTDLPGUI.Controls.M3ToggleSwitch();
            cardAudioHint = new YTDLPGUI.Controls.M3Card();
            audioHintLayout = new TableLayoutPanel();
            badgeAudioHint = new YTDLPGUI.Controls.M3IconBadge();
            lblAudioHint = new Label();
            cardBottom = new YTDLPGUI.Controls.M3Card();
            bottomLayout = new TableLayoutPanel();
            pictureBox1 = new YTDLPGUI.Controls.M3RoundedPictureBox();
            bottomRightLayout = new TableLayoutPanel();
            label_Title = new Label();
            progressBarDownload = new YTDLPGUI.Controls.M3LinearProgressBar();
            statsAndActionsRow = new TableLayoutPanel();
            statsRow = new TableLayoutPanel();
            statSize = new YTDLPGUI.Controls.M3StatCard();
            statSpeed = new YTDLPGUI.Controls.M3StatCard();
            statProgress = new YTDLPGUI.Controls.M3StatCard();
            statEta = new YTDLPGUI.Controls.M3StatCard();
            actionsFlow = new FlowLayoutPanel();
            btn_Abort = new YTDLPGUI.Controls.M3Button();
            btn_Download = new YTDLPGUI.Controls.M3Button();
            mainShell.SuspendLayout();
            headerPanel.SuspendLayout();
            headerLayout.SuspendLayout();
            brandRow.SuspendLayout();
            iconBadge.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconBadgePic).BeginInit();
            rightHeaderFlow.SuspendLayout();
            contentLayout.SuspendLayout();
            topRow.SuspendLayout();
            leftCol.SuspendLayout();
            cardUrl.SuspendLayout();
            urlCardLayout.SuspendLayout();
            urlHeaderLayout.SuspendLayout();
            urlInputBox.SuspendLayout();
            cardPath.SuspendLayout();
            pathCardLayout.SuspendLayout();
            pathRowLayout.SuspendLayout();
            pathInputBox.SuspendLayout();
            cardOptions.SuspendLayout();
            panelVideoTab.SuspendLayout();
            formatCardsRow.SuspendLayout();
            panel_Codec.SuspendLayout();
            panelAudioTab.SuspendLayout();
            cardAudioHint.SuspendLayout();
            audioHintLayout.SuspendLayout();
            cardBottom.SuspendLayout();
            bottomLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            bottomRightLayout.SuspendLayout();
            statsAndActionsRow.SuspendLayout();
            statsRow.SuspendLayout();
            actionsFlow.SuspendLayout();
            SuspendLayout();
            // 
            // mainShell
            // 
            mainShell.BackColor = Color.FromArgb(250, 248, 249);
            mainShell.ColumnCount = 1;
            mainShell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainShell.Controls.Add(headerPanel, 0, 0);
            mainShell.Controls.Add(contentLayout, 0, 1);
            mainShell.Dock = DockStyle.Fill;
            mainShell.Location = new Point(1, 1);
            mainShell.Name = "mainShell";
            mainShell.RowCount = 2;
            mainShell.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            mainShell.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainShell.Size = new Size(1078, 698);
            mainShell.TabIndex = 0;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.White;
            headerPanel.Controls.Add(headerLayout);
            headerPanel.Dock = DockStyle.Fill;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Margin = new Padding(0);
            headerPanel.Name = "headerPanel";
            headerPanel.Padding = new Padding(20, 0, 20, 1);
            headerPanel.Size = new Size(1078, 64);
            headerPanel.TabIndex = 0;
            headerPanel.Paint += headerPanel_Paint;
            // 
            // headerLayout
            // 
            headerLayout.BackColor = Color.Transparent;
            headerLayout.ColumnCount = 3;
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            headerLayout.ColumnStyles.Add(new ColumnStyle());
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            headerLayout.Controls.Add(brandRow, 0, 0);
            headerLayout.Controls.Add(tabSelector, 1, 0);
            headerLayout.Controls.Add(rightHeaderFlow, 2, 0);
            headerLayout.Dock = DockStyle.Fill;
            headerLayout.Location = new Point(20, 0);
            headerLayout.Name = "headerLayout";
            headerLayout.RowCount = 1;
            headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            headerLayout.Size = new Size(1038, 63);
            headerLayout.TabIndex = 0;
            // 
            // brandRow
            // 
            brandRow.Anchor = AnchorStyles.Left;
            brandRow.AutoSize = true;
            brandRow.BackColor = Color.Transparent;
            brandRow.Controls.Add(iconBadge);
            brandRow.Controls.Add(labelAppTitle);
            brandRow.Location = new Point(3, 12);
            brandRow.Name = "brandRow";
            brandRow.Size = new Size(153, 38);
            brandRow.TabIndex = 0;
            brandRow.WrapContents = false;
            // 
            // iconBadge
            // 
            iconBadge.BackColor = Color.Transparent;
            iconBadge.BorderWidth = 0F;
            iconBadge.CardBackColor = Color.FromArgb(255, 0, 51);
            iconBadge.Controls.Add(iconBadgePic);
            iconBadge.CornerRadius = 12;
            iconBadge.Location = new Point(0, 0);
            iconBadge.Margin = new Padding(0, 0, 12, 0);
            iconBadge.Name = "iconBadge";
            iconBadge.Padding = new Padding(8);
            iconBadge.Size = new Size(38, 38);
            iconBadge.TabIndex = 0;
            // 
            // iconBadgePic
            // 
            iconBadgePic.BackColor = Color.Transparent;
            iconBadgePic.Dock = DockStyle.Fill;
            iconBadgePic.Image = Properties.Resources.download;
            iconBadgePic.Location = new Point(8, 8);
            iconBadgePic.Name = "iconBadgePic";
            iconBadgePic.Size = new Size(22, 22);
            iconBadgePic.SizeMode = PictureBoxSizeMode.Zoom;
            iconBadgePic.TabIndex = 0;
            iconBadgePic.TabStop = false;
            // 
            // labelAppTitle
            // 
            labelAppTitle.Anchor = AnchorStyles.Left;
            labelAppTitle.AutoSize = true;
            labelAppTitle.Font = new Font("Microsoft JhengHei UI", 14F, FontStyle.Bold);
            labelAppTitle.ForeColor = Color.FromArgb(24, 20, 22);
            labelAppTitle.Location = new Point(50, 7);
            labelAppTitle.Margin = new Padding(0);
            labelAppTitle.Name = "labelAppTitle";
            labelAppTitle.Size = new Size(103, 24);
            labelAppTitle.TabIndex = 1;
            labelAppTitle.Text = "yt-dlp GUI";
            // 
            // tabSelector
            // 
            tabSelector.Anchor = AnchorStyles.None;
            tabSelector.BackColor = Color.Transparent;
            tabSelector.Font = new Font("Cascadia Mono SemiBold", 9.5F, FontStyle.Regular);
            tabSelector.Items = new string[]
    {
    "VIDEO",
    "AUDIO",
    "OPTION"
    };
            tabSelector.Location = new Point(354, 10);
            tabSelector.Name = "tabSelector";
            tabSelector.Size = new Size(330, 42);
            tabSelector.TabIndex = 1;
            // 
            // rightHeaderFlow
            // 
            rightHeaderFlow.Anchor = AnchorStyles.Right;
            rightHeaderFlow.AutoSize = true;
            rightHeaderFlow.BackColor = Color.Transparent;
            rightHeaderFlow.Controls.Add(btn_TopUpdate);
            rightHeaderFlow.Controls.Add(btn_Minimize);
            rightHeaderFlow.Controls.Add(btn_Close);
            rightHeaderFlow.Location = new Point(839, 13);
            rightHeaderFlow.Name = "rightHeaderFlow";
            rightHeaderFlow.Size = new Size(196, 36);
            rightHeaderFlow.TabIndex = 2;
            rightHeaderFlow.WrapContents = false;
            // 
            // btn_TopUpdate
            // 
            btn_TopUpdate.BackColor = Color.Transparent;
            btn_TopUpdate.ButtonStyle = YTDLPGUI.Controls.M3ButtonStyle.NeutralTonal;
            btn_TopUpdate.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            btn_TopUpdate.Location = new Point(0, 0);
            btn_TopUpdate.Margin = new Padding(0, 0, 10, 0);
            btn_TopUpdate.Name = "btn_TopUpdate";
            btn_TopUpdate.Size = new Size(108, 36);
            btn_TopUpdate.TabIndex = 0;
            btn_TopUpdate.Text = "檢查更新";
            btn_TopUpdate.Click += btn_Update_Click;
            // 
            // btn_Minimize
            // 
            btn_Minimize.BackColor = Color.Transparent;
            btn_Minimize.Kind = YTDLPGUI.Controls.M3WindowButtonKind.Minimize;
            btn_Minimize.Location = new Point(118, 0);
            btn_Minimize.Margin = new Padding(0, 0, 6, 0);
            btn_Minimize.Name = "btn_Minimize";
            btn_Minimize.Size = new Size(36, 36);
            btn_Minimize.TabIndex = 1;
            // 
            // btn_Close
            // 
            btn_Close.BackColor = Color.Transparent;
            btn_Close.Location = new Point(160, 0);
            btn_Close.Margin = new Padding(0);
            btn_Close.Name = "btn_Close";
            btn_Close.Size = new Size(36, 36);
            btn_Close.TabIndex = 2;
            // 
            // contentLayout
            // 
            contentLayout.BackColor = Color.FromArgb(250, 248, 249);
            contentLayout.ColumnCount = 1;
            contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            contentLayout.Controls.Add(topRow, 0, 0);
            contentLayout.Controls.Add(cardBottom, 0, 1);
            contentLayout.Dock = DockStyle.Fill;
            contentLayout.Location = new Point(3, 67);
            contentLayout.Name = "contentLayout";
            contentLayout.Padding = new Padding(20, 16, 20, 18);
            contentLayout.RowCount = 2;
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 268F));
            contentLayout.Size = new Size(1072, 628);
            contentLayout.TabIndex = 1;
            // 
            // topRow
            // 
            topRow.ColumnCount = 2;
            topRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
            topRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            topRow.Controls.Add(leftCol, 0, 0);
            topRow.Controls.Add(cardOptions, 1, 0);
            topRow.Dock = DockStyle.Fill;
            topRow.Location = new Point(20, 16);
            topRow.Margin = new Padding(0);
            topRow.Name = "topRow";
            topRow.RowCount = 1;
            topRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            topRow.Size = new Size(1032, 326);
            topRow.TabIndex = 0;
            // 
            // leftCol
            // 
            leftCol.ColumnCount = 1;
            leftCol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            leftCol.Controls.Add(cardUrl, 0, 0);
            leftCol.Controls.Add(cardPath, 0, 1);
            leftCol.Dock = DockStyle.Fill;
            leftCol.Location = new Point(0, 0);
            leftCol.Margin = new Padding(0, 0, 14, 0);
            leftCol.Name = "leftCol";
            leftCol.RowCount = 2;
            leftCol.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            leftCol.RowStyles.Add(new RowStyle(SizeType.Absolute, 114F));
            leftCol.Size = new Size(543, 326);
            leftCol.TabIndex = 0;
            // 
            // cardUrl
            // 
            cardUrl.BackColor = Color.Transparent;
            cardUrl.Controls.Add(urlCardLayout);
            cardUrl.Dock = DockStyle.Fill;
            cardUrl.Location = new Point(0, 0);
            cardUrl.Margin = new Padding(0, 0, 0, 14);
            cardUrl.Name = "cardUrl";
            cardUrl.Padding = new Padding(16, 12, 16, 14);
            cardUrl.Size = new Size(543, 198);
            cardUrl.TabIndex = 0;
            // 
            // urlCardLayout
            // 
            urlCardLayout.BackColor = Color.Transparent;
            urlCardLayout.ColumnCount = 1;
            urlCardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            urlCardLayout.Controls.Add(urlHeaderLayout, 0, 0);
            urlCardLayout.Controls.Add(urlInputBox, 0, 1);
            urlCardLayout.Dock = DockStyle.Fill;
            urlCardLayout.Location = new Point(16, 12);
            urlCardLayout.Name = "urlCardLayout";
            urlCardLayout.RowCount = 2;
            urlCardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            urlCardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            urlCardLayout.Size = new Size(511, 172);
            urlCardLayout.TabIndex = 0;
            // 
            // urlHeaderLayout
            // 
            urlHeaderLayout.ColumnCount = 2;
            urlHeaderLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            urlHeaderLayout.ColumnStyles.Add(new ColumnStyle());
            urlHeaderLayout.Controls.Add(label1, 0, 0);
            urlHeaderLayout.Controls.Add(btn_Paste, 1, 0);
            urlHeaderLayout.Dock = DockStyle.Fill;
            urlHeaderLayout.Location = new Point(0, 0);
            urlHeaderLayout.Margin = new Padding(0, 0, 0, 6);
            urlHeaderLayout.Name = "urlHeaderLayout";
            urlHeaderLayout.RowCount = 1;
            urlHeaderLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            urlHeaderLayout.Size = new Size(511, 28);
            urlHeaderLayout.TabIndex = 0;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left;
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft JhengHei UI", 10.5F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(24, 20, 22);
            label1.Location = new Point(0, 5);
            label1.Margin = new Padding(0);
            label1.Name = "label1";
            label1.Size = new Size(77, 18);
            label1.TabIndex = 0;
            label1.Text = "網址 (URL)";
            // 
            // btn_Paste
            // 
            btn_Paste.Anchor = AnchorStyles.Right;
            btn_Paste.BackColor = Color.Transparent;
            btn_Paste.ButtonStyle = YTDLPGUI.Controls.M3ButtonStyle.Tonal;
            btn_Paste.Font = new Font("Microsoft JhengHei UI", 8.5F, FontStyle.Bold);
            btn_Paste.Location = new Point(402, 3);
            btn_Paste.Name = "btn_Paste";
            btn_Paste.Size = new Size(106, 22);
            btn_Paste.TabIndex = 1;
            btn_Paste.Text = "貼上 (Paste)";
            btn_Paste.Click += btn_Paste_Click;
            // 
            // urlInputBox
            // 
            urlInputBox.BackColor = Color.Transparent;
            urlInputBox.CardBackColor = Color.FromArgb(246, 242, 244);
            urlInputBox.Controls.Add(tb_URL);
            urlInputBox.CornerRadius = 10;
            urlInputBox.Dock = DockStyle.Fill;
            urlInputBox.Location = new Point(0, 38);
            urlInputBox.Margin = new Padding(0, 4, 0, 0);
            urlInputBox.Name = "urlInputBox";
            urlInputBox.Padding = new Padding(10, 8, 10, 8);
            urlInputBox.Size = new Size(511, 134);
            urlInputBox.TabIndex = 1;
            // 
            // tb_URL
            // 
            tb_URL.BackColor = Color.FromArgb(246, 242, 244);
            tb_URL.BorderStyle = BorderStyle.None;
            tb_URL.Dock = DockStyle.Fill;
            tb_URL.Font = new Font("Microsoft JhengHei UI", 10F);
            tb_URL.ForeColor = Color.FromArgb(24, 20, 22);
            tb_URL.Location = new Point(10, 8);
            tb_URL.Multiline = true;
            tb_URL.Name = "tb_URL";
            tb_URL.PlaceholderText = "請貼上影片或播放清單網址（每行一個）...";
            tb_URL.ScrollBars = ScrollBars.Vertical;
            tb_URL.Size = new Size(491, 118);
            tb_URL.TabIndex = 0;
            tb_URL.WordWrap = false;
            // 
            // cardPath
            // 
            cardPath.BackColor = Color.Transparent;
            cardPath.Controls.Add(pathCardLayout);
            cardPath.Dock = DockStyle.Fill;
            cardPath.Location = new Point(0, 212);
            cardPath.Margin = new Padding(0);
            cardPath.Name = "cardPath";
            cardPath.Padding = new Padding(16, 12, 16, 14);
            cardPath.Size = new Size(543, 114);
            cardPath.TabIndex = 1;
            // 
            // pathCardLayout
            // 
            pathCardLayout.BackColor = Color.Transparent;
            pathCardLayout.ColumnCount = 1;
            pathCardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pathCardLayout.Controls.Add(label_DownloadPath, 0, 0);
            pathCardLayout.Controls.Add(pathRowLayout, 0, 1);
            pathCardLayout.Dock = DockStyle.Fill;
            pathCardLayout.Location = new Point(16, 12);
            pathCardLayout.Name = "pathCardLayout";
            pathCardLayout.RowCount = 2;
            pathCardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            pathCardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pathCardLayout.Size = new Size(511, 88);
            pathCardLayout.TabIndex = 0;
            // 
            // label_DownloadPath
            // 
            label_DownloadPath.Anchor = AnchorStyles.Left;
            label_DownloadPath.AutoSize = true;
            label_DownloadPath.Font = new Font("Microsoft JhengHei UI", 10.5F, FontStyle.Bold);
            label_DownloadPath.ForeColor = Color.FromArgb(24, 20, 22);
            label_DownloadPath.Location = new Point(0, 5);
            label_DownloadPath.Margin = new Padding(0);
            label_DownloadPath.Name = "label_DownloadPath";
            label_DownloadPath.Size = new Size(64, 18);
            label_DownloadPath.TabIndex = 0;
            label_DownloadPath.Text = "下載位置";
            // 
            // pathRowLayout
            // 
            pathRowLayout.ColumnCount = 3;
            pathRowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pathRowLayout.ColumnStyles.Add(new ColumnStyle());
            pathRowLayout.ColumnStyles.Add(new ColumnStyle());
            pathRowLayout.Controls.Add(pathInputBox, 0, 0);
            pathRowLayout.Controls.Add(btn_OpenFolder, 1, 0);
            pathRowLayout.Controls.Add(btn_ChangeFolder, 2, 0);
            pathRowLayout.Dock = DockStyle.Fill;
            pathRowLayout.Location = new Point(0, 34);
            pathRowLayout.Margin = new Padding(0, 6, 0, 0);
            pathRowLayout.Name = "pathRowLayout";
            pathRowLayout.RowCount = 1;
            pathRowLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pathRowLayout.Size = new Size(511, 54);
            pathRowLayout.TabIndex = 1;
            // 
            // pathInputBox
            // 
            pathInputBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pathInputBox.BackColor = Color.Transparent;
            pathInputBox.CardBackColor = Color.FromArgb(246, 242, 244);
            pathInputBox.Controls.Add(tb_DownloadPath);
            pathInputBox.CornerRadius = 10;
            pathInputBox.Location = new Point(0, 9);
            pathInputBox.Margin = new Padding(0, 0, 8, 0);
            pathInputBox.Name = "pathInputBox";
            pathInputBox.Padding = new Padding(10, 9, 10, 7);
            pathInputBox.Size = new Size(331, 36);
            pathInputBox.TabIndex = 0;
            // 
            // tb_DownloadPath
            // 
            tb_DownloadPath.BackColor = Color.FromArgb(246, 242, 244);
            tb_DownloadPath.BorderStyle = BorderStyle.None;
            tb_DownloadPath.Cursor = Cursors.Hand;
            tb_DownloadPath.Dock = DockStyle.Fill;
            tb_DownloadPath.Font = new Font("Microsoft JhengHei UI", 9.5F);
            tb_DownloadPath.ForeColor = Color.FromArgb(24, 20, 22);
            tb_DownloadPath.Location = new Point(10, 7);
            tb_DownloadPath.Name = "tb_DownloadPath";
            tb_DownloadPath.ReadOnly = true;
            tb_DownloadPath.Size = new Size(311, 17);
            tb_DownloadPath.TabIndex = 0;
            tb_DownloadPath.MouseClick += tb_DownloadPath_MouseClick;
            // 
            // btn_OpenFolder
            // 
            btn_OpenFolder.Anchor = AnchorStyles.None;
            btn_OpenFolder.BackColor = Color.Transparent;
            btn_OpenFolder.ButtonStyle = YTDLPGUI.Controls.M3ButtonStyle.NeutralTonal;
            btn_OpenFolder.Font = new Font("Microsoft JhengHei UI", 9F, FontStyle.Bold);
            btn_OpenFolder.Location = new Point(339, 9);
            btn_OpenFolder.Margin = new Padding(0, 0, 6, 0);
            btn_OpenFolder.Name = "btn_OpenFolder";
            btn_OpenFolder.Size = new Size(98, 36);
            btn_OpenFolder.TabIndex = 1;
            btn_OpenFolder.Text = "開啟資料夾";
            // 
            // btn_ChangeFolder
            // 
            btn_ChangeFolder.Anchor = AnchorStyles.None;
            btn_ChangeFolder.BackColor = Color.Transparent;
            btn_ChangeFolder.ButtonStyle = YTDLPGUI.Controls.M3ButtonStyle.Tonal;
            btn_ChangeFolder.Font = new Font("Microsoft JhengHei UI", 9F, FontStyle.Bold);
            btn_ChangeFolder.Location = new Point(443, 9);
            btn_ChangeFolder.Margin = new Padding(0);
            btn_ChangeFolder.Name = "btn_ChangeFolder";
            btn_ChangeFolder.Size = new Size(68, 36);
            btn_ChangeFolder.TabIndex = 2;
            btn_ChangeFolder.Text = "變更";
            // 
            // cardOptions
            // 
            cardOptions.BackColor = Color.Transparent;
            cardOptions.Controls.Add(panelVideoTab);
            cardOptions.Controls.Add(panelAudioTab);
            cardOptions.Dock = DockStyle.Fill;
            cardOptions.Location = new Point(557, 0);
            cardOptions.Margin = new Padding(0);
            cardOptions.Name = "cardOptions";
            cardOptions.Padding = new Padding(16, 14, 16, 14);
            cardOptions.Size = new Size(475, 326);
            cardOptions.TabIndex = 1;
            // 
            // panelVideoTab
            // 
            panelVideoTab.BackColor = Color.Transparent;
            panelVideoTab.ColumnCount = 1;
            panelVideoTab.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelVideoTab.Controls.Add(headerVideo, 0, 0);
            panelVideoTab.Controls.Add(formatCardsRow, 0, 1);
            panelVideoTab.Controls.Add(panel_Codec, 0, 2);
            panelVideoTab.Dock = DockStyle.Fill;
            panelVideoTab.Location = new Point(16, 14);
            panelVideoTab.Name = "panelVideoTab";
            panelVideoTab.RowCount = 3;
            panelVideoTab.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            panelVideoTab.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            panelVideoTab.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelVideoTab.Size = new Size(443, 298);
            panelVideoTab.TabIndex = 0;
            // 
            // headerVideo
            // 
            headerVideo.BackColor = Color.Transparent;
            headerVideo.Dock = DockStyle.Fill;
            headerVideo.Font = new Font("Microsoft JhengHei UI", 12.5F, FontStyle.Bold);
            headerVideo.Location = new Point(0, 0);
            headerVideo.Margin = new Padding(0, 0, 0, 4);
            headerVideo.Name = "headerVideo";
            headerVideo.Size = new Size(443, 34);
            headerVideo.TabIndex = 0;
            headerVideo.Text = "影片下載選項";
            // 
            // formatCardsRow
            // 
            formatCardsRow.ColumnCount = 2;
            formatCardsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            formatCardsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            formatCardsRow.Controls.Add(cardDefault, 0, 0);
            formatCardsRow.Controls.Add(cardCustom, 1, 0);
            formatCardsRow.Dock = DockStyle.Fill;
            formatCardsRow.Location = new Point(0, 38);
            formatCardsRow.Margin = new Padding(0, 0, 0, 8);
            formatCardsRow.Name = "formatCardsRow";
            formatCardsRow.RowCount = 1;
            formatCardsRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            formatCardsRow.Size = new Size(443, 62);
            formatCardsRow.TabIndex = 1;
            // 
            // cardDefault
            // 
            cardDefault.BackColor = Color.Transparent;
            cardDefault.CornerRadius = 16;
            cardDefault.Dock = DockStyle.Fill;
            cardDefault.IsSelectable = true;
            cardDefault.Location = new Point(0, 0);
            cardDefault.Margin = new Padding(0, 0, 6, 0);
            cardDefault.Name = "cardDefault";
            cardDefault.Selected = true;
            cardDefault.Size = new Size(215, 62);
            cardDefault.Subtitle = "預設最佳格式 (MP4)";
            cardDefault.TabIndex = 0;
            cardDefault.Title = "Default";
            // 
            // cardCustom
            // 
            cardCustom.BackColor = Color.Transparent;
            cardCustom.CornerRadius = 16;
            cardCustom.Dock = DockStyle.Fill;
            cardCustom.IsSelectable = true;
            cardCustom.Location = new Point(227, 0);
            cardCustom.Margin = new Padding(6, 0, 0, 0);
            cardCustom.Name = "cardCustom";
            cardCustom.Size = new Size(216, 62);
            cardCustom.Subtitle = "自訂格式";
            cardCustom.TabIndex = 1;
            cardCustom.Title = "Custom";
            // 
            // panel_Codec
            // 
            panel_Codec.ColumnCount = 2;
            panel_Codec.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 146F));
            panel_Codec.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panel_Codec.Controls.Add(label3, 0, 0);
            panel_Codec.Controls.Add(combo_MaxRes, 1, 0);
            panel_Codec.Controls.Add(label4, 0, 1);
            panel_Codec.Controls.Add(combo_VCodec, 1, 1);
            panel_Codec.Controls.Add(label9, 0, 2);
            panel_Codec.Controls.Add(combo_ACodec, 1, 2);
            panel_Codec.Controls.Add(lblUseMkv, 0, 3);
            panel_Codec.Controls.Add(sw_UseMkv, 1, 3);
            panel_Codec.Dock = DockStyle.Fill;
            panel_Codec.Location = new Point(0, 112);
            panel_Codec.Margin = new Padding(0, 4, 0, 0);
            panel_Codec.Name = "panel_Codec";
            panel_Codec.RowCount = 4;
            panel_Codec.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            panel_Codec.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            panel_Codec.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            panel_Codec.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panel_Codec.Size = new Size(443, 186);
            panel_Codec.TabIndex = 2;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Left;
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Microsoft JhengHei UI", 10.5F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(24, 20, 22);
            label3.Location = new Point(0, 15);
            label3.Margin = new Padding(0);
            label3.Name = "label3";
            label3.Size = new Size(78, 18);
            label3.TabIndex = 0;
            label3.Text = "最大解析度";
            // 
            // combo_MaxRes
            // 
            combo_MaxRes.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            combo_MaxRes.BackColor = Color.Transparent;
            combo_MaxRes.ComboItems = new string[]
    {
    "480P",
    "720P",
    "1080P",
    "1440P",
    "2160P"
    };
            combo_MaxRes.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            combo_MaxRes.Location = new Point(146, 5);
            combo_MaxRes.Margin = new Padding(0, 4, 0, 4);
            combo_MaxRes.Name = "combo_MaxRes";
            combo_MaxRes.SelectedIndex = 0;
            combo_MaxRes.Size = new Size(280, 38);
            combo_MaxRes.TabIndex = 1;
            combo_MaxRes.Text = "480P";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Left;
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Microsoft JhengHei UI", 10.5F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(24, 20, 22);
            label4.Location = new Point(0, 63);
            label4.Margin = new Padding(0);
            label4.Name = "label4";
            label4.Size = new Size(80, 18);
            label4.TabIndex = 2;
            label4.Text = "Video 編碼";
            // 
            // combo_VCodec
            // 
            combo_VCodec.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            combo_VCodec.BackColor = Color.Transparent;
            combo_VCodec.ComboItems = new string[]
    {
    "自動",
    "AVC",
    "VP9",
    "AV1"
    };
            combo_VCodec.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            combo_VCodec.Location = new Point(146, 53);
            combo_VCodec.Margin = new Padding(0, 4, 0, 4);
            combo_VCodec.Name = "combo_VCodec";
            combo_VCodec.SelectedIndex = 0;
            combo_VCodec.Size = new Size(280, 38);
            combo_VCodec.TabIndex = 3;
            combo_VCodec.Text = "自動";
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.Left;
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.Font = new Font("Microsoft JhengHei UI", 10.5F, FontStyle.Bold);
            label9.ForeColor = Color.FromArgb(24, 20, 22);
            label9.Location = new Point(0, 111);
            label9.Margin = new Padding(0);
            label9.Name = "label9";
            label9.Size = new Size(81, 18);
            label9.TabIndex = 4;
            label9.Text = "Audio 編碼";
            // 
            // combo_ACodec
            // 
            combo_ACodec.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            combo_ACodec.BackColor = Color.Transparent;
            combo_ACodec.ComboItems = new string[]
    {
    "自動",
    "mp4a",
    "opus"
    };
            combo_ACodec.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            combo_ACodec.Location = new Point(146, 101);
            combo_ACodec.Margin = new Padding(0, 4, 0, 4);
            combo_ACodec.Name = "combo_ACodec";
            combo_ACodec.SelectedIndex = 0;
            combo_ACodec.Size = new Size(280, 38);
            combo_ACodec.TabIndex = 5;
            combo_ACodec.Text = "自動";
            // 
            // lblUseMkv
            // 
            lblUseMkv.Anchor = AnchorStyles.Left;
            lblUseMkv.AutoSize = true;
            lblUseMkv.BackColor = Color.Transparent;
            lblUseMkv.Font = new Font("Microsoft JhengHei UI", 10.5F, FontStyle.Bold);
            lblUseMkv.ForeColor = Color.FromArgb(24, 20, 22);
            lblUseMkv.Location = new Point(0, 156);
            lblUseMkv.Margin = new Padding(0);
            lblUseMkv.Name = "lblUseMkv";
            lblUseMkv.Size = new Size(101, 18);
            lblUseMkv.TabIndex = 6;
            lblUseMkv.Text = "MKV 格式封裝";
            // 
            // sw_UseMkv
            // 
            sw_UseMkv.Anchor = AnchorStyles.Left;
            sw_UseMkv.BackColor = Color.Transparent;
            sw_UseMkv.Location = new Point(146, 151);
            sw_UseMkv.Margin = new Padding(0, 4, 0, 4);
            sw_UseMkv.Name = "sw_UseMkv";
            sw_UseMkv.Size = new Size(48, 28);
            sw_UseMkv.TabIndex = 7;
            // 
            // panelAudioTab
            // 
            panelAudioTab.BackColor = Color.Transparent;
            panelAudioTab.ColumnCount = 2;
            panelAudioTab.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 146F));
            panelAudioTab.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelAudioTab.Controls.Add(headerAudio, 0, 0);
            panelAudioTab.Controls.Add(label10, 0, 1);
            panelAudioTab.Controls.Add(combo_ConvertCodec, 1, 1);
            panelAudioTab.Controls.Add(label11, 0, 2);
            panelAudioTab.Controls.Add(combo_ConvertBitrate, 1, 2);
            panelAudioTab.Controls.Add(lblSplitChapters, 0, 3);
            panelAudioTab.Controls.Add(sw_SplitChapters, 1, 3);
            panelAudioTab.Controls.Add(lblNormalizeLoudness, 0, 4);
            panelAudioTab.Controls.Add(sw_NormalizeLoudness, 1, 4);
            panelAudioTab.Controls.Add(cardAudioHint, 0, 5);
            panelAudioTab.Dock = DockStyle.Fill;
            panelAudioTab.Location = new Point(16, 14);
            panelAudioTab.Name = "panelAudioTab";
            panelAudioTab.RowCount = 6;
            panelAudioTab.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            panelAudioTab.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            panelAudioTab.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            panelAudioTab.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            panelAudioTab.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            panelAudioTab.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelAudioTab.Size = new Size(443, 298);
            panelAudioTab.TabIndex = 1;
            panelAudioTab.Visible = false;
            // 
            // headerAudio
            // 
            headerAudio.BackColor = Color.Transparent;
            panelAudioTab.SetColumnSpan(headerAudio, 2);
            headerAudio.Dock = DockStyle.Fill;
            headerAudio.Font = new Font("Microsoft JhengHei UI", 12.5F, FontStyle.Bold);
            headerAudio.Location = new Point(0, 0);
            headerAudio.Margin = new Padding(0, 0, 0, 4);
            headerAudio.Name = "headerAudio";
            headerAudio.Size = new Size(443, 34);
            headerAudio.TabIndex = 0;
            headerAudio.Text = "音訊下載選項";
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.Left;
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.Font = new Font("Microsoft JhengHei UI", 10.5F, FontStyle.Bold);
            label10.ForeColor = Color.FromArgb(24, 20, 22);
            label10.Location = new Point(0, 53);
            label10.Margin = new Padding(0);
            label10.Name = "label10";
            label10.Size = new Size(64, 18);
            label10.TabIndex = 1;
            label10.Text = "輸出格式";
            // 
            // combo_ConvertCodec
            // 
            combo_ConvertCodec.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            combo_ConvertCodec.BackColor = Color.Transparent;
            combo_ConvertCodec.ComboItems = new string[]
    {
    "BEST",
    "M4A",
    "OPUS",
    "MP3",
    "FLAC"
    };
            combo_ConvertCodec.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            combo_ConvertCodec.Location = new Point(146, 43);
            combo_ConvertCodec.Margin = new Padding(0, 4, 0, 4);
            combo_ConvertCodec.Name = "combo_ConvertCodec";
            combo_ConvertCodec.SelectedIndex = 0;
            combo_ConvertCodec.Size = new Size(297, 38);
            combo_ConvertCodec.TabIndex = 2;
            combo_ConvertCodec.Text = "BEST";
            // 
            // label11
            // 
            label11.Anchor = AnchorStyles.Left;
            label11.AutoSize = true;
            label11.BackColor = Color.Transparent;
            label11.Font = new Font("Microsoft JhengHei UI", 10.5F, FontStyle.Bold);
            label11.ForeColor = Color.FromArgb(24, 20, 22);
            label11.Location = new Point(0, 101);
            label11.Margin = new Padding(0);
            label11.Name = "label11";
            label11.Size = new Size(64, 18);
            label11.TabIndex = 3;
            label11.Text = "轉檔音質";
            // 
            // combo_ConvertBitrate
            // 
            combo_ConvertBitrate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            combo_ConvertBitrate.BackColor = Color.Transparent;
            combo_ConvertBitrate.ComboItems = new string[]
    {
    "96K",
    "128K",
    "192K",
    "256K",
    "320K"
    };
            combo_ConvertBitrate.Enabled = false;
            combo_ConvertBitrate.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            combo_ConvertBitrate.Location = new Point(146, 91);
            combo_ConvertBitrate.Margin = new Padding(0, 4, 0, 4);
            combo_ConvertBitrate.Name = "combo_ConvertBitrate";
            combo_ConvertBitrate.SelectedIndex = 0;
            combo_ConvertBitrate.Size = new Size(297, 38);
            combo_ConvertBitrate.TabIndex = 4;
            combo_ConvertBitrate.Text = "96K";
            // 
            // lblSplitChapters
            // 
            lblSplitChapters.Anchor = AnchorStyles.Left;
            lblSplitChapters.AutoSize = true;
            lblSplitChapters.BackColor = Color.Transparent;
            lblSplitChapters.Font = new Font("Microsoft JhengHei UI", 10.5F, FontStyle.Bold);
            lblSplitChapters.ForeColor = Color.FromArgb(24, 20, 22);
            lblSplitChapters.Location = new Point(0, 146);
            lblSplitChapters.Margin = new Padding(0);
            lblSplitChapters.Name = "lblSplitChapters";
            lblSplitChapters.Size = new Size(112, 18);
            lblSplitChapters.TabIndex = 5;
            lblSplitChapters.Text = "按章節分割音軌";
            // 
            // sw_SplitChapters
            // 
            sw_SplitChapters.Anchor = AnchorStyles.Left;
            sw_SplitChapters.BackColor = Color.Transparent;
            sw_SplitChapters.Location = new Point(146, 141);
            sw_SplitChapters.Margin = new Padding(0, 4, 0, 4);
            sw_SplitChapters.Name = "sw_SplitChapters";
            sw_SplitChapters.Size = new Size(48, 28);
            sw_SplitChapters.TabIndex = 6;
            // 
            // lblNormalizeLoudness
            // 
            lblNormalizeLoudness.Anchor = AnchorStyles.Left;
            lblNormalizeLoudness.AutoSize = true;
            lblNormalizeLoudness.BackColor = Color.Transparent;
            lblNormalizeLoudness.Font = new Font("Microsoft JhengHei UI", 10.5F, FontStyle.Bold);
            lblNormalizeLoudness.ForeColor = Color.FromArgb(24, 20, 22);
            lblNormalizeLoudness.Location = new Point(0, 188);
            lblNormalizeLoudness.Margin = new Padding(0);
            lblNormalizeLoudness.Name = "lblNormalizeLoudness";
            lblNormalizeLoudness.Size = new Size(80, 18);
            lblNormalizeLoudness.TabIndex = 7;
            lblNormalizeLoudness.Text = "響度正規化";
            // 
            // sw_NormalizeLoudness
            // 
            sw_NormalizeLoudness.Anchor = AnchorStyles.Left;
            sw_NormalizeLoudness.BackColor = Color.Transparent;
            sw_NormalizeLoudness.Enabled = false;
            sw_NormalizeLoudness.Location = new Point(146, 183);
            sw_NormalizeLoudness.Margin = new Padding(0, 4, 0, 4);
            sw_NormalizeLoudness.Name = "sw_NormalizeLoudness";
            sw_NormalizeLoudness.Size = new Size(48, 28);
            sw_NormalizeLoudness.TabIndex = 8;
            // 
            // cardAudioHint
            // 
            cardAudioHint.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            cardAudioHint.BackColor = Color.Transparent;
            cardAudioHint.BorderColor = Color.FromArgb(255, 194, 206);
            cardAudioHint.CardBackColor = Color.FromArgb(255, 238, 241);
            panelAudioTab.SetColumnSpan(cardAudioHint, 2);
            cardAudioHint.Controls.Add(audioHintLayout);
            cardAudioHint.CornerRadius = 12;
            cardAudioHint.Location = new Point(0, 256);
            cardAudioHint.Margin = new Padding(0, 6, 0, 0);
            cardAudioHint.Name = "cardAudioHint";
            cardAudioHint.Padding = new Padding(12, 8, 12, 8);
            cardAudioHint.Size = new Size(443, 42);
            cardAudioHint.TabIndex = 9;
            // 
            // audioHintLayout
            // 
            audioHintLayout.BackColor = Color.Transparent;
            audioHintLayout.ColumnCount = 2;
            audioHintLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            audioHintLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            audioHintLayout.Controls.Add(badgeAudioHint, 0, 0);
            audioHintLayout.Controls.Add(lblAudioHint, 1, 0);
            audioHintLayout.Dock = DockStyle.Fill;
            audioHintLayout.Location = new Point(12, 8);
            audioHintLayout.Margin = new Padding(0);
            audioHintLayout.Name = "audioHintLayout";
            audioHintLayout.RowCount = 1;
            audioHintLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            audioHintLayout.Size = new Size(419, 26);
            audioHintLayout.TabIndex = 0;
            // 
            // badgeAudioHint
            // 
            badgeAudioHint.Anchor = AnchorStyles.Left;
            badgeAudioHint.BackColor = Color.Transparent;
            badgeAudioHint.BadgeBackColor = Color.White;
            badgeAudioHint.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            badgeAudioHint.Glyph = "i";
            badgeAudioHint.Location = new Point(0, 1);
            badgeAudioHint.Margin = new Padding(0, 0, 10, 0);
            badgeAudioHint.Name = "badgeAudioHint";
            badgeAudioHint.Size = new Size(24, 24);
            badgeAudioHint.TabIndex = 0;
            // 
            // lblAudioHint
            // 
            lblAudioHint.BackColor = Color.Transparent;
            lblAudioHint.Dock = DockStyle.Fill;
            lblAudioHint.Font = new Font("Microsoft JhengHei UI", 8.5F);
            lblAudioHint.ForeColor = Color.FromArgb(108, 97, 102);
            lblAudioHint.Location = new Point(34, 0);
            lblAudioHint.Margin = new Padding(0);
            lblAudioHint.Name = "lblAudioHint";
            lblAudioHint.Size = new Size(385, 26);
            lblAudioHint.TabIndex = 1;
            lblAudioHint.Text = "此分頁僅會下載純音訊檔案（不含影片畫面）";
            lblAudioHint.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cardBottom
            // 
            cardBottom.BackColor = Color.Transparent;
            cardBottom.Controls.Add(bottomLayout);
            cardBottom.Dock = DockStyle.Fill;
            cardBottom.Location = new Point(20, 358);
            cardBottom.Margin = new Padding(0, 16, 0, 0);
            cardBottom.Name = "cardBottom";
            cardBottom.Padding = new Padding(16);
            cardBottom.Size = new Size(1032, 252);
            cardBottom.TabIndex = 1;
            // 
            // bottomLayout
            // 
            bottomLayout.BackColor = Color.Transparent;
            bottomLayout.ColumnCount = 2;
            bottomLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 356F));
            bottomLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            bottomLayout.Controls.Add(pictureBox1, 0, 0);
            bottomLayout.Controls.Add(bottomRightLayout, 1, 0);
            bottomLayout.Dock = DockStyle.Fill;
            bottomLayout.Location = new Point(16, 16);
            bottomLayout.Name = "bottomLayout";
            bottomLayout.RowCount = 1;
            bottomLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            bottomLayout.Size = new Size(1000, 220);
            bottomLayout.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.White;
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Margin = new Padding(0, 0, 18, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(338, 220);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // bottomRightLayout
            // 
            bottomRightLayout.BackColor = Color.Transparent;
            bottomRightLayout.ColumnCount = 1;
            bottomRightLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            bottomRightLayout.Controls.Add(label_Title, 0, 0);
            bottomRightLayout.Controls.Add(progressBarDownload, 0, 1);
            bottomRightLayout.Controls.Add(statsAndActionsRow, 0, 2);
            bottomRightLayout.Dock = DockStyle.Fill;
            bottomRightLayout.Location = new Point(356, 0);
            bottomRightLayout.Margin = new Padding(0);
            bottomRightLayout.Name = "bottomRightLayout";
            bottomRightLayout.RowCount = 3;
            bottomRightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            bottomRightLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            bottomRightLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 120F));
            bottomRightLayout.Size = new Size(638, 214);
            bottomRightLayout.TabIndex = 1;
            // 
            // label_Title
            // 
            label_Title.AutoEllipsis = true;
            label_Title.Cursor = Cursors.Hand;
            label_Title.Dock = DockStyle.Fill;
            label_Title.Font = new Font("Microsoft JhengHei UI", 11.5F, FontStyle.Bold);
            label_Title.ForeColor = Color.FromArgb(24, 20, 22);
            label_Title.Location = new Point(0, 0);
            label_Title.Margin = new Padding(0);
            label_Title.Name = "label_Title";
            label_Title.Size = new Size(632, 68);
            label_Title.TabIndex = 0;
            label_Title.Text = "準備就緒 — 請貼上網址開始下載";
            label_Title.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // progressBarDownload
            // 
            progressBarDownload.BackColor = Color.White;
            progressBarDownload.Dock = DockStyle.Fill;
            progressBarDownload.Location = new Point(0, 74);
            progressBarDownload.Margin = new Padding(0, 6, 0, 10);
            progressBarDownload.Name = "progressBarDownload";
            progressBarDownload.Size = new Size(638, 10);
            progressBarDownload.TabIndex = 1;
            // 
            // statsAndActionsRow
            // 
            statsAndActionsRow.ColumnCount = 2;
            statsAndActionsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            statsAndActionsRow.ColumnStyles.Add(new ColumnStyle());
            statsAndActionsRow.Controls.Add(statsRow, 0, 0);
            statsAndActionsRow.Controls.Add(actionsFlow, 1, 0);
            statsAndActionsRow.Dock = DockStyle.Fill;
            statsAndActionsRow.Location = new Point(0, 94);
            statsAndActionsRow.Margin = new Padding(0);
            statsAndActionsRow.Name = "statsAndActionsRow";
            statsAndActionsRow.RowCount = 1;
            statsAndActionsRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            statsAndActionsRow.Size = new Size(638, 120);
            statsAndActionsRow.TabIndex = 2;
            // 
            // statsRow
            // 
            statsRow.ColumnCount = 2;
            statsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            statsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            statsRow.Controls.Add(statSize, 0, 0);
            statsRow.Controls.Add(statSpeed, 1, 0);
            statsRow.Controls.Add(statProgress, 0, 1);
            statsRow.Controls.Add(statEta, 1, 1);
            statsRow.Dock = DockStyle.Fill;
            statsRow.Location = new Point(0, 0);
            statsRow.Margin = new Padding(0, 0, 14, 0);
            statsRow.Name = "statsRow";
            statsRow.RowCount = 2;
            statsRow.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            statsRow.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            statsRow.Size = new Size(366, 120);
            statsRow.TabIndex = 0;
            // 
            // statSize
            // 
            statSize.BackColor = Color.White;
            statSize.Caption = "檔案大小";
            statSize.Dock = DockStyle.Fill;
            statSize.Location = new Point(0, 3);
            statSize.Margin = new Padding(0, 3, 8, 3);
            statSize.Name = "statSize";
            statSize.Size = new Size(175, 54);
            statSize.TabIndex = 0;
            statSize.ValueText = "0.0 MiB";
            // 
            // statSpeed
            // 
            statSpeed.BackColor = Color.White;
            statSpeed.Caption = "下載速度";
            statSpeed.Dock = DockStyle.Fill;
            statSpeed.Location = new Point(183, 3);
            statSpeed.Margin = new Padding(0, 3, 0, 3);
            statSpeed.Name = "statSpeed";
            statSpeed.Size = new Size(175, 54);
            statSpeed.TabIndex = 1;
            statSpeed.ValueText = "0.0 MiB/s";
            // 
            // statProgress
            // 
            statProgress.BackColor = Color.White;
            statProgress.Caption = "下載進度";
            statProgress.Dock = DockStyle.Fill;
            statProgress.Location = new Point(0, 63);
            statProgress.Margin = new Padding(0, 3, 8, 3);
            statProgress.Name = "statProgress";
            statProgress.Size = new Size(175, 54);
            statProgress.TabIndex = 2;
            statProgress.ValueText = "0%";
            // 
            // statEta
            // 
            statEta.BackColor = Color.White;
            statEta.Caption = "剩餘時間";
            statEta.Dock = DockStyle.Fill;
            statEta.Location = new Point(183, 63);
            statEta.Margin = new Padding(0, 3, 0, 3);
            statEta.Name = "statEta";
            statEta.Size = new Size(175, 54);
            statEta.TabIndex = 3;
            statEta.ValueText = "00:00";
            // 
            // actionsFlow
            // 
            actionsFlow.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            actionsFlow.AutoSize = true;
            actionsFlow.Controls.Add(btn_Abort);
            actionsFlow.Controls.Add(btn_Download);
            actionsFlow.Location = new Point(380, 73);
            actionsFlow.Margin = new Padding(0, 0, 0, 3);
            actionsFlow.Name = "actionsFlow";
            actionsFlow.Size = new Size(258, 44);
            actionsFlow.TabIndex = 1;
            actionsFlow.WrapContents = false;
            // 
            // btn_Abort
            // 
            btn_Abort.BackColor = Color.Transparent;
            btn_Abort.ButtonStyle = YTDLPGUI.Controls.M3ButtonStyle.Outlined;
            btn_Abort.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            btn_Abort.Icon = Properties.Resources.stop;
            btn_Abort.Location = new Point(0, 0);
            btn_Abort.Margin = new Padding(0, 0, 8, 0);
            btn_Abort.Name = "btn_Abort";
            btn_Abort.Size = new Size(108, 44);
            btn_Abort.TabIndex = 0;
            btn_Abort.Text = "ABORT";
            btn_Abort.Click += btn_Abort_Click;
            // 
            // btn_Download
            // 
            btn_Download.BackColor = Color.Transparent;
            btn_Download.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            btn_Download.Icon = Properties.Resources.download;
            btn_Download.Location = new Point(116, 0);
            btn_Download.Margin = new Padding(0);
            btn_Download.Name = "btn_Download";
            btn_Download.Size = new Size(142, 44);
            btn_Download.TabIndex = 1;
            btn_Download.Text = "DOWNLOAD";
            btn_Download.Click += btn_Download_Click;
            // 
            // fmGUI
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(236, 229, 232);
            ClientSize = new Size(1080, 700);
            ControlBox = false;
            Controls.Add(mainShell);
            Font = new Font("Microsoft JhengHei UI", 9.5F);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimumSize = new Size(1000, 650);
            Name = "fmGUI";
            Padding = new Padding(1);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "yt-dlp GUI";
            Load += fmGUI_Load;
            mainShell.ResumeLayout(false);
            headerPanel.ResumeLayout(false);
            headerLayout.ResumeLayout(false);
            headerLayout.PerformLayout();
            brandRow.ResumeLayout(false);
            brandRow.PerformLayout();
            iconBadge.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)iconBadgePic).EndInit();
            rightHeaderFlow.ResumeLayout(false);
            contentLayout.ResumeLayout(false);
            topRow.ResumeLayout(false);
            leftCol.ResumeLayout(false);
            cardUrl.ResumeLayout(false);
            urlCardLayout.ResumeLayout(false);
            urlHeaderLayout.ResumeLayout(false);
            urlHeaderLayout.PerformLayout();
            urlInputBox.ResumeLayout(false);
            urlInputBox.PerformLayout();
            cardPath.ResumeLayout(false);
            pathCardLayout.ResumeLayout(false);
            pathCardLayout.PerformLayout();
            pathRowLayout.ResumeLayout(false);
            pathInputBox.ResumeLayout(false);
            pathInputBox.PerformLayout();
            cardOptions.ResumeLayout(false);
            panelVideoTab.ResumeLayout(false);
            formatCardsRow.ResumeLayout(false);
            panel_Codec.ResumeLayout(false);
            panel_Codec.PerformLayout();
            panelAudioTab.ResumeLayout(false);
            panelAudioTab.PerformLayout();
            cardAudioHint.ResumeLayout(false);
            audioHintLayout.ResumeLayout(false);
            cardBottom.ResumeLayout(false);
            bottomLayout.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            bottomRightLayout.ResumeLayout(false);
            statsAndActionsRow.ResumeLayout(false);
            statsAndActionsRow.PerformLayout();
            statsRow.ResumeLayout(false);
            actionsFlow.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel mainShell;
        private Panel headerPanel;
        private TableLayoutPanel headerLayout;
        private FlowLayoutPanel brandRow;
        private YTDLPGUI.Controls.M3Card iconBadge;
        private PictureBox iconBadgePic;
        private Label labelAppTitle;
        private YTDLPGUI.Controls.M3SegmentedTabs tabSelector;
        private FlowLayoutPanel rightHeaderFlow;
        private YTDLPGUI.Controls.M3Button btn_TopUpdate;
        private YTDLPGUI.Controls.M3WindowButton btn_Minimize;
        private YTDLPGUI.Controls.M3WindowButton btn_Close;
        private TableLayoutPanel contentLayout;
        private TableLayoutPanel topRow;
        private TableLayoutPanel leftCol;
        private YTDLPGUI.Controls.M3Card cardUrl;
        private TableLayoutPanel urlCardLayout;
        private TableLayoutPanel urlHeaderLayout;
        private Label label1;
        private YTDLPGUI.Controls.M3Button btn_Paste;
        private YTDLPGUI.Controls.M3Card urlInputBox;
        private TextBox tb_URL;
        private YTDLPGUI.Controls.M3Card cardPath;
        private TableLayoutPanel pathCardLayout;
        private Label label_DownloadPath;
        private TableLayoutPanel pathRowLayout;
        private YTDLPGUI.Controls.M3Card pathInputBox;
        private TextBox tb_DownloadPath;
        private YTDLPGUI.Controls.M3Button btn_OpenFolder;
        private YTDLPGUI.Controls.M3Button btn_ChangeFolder;
        private YTDLPGUI.Controls.M3Card cardOptions;
        private TableLayoutPanel panelVideoTab;
        private YTDLPGUI.Controls.M3SectionHeader headerVideo;
        private TableLayoutPanel formatCardsRow;
        private YTDLPGUI.Controls.M3OptionCard cardDefault;
        private YTDLPGUI.Controls.M3OptionCard cardCustom;
        private TableLayoutPanel panel_Codec;
        private Label label3;
        private YTDLPGUI.Controls.M3ComboBox combo_MaxRes;
        private Label label4;
        private YTDLPGUI.Controls.M3ComboBox combo_VCodec;
        private Label label9;
        private YTDLPGUI.Controls.M3ComboBox combo_ACodec;
        private Label lblUseMkv;
        private YTDLPGUI.Controls.M3ToggleSwitch sw_UseMkv;
        private TableLayoutPanel panelAudioTab;
        private YTDLPGUI.Controls.M3SectionHeader headerAudio;
        private Label label10;
        private YTDLPGUI.Controls.M3ComboBox combo_ConvertCodec;
        private Label label11;
        private YTDLPGUI.Controls.M3ComboBox combo_ConvertBitrate;
        private Label lblSplitChapters;
        private YTDLPGUI.Controls.M3ToggleSwitch sw_SplitChapters;
        private Label lblNormalizeLoudness;
        private YTDLPGUI.Controls.M3ToggleSwitch sw_NormalizeLoudness;
        private YTDLPGUI.Controls.M3Card cardAudioHint;
        private TableLayoutPanel audioHintLayout;
        private YTDLPGUI.Controls.M3IconBadge badgeAudioHint;
        private Label lblAudioHint;
        private YTDLPGUI.Controls.M3Card cardBottom;
        private TableLayoutPanel bottomLayout;
        private YTDLPGUI.Controls.M3RoundedPictureBox pictureBox1;
        private TableLayoutPanel bottomRightLayout;
        private Label label_Title;
        private YTDLPGUI.Controls.M3LinearProgressBar progressBarDownload;
        private TableLayoutPanel statsAndActionsRow;
        private TableLayoutPanel statsRow;
        private YTDLPGUI.Controls.M3StatCard statSize;
        private YTDLPGUI.Controls.M3StatCard statSpeed;
        private YTDLPGUI.Controls.M3StatCard statProgress;
        private YTDLPGUI.Controls.M3StatCard statEta;
        private FlowLayoutPanel actionsFlow;
        private YTDLPGUI.Controls.M3Button btn_Abort;
        private YTDLPGUI.Controls.M3Button btn_Download;
    }
}
