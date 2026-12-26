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
            tlpShell = new TableLayoutPanel();
            pnlHeader = new Panel();
            tlpHeader = new TableLayoutPanel();
            flpBrand = new FlowLayoutPanel();
            cardAppIcon = new YTDLPGUI.Controls.M3Card();
            picAppIcon = new PictureBox();
            lbAppTitle = new Label();
            tabsMode = new YTDLPGUI.Controls.M3SegmentedTabs();
            flpHeaderActions = new FlowLayoutPanel();
            btnUpdate = new YTDLPGUI.Controls.M3Button();
            btnConsole = new YTDLPGUI.Controls.M3Button();
            btnMinimize = new YTDLPGUI.Controls.M3WindowButton();
            btnClose = new YTDLPGUI.Controls.M3WindowButton();
            tlpContent = new TableLayoutPanel();
            tlpTopRow = new TableLayoutPanel();
            tlpLeftCol = new TableLayoutPanel();
            cardUrl = new YTDLPGUI.Controls.M3Card();
            tlpUrlCard = new TableLayoutPanel();
            tlpUrlHeader = new TableLayoutPanel();
            lbUrl = new Label();
            boxUrl = new YTDLPGUI.Controls.M3Card();
            tbUrl = new TextBox();
            cardPath = new YTDLPGUI.Controls.M3Card();
            tlpPathCard = new TableLayoutPanel();
            lbDownloadPath = new Label();
            tlpPathRow = new TableLayoutPanel();
            boxDownloadPath = new YTDLPGUI.Controls.M3Card();
            tbDownloadPath = new TextBox();
            btnOpenFolder = new YTDLPGUI.Controls.M3Button();
            btnChangeFolder = new YTDLPGUI.Controls.M3Button();
            cardOptions = new YTDLPGUI.Controls.M3Card();
            tlpVideoTab = new TableLayoutPanel();
            secVideo = new YTDLPGUI.Controls.M3SectionHeader();
            tlpFormatCards = new TableLayoutPanel();
            optDefault = new YTDLPGUI.Controls.M3OptionCard();
            optCustom = new YTDLPGUI.Controls.M3OptionCard();
            tlpCodec = new TableLayoutPanel();
            lbMaxRes = new Label();
            cbMaxRes = new YTDLPGUI.Controls.M3ComboBox();
            lbVideoCodec = new Label();
            cbVideoCodec = new YTDLPGUI.Controls.M3ComboBox();
            lbAudioCodec = new Label();
            cbAudioCodec = new YTDLPGUI.Controls.M3ComboBox();
            lbUseMkv = new Label();
            swUseMkv = new YTDLPGUI.Controls.M3ToggleSwitch();
            tlpAudioTab = new TableLayoutPanel();
            secAudio = new YTDLPGUI.Controls.M3SectionHeader();
            lbAudioFormat = new Label();
            cbAudioFormat = new YTDLPGUI.Controls.M3ComboBox();
            lbAudioBitrate = new Label();
            cbAudioBitrate = new YTDLPGUI.Controls.M3ComboBox();
            lbSplitChapters = new Label();
            swSplitChapters = new YTDLPGUI.Controls.M3ToggleSwitch();
            lbNormalizeLoudness = new Label();
            swNormalizeLoudness = new YTDLPGUI.Controls.M3ToggleSwitch();
            cardAudioHint = new YTDLPGUI.Controls.M3Card();
            tlpAudioHint = new TableLayoutPanel();
            badgeAudioHint = new YTDLPGUI.Controls.M3IconBadge();
            lbAudioHint = new Label();
            cardBottom = new YTDLPGUI.Controls.M3Card();
            tlpBottom = new TableLayoutPanel();
            picThumbnail = new YTDLPGUI.Controls.M3RoundedPictureBox();
            tlpBottomRight = new TableLayoutPanel();
            lbVideoTitle = new Label();
            progDownload = new YTDLPGUI.Controls.M3LinearProgressBar();
            tlpStatsAndActions = new TableLayoutPanel();
            tlpStats = new TableLayoutPanel();
            statSize = new YTDLPGUI.Controls.M3StatCard();
            statSpeed = new YTDLPGUI.Controls.M3StatCard();
            statProgress = new YTDLPGUI.Controls.M3StatCard();
            statEta = new YTDLPGUI.Controls.M3StatCard();
            flpActions = new FlowLayoutPanel();
            btnAbort = new YTDLPGUI.Controls.M3Button();
            btnDownload = new YTDLPGUI.Controls.M3Button();
            tlpShell.SuspendLayout();
            pnlHeader.SuspendLayout();
            tlpHeader.SuspendLayout();
            flpBrand.SuspendLayout();
            cardAppIcon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAppIcon).BeginInit();
            flpHeaderActions.SuspendLayout();
            tlpContent.SuspendLayout();
            tlpTopRow.SuspendLayout();
            tlpLeftCol.SuspendLayout();
            cardUrl.SuspendLayout();
            tlpUrlCard.SuspendLayout();
            tlpUrlHeader.SuspendLayout();
            boxUrl.SuspendLayout();
            cardPath.SuspendLayout();
            tlpPathCard.SuspendLayout();
            tlpPathRow.SuspendLayout();
            boxDownloadPath.SuspendLayout();
            cardOptions.SuspendLayout();
            tlpVideoTab.SuspendLayout();
            tlpFormatCards.SuspendLayout();
            tlpCodec.SuspendLayout();
            tlpAudioTab.SuspendLayout();
            cardAudioHint.SuspendLayout();
            tlpAudioHint.SuspendLayout();
            cardBottom.SuspendLayout();
            tlpBottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picThumbnail).BeginInit();
            tlpBottomRight.SuspendLayout();
            tlpStatsAndActions.SuspendLayout();
            tlpStats.SuspendLayout();
            flpActions.SuspendLayout();
            SuspendLayout();
            // 
            // tlpShell
            // 
            tlpShell.BackColor = Color.FromArgb(250, 248, 249);
            tlpShell.ColumnCount = 1;
            tlpShell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpShell.Controls.Add(pnlHeader, 0, 0);
            tlpShell.Controls.Add(tlpContent, 0, 1);
            tlpShell.Dock = DockStyle.Fill;
            tlpShell.Location = new Point(1, 1);
            tlpShell.Name = "tlpShell";
            tlpShell.RowCount = 2;
            tlpShell.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            tlpShell.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpShell.Size = new Size(1078, 698);
            tlpShell.TabIndex = 0;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(tlpHeader);
            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(20, 0, 20, 1);
            pnlHeader.Size = new Size(1078, 64);
            pnlHeader.TabIndex = 0;
            pnlHeader.Paint += pnlHeader_Paint;
            // 
            // tlpHeader
            // 
            tlpHeader.BackColor = Color.Transparent;
            tlpHeader.ColumnCount = 3;
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpHeader.ColumnStyles.Add(new ColumnStyle());
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpHeader.Controls.Add(flpBrand, 0, 0);
            tlpHeader.Controls.Add(tabsMode, 1, 0);
            tlpHeader.Controls.Add(flpHeaderActions, 2, 0);
            tlpHeader.Dock = DockStyle.Fill;
            tlpHeader.Location = new Point(20, 0);
            tlpHeader.Name = "tlpHeader";
            tlpHeader.RowCount = 1;
            tlpHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpHeader.Size = new Size(1038, 63);
            tlpHeader.TabIndex = 0;
            // 
            // flpBrand
            // 
            flpBrand.Anchor = AnchorStyles.Left;
            flpBrand.AutoSize = true;
            flpBrand.BackColor = Color.Transparent;
            flpBrand.Controls.Add(cardAppIcon);
            flpBrand.Controls.Add(lbAppTitle);
            flpBrand.Location = new Point(3, 7);
            flpBrand.Name = "flpBrand";
            flpBrand.Size = new Size(161, 48);
            flpBrand.TabIndex = 0;
            flpBrand.WrapContents = false;
            // 
            // cardAppIcon
            // 
            cardAppIcon.BackColor = Color.Transparent;
            cardAppIcon.BorderWidth = 0F;
            cardAppIcon.CardBackColor = Color.Transparent;
            cardAppIcon.Controls.Add(picAppIcon);
            cardAppIcon.CornerRadius = 0;
            cardAppIcon.Location = new Point(0, 0);
            cardAppIcon.Margin = new Padding(0, 0, 10, 0);
            cardAppIcon.Name = "cardAppIcon";
            cardAppIcon.Padding = new Padding(0);
            cardAppIcon.Size = new Size(48, 48);
            cardAppIcon.TabIndex = 0;
            // 
            // picAppIcon
            // 
            picAppIcon.BackColor = Color.Transparent;
            picAppIcon.Dock = DockStyle.Fill;
            picAppIcon.Location = new Point(0, 0);
            picAppIcon.Name = "picAppIcon";
            picAppIcon.Size = new Size(48, 48);
            picAppIcon.SizeMode = PictureBoxSizeMode.Zoom;
            picAppIcon.TabIndex = 0;
            picAppIcon.TabStop = false;
            // 
            // lbAppTitle
            // 
            lbAppTitle.Anchor = AnchorStyles.Left;
            lbAppTitle.AutoSize = true;
            lbAppTitle.Font = new Font("Microsoft JhengHei UI", 14F, FontStyle.Bold);
            lbAppTitle.ForeColor = Color.FromArgb(24, 20, 22);
            lbAppTitle.Location = new Point(58, 12);
            lbAppTitle.Margin = new Padding(0);
            lbAppTitle.Name = "lbAppTitle";
            lbAppTitle.Size = new Size(103, 24);
            lbAppTitle.TabIndex = 1;
            lbAppTitle.Text = "yt-dlp GUI";
            // 
            // tabsMode
            // 
            tabsMode.Anchor = AnchorStyles.None;
            tabsMode.Font = new Font("Consolas", 9.5F, FontStyle.Regular);
            tabsMode.Items = new string[]
    {
    "VIDEO",
    "AUDIO",
    "OPTION"
    };
            tabsMode.Location = new Point(354, 10);
            tabsMode.Name = "tabsMode";
            tabsMode.Size = new Size(330, 42);
            tabsMode.TabIndex = 1;
            // 
            // flpHeaderActions
            // 
            flpHeaderActions.Anchor = AnchorStyles.Right;
            flpHeaderActions.AutoSize = true;
            flpHeaderActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpHeaderActions.BackColor = Color.Transparent;
            flpHeaderActions.Controls.Add(btnUpdate);
            flpHeaderActions.Controls.Add(btnConsole);
            flpHeaderActions.Controls.Add(btnMinimize);
            flpHeaderActions.Controls.Add(btnClose);
            flpHeaderActions.Location = new Point(869, 13);
            flpHeaderActions.Name = "flpHeaderActions";
            flpHeaderActions.Size = new Size(166, 36);
            flpHeaderActions.TabIndex = 2;
            flpHeaderActions.WrapContents = false;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.Transparent;
            btnUpdate.ButtonStyle = YTDLPGUI.Controls.M3ButtonStyle.NeutralTonal;
            btnUpdate.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            btnUpdate.Location = new Point(0, 0);
            btnUpdate.Margin = new Padding(0, 0, 6, 0);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(36, 36);
            btnUpdate.TabIndex = 0;
            btnUpdate.Text = "";
            btnUpdate.VectorIcon = YTDLPGUI.Controls.M3VectorIcon.Update;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnConsole
            // 
            btnConsole.BackColor = Color.Transparent;
            btnConsole.ButtonStyle = YTDLPGUI.Controls.M3ButtonStyle.NeutralTonal;
            btnConsole.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            btnConsole.Location = new Point(42, 0);
            btnConsole.Margin = new Padding(0, 0, 10, 0);
            btnConsole.Name = "btnConsole";
            btnConsole.Size = new Size(36, 36);
            btnConsole.TabIndex = 1;
            btnConsole.Text = "";
            btnConsole.VectorIcon = YTDLPGUI.Controls.M3VectorIcon.Console;
            btnConsole.Click += btnConsole_Click;
            // 
            // btnMinimize
            // 
            btnMinimize.BackColor = Color.Transparent;
            btnMinimize.Kind = YTDLPGUI.Controls.M3WindowButtonKind.Minimize;
            btnMinimize.Location = new Point(88, 0);
            btnMinimize.Margin = new Padding(0, 0, 6, 0);
            btnMinimize.Name = "btnMinimize";
            btnMinimize.Size = new Size(36, 36);
            btnMinimize.TabIndex = 2;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.Transparent;
            btnClose.Location = new Point(130, 0);
            btnClose.Margin = new Padding(0);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(36, 36);
            btnClose.TabIndex = 3;
            // 
            // tlpContent
            // 
            tlpContent.BackColor = Color.FromArgb(250, 248, 249);
            tlpContent.ColumnCount = 1;
            tlpContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpContent.Controls.Add(tlpTopRow, 0, 0);
            tlpContent.Controls.Add(cardBottom, 0, 1);
            tlpContent.Dock = DockStyle.Fill;
            tlpContent.Location = new Point(3, 67);
            tlpContent.Name = "tlpContent";
            tlpContent.Padding = new Padding(20, 16, 20, 18);
            tlpContent.RowCount = 2;
            tlpContent.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpContent.RowStyles.Add(new RowStyle(SizeType.Absolute, 268F));
            tlpContent.Size = new Size(1072, 628);
            tlpContent.TabIndex = 1;
            // 
            // tlpTopRow
            // 
            tlpTopRow.ColumnCount = 2;
            tlpTopRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
            tlpTopRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            tlpTopRow.Controls.Add(tlpLeftCol, 0, 0);
            tlpTopRow.Controls.Add(cardOptions, 1, 0);
            tlpTopRow.Dock = DockStyle.Fill;
            tlpTopRow.Location = new Point(20, 16);
            tlpTopRow.Margin = new Padding(0);
            tlpTopRow.Name = "tlpTopRow";
            tlpTopRow.RowCount = 1;
            tlpTopRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTopRow.Size = new Size(1032, 326);
            tlpTopRow.TabIndex = 0;
            // 
            // tlpLeftCol
            // 
            tlpLeftCol.ColumnCount = 1;
            tlpLeftCol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpLeftCol.Controls.Add(cardUrl, 0, 0);
            tlpLeftCol.Controls.Add(cardPath, 0, 1);
            tlpLeftCol.Dock = DockStyle.Fill;
            tlpLeftCol.Location = new Point(0, 0);
            tlpLeftCol.Margin = new Padding(0, 0, 14, 0);
            tlpLeftCol.Name = "tlpLeftCol";
            tlpLeftCol.RowCount = 2;
            tlpLeftCol.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpLeftCol.RowStyles.Add(new RowStyle(SizeType.Absolute, 114F));
            tlpLeftCol.Size = new Size(543, 326);
            tlpLeftCol.TabIndex = 0;
            // 
            // cardUrl
            // 
            cardUrl.BackColor = Color.Transparent;
            cardUrl.Controls.Add(tlpUrlCard);
            cardUrl.Dock = DockStyle.Fill;
            cardUrl.Location = new Point(0, 0);
            cardUrl.Margin = new Padding(0, 0, 0, 14);
            cardUrl.Name = "cardUrl";
            cardUrl.Padding = new Padding(16, 12, 16, 14);
            cardUrl.Size = new Size(543, 198);
            cardUrl.TabIndex = 0;
            // 
            // tlpUrlCard
            // 
            tlpUrlCard.BackColor = Color.Transparent;
            tlpUrlCard.ColumnCount = 1;
            tlpUrlCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpUrlCard.Controls.Add(tlpUrlHeader, 0, 0);
            tlpUrlCard.Controls.Add(boxUrl, 0, 1);
            tlpUrlCard.Dock = DockStyle.Fill;
            tlpUrlCard.Location = new Point(16, 12);
            tlpUrlCard.Name = "tlpUrlCard";
            tlpUrlCard.RowCount = 2;
            tlpUrlCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tlpUrlCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpUrlCard.Size = new Size(511, 172);
            tlpUrlCard.TabIndex = 0;
            // 
            // tlpUrlHeader
            // 
            tlpUrlHeader.ColumnCount = 1;
            tlpUrlHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpUrlHeader.Controls.Add(lbUrl, 0, 0);
            tlpUrlHeader.Dock = DockStyle.Fill;
            tlpUrlHeader.Location = new Point(0, 0);
            tlpUrlHeader.Margin = new Padding(0);
            tlpUrlHeader.Name = "tlpUrlHeader";
            tlpUrlHeader.RowCount = 1;
            tlpUrlHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpUrlHeader.Size = new Size(511, 28);
            tlpUrlHeader.TabIndex = 0;
            // 
            // lbUrl
            // 
            lbUrl.Anchor = AnchorStyles.Left;
            lbUrl.AutoSize = true;
            lbUrl.Font = new Font("Microsoft JhengHei UI", 10.5F, FontStyle.Bold);
            lbUrl.ForeColor = Color.FromArgb(24, 20, 22);
            lbUrl.Location = new Point(0, 5);
            lbUrl.Margin = new Padding(0);
            lbUrl.Name = "lbUrl";
            lbUrl.Size = new Size(77, 18);
            lbUrl.TabIndex = 0;
            lbUrl.Text = "網址 (URL)";
            // 
            // boxUrl
            // 
            boxUrl.CardBackColor = Color.FromArgb(246, 242, 244);
            boxUrl.Controls.Add(tbUrl);
            boxUrl.CornerRadius = 10;
            boxUrl.Dock = DockStyle.Fill;
            boxUrl.Location = new Point(0, 34);
            boxUrl.Margin = new Padding(0, 6, 0, 0);
            boxUrl.Name = "boxUrl";
            boxUrl.Padding = new Padding(10, 8, 10, 8);
            boxUrl.Size = new Size(511, 138);
            boxUrl.TabIndex = 1;
            // 
            // tbUrl
            // 
            tbUrl.BackColor = Color.FromArgb(246, 242, 244);
            tbUrl.BorderStyle = BorderStyle.None;
            tbUrl.Dock = DockStyle.Fill;
            tbUrl.Font = new Font("Microsoft JhengHei UI", 10F);
            tbUrl.ForeColor = Color.FromArgb(24, 20, 22);
            tbUrl.Location = new Point(10, 8);
            tbUrl.Multiline = true;
            tbUrl.Name = "tbUrl";
            tbUrl.PlaceholderText = "請貼上影片或播放清單網址（每行一個）...";
            tbUrl.ScrollBars = ScrollBars.Vertical;
            tbUrl.Size = new Size(491, 118);
            tbUrl.TabIndex = 0;
            tbUrl.WordWrap = false;
            // 
            // cardPath
            // 
            cardPath.BackColor = Color.Transparent;
            cardPath.Controls.Add(tlpPathCard);
            cardPath.Dock = DockStyle.Fill;
            cardPath.Location = new Point(0, 212);
            cardPath.Margin = new Padding(0);
            cardPath.Name = "cardPath";
            cardPath.Padding = new Padding(16, 12, 16, 14);
            cardPath.Size = new Size(543, 114);
            cardPath.TabIndex = 1;
            // 
            // tlpPathCard
            // 
            tlpPathCard.BackColor = Color.Transparent;
            tlpPathCard.ColumnCount = 1;
            tlpPathCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpPathCard.Controls.Add(lbDownloadPath, 0, 0);
            tlpPathCard.Controls.Add(tlpPathRow, 0, 1);
            tlpPathCard.Dock = DockStyle.Fill;
            tlpPathCard.Location = new Point(16, 12);
            tlpPathCard.Name = "tlpPathCard";
            tlpPathCard.RowCount = 2;
            tlpPathCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tlpPathCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpPathCard.Size = new Size(511, 88);
            tlpPathCard.TabIndex = 0;
            // 
            // lbDownloadPath
            // 
            lbDownloadPath.Anchor = AnchorStyles.Left;
            lbDownloadPath.AutoSize = true;
            lbDownloadPath.Font = new Font("Microsoft JhengHei UI", 10.5F, FontStyle.Bold);
            lbDownloadPath.ForeColor = Color.FromArgb(24, 20, 22);
            lbDownloadPath.Location = new Point(0, 5);
            lbDownloadPath.Margin = new Padding(0);
            lbDownloadPath.Name = "lbDownloadPath";
            lbDownloadPath.Size = new Size(64, 18);
            lbDownloadPath.TabIndex = 0;
            lbDownloadPath.Text = "下載位置";
            // 
            // tlpPathRow
            // 
            tlpPathRow.ColumnCount = 3;
            tlpPathRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpPathRow.ColumnStyles.Add(new ColumnStyle());
            tlpPathRow.ColumnStyles.Add(new ColumnStyle());
            tlpPathRow.Controls.Add(boxDownloadPath, 0, 0);
            tlpPathRow.Controls.Add(btnOpenFolder, 1, 0);
            tlpPathRow.Controls.Add(btnChangeFolder, 2, 0);
            tlpPathRow.Dock = DockStyle.Fill;
            tlpPathRow.Location = new Point(0, 34);
            tlpPathRow.Margin = new Padding(0, 6, 0, 0);
            tlpPathRow.Name = "tlpPathRow";
            tlpPathRow.RowCount = 1;
            tlpPathRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpPathRow.Size = new Size(511, 54);
            tlpPathRow.TabIndex = 1;
            // 
            // boxDownloadPath
            // 
            boxDownloadPath.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            boxDownloadPath.BackColor = Color.Transparent;
            boxDownloadPath.CardBackColor = Color.FromArgb(246, 242, 244);
            boxDownloadPath.Controls.Add(tbDownloadPath);
            boxDownloadPath.CornerRadius = 10;
            boxDownloadPath.Location = new Point(0, 9);
            boxDownloadPath.Margin = new Padding(0, 0, 8, 0);
            boxDownloadPath.Name = "boxDownloadPath";
            boxDownloadPath.Padding = new Padding(10, 9, 10, 7);
            boxDownloadPath.Size = new Size(331, 36);
            boxDownloadPath.TabIndex = 0;
            // 
            // tbDownloadPath
            // 
            tbDownloadPath.BackColor = Color.FromArgb(246, 242, 244);
            tbDownloadPath.BorderStyle = BorderStyle.None;
            tbDownloadPath.Cursor = Cursors.Hand;
            tbDownloadPath.Dock = DockStyle.Fill;
            tbDownloadPath.Font = new Font("Microsoft JhengHei UI", 9.5F);
            tbDownloadPath.ForeColor = Color.FromArgb(24, 20, 22);
            tbDownloadPath.Location = new Point(10, 7);
            tbDownloadPath.Name = "tbDownloadPath";
            tbDownloadPath.ReadOnly = true;
            tbDownloadPath.Size = new Size(311, 17);
            tbDownloadPath.TabIndex = 0;
            tbDownloadPath.MouseClick += tbDownloadPath_MouseClick;
            // 
            // btnOpenFolder
            // 
            btnOpenFolder.Anchor = AnchorStyles.None;
            btnOpenFolder.BackColor = Color.Transparent;
            btnOpenFolder.ButtonStyle = YTDLPGUI.Controls.M3ButtonStyle.NeutralTonal;
            btnOpenFolder.Font = new Font("Microsoft JhengHei UI", 9F, FontStyle.Bold);
            btnOpenFolder.Location = new Point(339, 9);
            btnOpenFolder.Margin = new Padding(0, 0, 6, 0);
            btnOpenFolder.Name = "btnOpenFolder";
            btnOpenFolder.Size = new Size(98, 36);
            btnOpenFolder.TabIndex = 1;
            btnOpenFolder.Text = "開啟資料夾";
            // 
            // btnChangeFolder
            // 
            btnChangeFolder.Anchor = AnchorStyles.None;
            btnChangeFolder.BackColor = Color.Transparent;
            btnChangeFolder.ButtonStyle = YTDLPGUI.Controls.M3ButtonStyle.Tonal;
            btnChangeFolder.Font = new Font("Microsoft JhengHei UI", 9F, FontStyle.Bold);
            btnChangeFolder.Location = new Point(443, 9);
            btnChangeFolder.Margin = new Padding(0);
            btnChangeFolder.Name = "btnChangeFolder";
            btnChangeFolder.Size = new Size(68, 36);
            btnChangeFolder.TabIndex = 2;
            btnChangeFolder.Text = "變更";
            // 
            // cardOptions
            // 
            cardOptions.BackColor = Color.Transparent;
            cardOptions.Controls.Add(tlpVideoTab);
            cardOptions.Controls.Add(tlpAudioTab);
            cardOptions.Dock = DockStyle.Fill;
            cardOptions.Location = new Point(557, 0);
            cardOptions.Margin = new Padding(0);
            cardOptions.Name = "cardOptions";
            cardOptions.Padding = new Padding(16, 14, 16, 14);
            cardOptions.Size = new Size(475, 326);
            cardOptions.TabIndex = 1;
            // 
            // tlpVideoTab
            // 
            tlpVideoTab.BackColor = Color.Transparent;
            tlpVideoTab.ColumnCount = 1;
            tlpVideoTab.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpVideoTab.Controls.Add(secVideo, 0, 0);
            tlpVideoTab.Controls.Add(tlpFormatCards, 0, 1);
            tlpVideoTab.Controls.Add(tlpCodec, 0, 2);
            tlpVideoTab.Dock = DockStyle.Fill;
            tlpVideoTab.Location = new Point(16, 14);
            tlpVideoTab.Name = "tlpVideoTab";
            tlpVideoTab.RowCount = 3;
            tlpVideoTab.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tlpVideoTab.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tlpVideoTab.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpVideoTab.Size = new Size(443, 298);
            tlpVideoTab.TabIndex = 0;
            // 
            // secVideo
            // 
            secVideo.BackColor = Color.Transparent;
            secVideo.Dock = DockStyle.Fill;
            secVideo.Font = new Font("Microsoft JhengHei UI", 12.5F, FontStyle.Bold);
            secVideo.Location = new Point(0, 0);
            secVideo.Margin = new Padding(0, 0, 0, 4);
            secVideo.Name = "secVideo";
            secVideo.Size = new Size(443, 34);
            secVideo.TabIndex = 0;
            secVideo.Text = "影片下載選項";
            // 
            // tlpFormatCards
            // 
            tlpFormatCards.ColumnCount = 2;
            tlpFormatCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFormatCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFormatCards.Controls.Add(optDefault, 0, 0);
            tlpFormatCards.Controls.Add(optCustom, 1, 0);
            tlpFormatCards.Dock = DockStyle.Fill;
            tlpFormatCards.Location = new Point(0, 38);
            tlpFormatCards.Margin = new Padding(0, 0, 0, 8);
            tlpFormatCards.Name = "tlpFormatCards";
            tlpFormatCards.RowCount = 1;
            tlpFormatCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpFormatCards.Size = new Size(443, 62);
            tlpFormatCards.TabIndex = 1;
            // 
            // optDefault
            // 
            optDefault.BackColor = Color.Transparent;
            optDefault.CornerRadius = 16;
            optDefault.Dock = DockStyle.Fill;
            optDefault.IsSelectable = true;
            optDefault.Location = new Point(0, 0);
            optDefault.Margin = new Padding(0, 0, 6, 0);
            optDefault.Name = "optDefault";
            optDefault.Selected = true;
            optDefault.Size = new Size(215, 62);
            optDefault.Subtitle = "預設最佳格式 (MP4)";
            optDefault.TabIndex = 0;
            optDefault.Title = "Default";
            // 
            // optCustom
            // 
            optCustom.BackColor = Color.Transparent;
            optCustom.CornerRadius = 16;
            optCustom.Dock = DockStyle.Fill;
            optCustom.IsSelectable = true;
            optCustom.Location = new Point(227, 0);
            optCustom.Margin = new Padding(6, 0, 0, 0);
            optCustom.Name = "optCustom";
            optCustom.Size = new Size(216, 62);
            optCustom.Subtitle = "自訂格式";
            optCustom.TabIndex = 1;
            optCustom.Title = "Custom";
            // 
            // tlpCodec
            // 
            tlpCodec.ColumnCount = 2;
            tlpCodec.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 146F));
            tlpCodec.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCodec.Controls.Add(lbMaxRes, 0, 0);
            tlpCodec.Controls.Add(cbMaxRes, 1, 0);
            tlpCodec.Controls.Add(lbVideoCodec, 0, 1);
            tlpCodec.Controls.Add(cbVideoCodec, 1, 1);
            tlpCodec.Controls.Add(lbAudioCodec, 0, 2);
            tlpCodec.Controls.Add(cbAudioCodec, 1, 2);
            tlpCodec.Controls.Add(lbUseMkv, 0, 3);
            tlpCodec.Controls.Add(swUseMkv, 1, 3);
            tlpCodec.Dock = DockStyle.Fill;
            tlpCodec.Location = new Point(0, 112);
            tlpCodec.Margin = new Padding(0, 4, 0, 0);
            tlpCodec.Name = "tlpCodec";
            tlpCodec.RowCount = 4;
            tlpCodec.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpCodec.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpCodec.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpCodec.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCodec.Size = new Size(443, 186);
            tlpCodec.TabIndex = 2;
            // 
            // lbMaxRes
            // 
            lbMaxRes.Anchor = AnchorStyles.Left;
            lbMaxRes.AutoSize = true;
            lbMaxRes.BackColor = Color.Transparent;
            lbMaxRes.Font = new Font("Microsoft JhengHei UI", 10.5F, FontStyle.Bold);
            lbMaxRes.ForeColor = Color.FromArgb(24, 20, 22);
            lbMaxRes.Location = new Point(0, 15);
            lbMaxRes.Margin = new Padding(0);
            lbMaxRes.Name = "lbMaxRes";
            lbMaxRes.Size = new Size(78, 18);
            lbMaxRes.TabIndex = 0;
            lbMaxRes.Text = "最大解析度";
            // 
            // cbMaxRes
            // 
            cbMaxRes.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cbMaxRes.BackColor = Color.Transparent;
            cbMaxRes.ComboItems = new string[]
    {
    "480P",
    "720P",
    "1080P",
    "1440P",
    "2160P",
    "4320P"
    };
            cbMaxRes.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            cbMaxRes.Location = new Point(146, 5);
            cbMaxRes.Margin = new Padding(0, 4, 0, 4);
            cbMaxRes.Name = "cbMaxRes";
            cbMaxRes.SelectedIndex = 0;
            cbMaxRes.Size = new Size(280, 38);
            cbMaxRes.TabIndex = 1;
            cbMaxRes.Text = "480P";
            // 
            // lbVideoCodec
            // 
            lbVideoCodec.Anchor = AnchorStyles.Left;
            lbVideoCodec.AutoSize = true;
            lbVideoCodec.BackColor = Color.Transparent;
            lbVideoCodec.Font = new Font("Microsoft JhengHei UI", 10.5F, FontStyle.Bold);
            lbVideoCodec.ForeColor = Color.FromArgb(24, 20, 22);
            lbVideoCodec.Location = new Point(0, 63);
            lbVideoCodec.Margin = new Padding(0);
            lbVideoCodec.Name = "lbVideoCodec";
            lbVideoCodec.Size = new Size(80, 18);
            lbVideoCodec.TabIndex = 2;
            lbVideoCodec.Text = "Video 編碼";
            // 
            // cbVideoCodec
            // 
            cbVideoCodec.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cbVideoCodec.BackColor = Color.Transparent;
            cbVideoCodec.ComboItems = new string[]
    {
    "自動",
    "AVC",
    "VP9",
    "AV1"
    };
            cbVideoCodec.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            cbVideoCodec.Location = new Point(146, 53);
            cbVideoCodec.Margin = new Padding(0, 4, 0, 4);
            cbVideoCodec.Name = "cbVideoCodec";
            cbVideoCodec.SelectedIndex = 0;
            cbVideoCodec.Size = new Size(280, 38);
            cbVideoCodec.TabIndex = 3;
            cbVideoCodec.Text = "自動";
            // 
            // lbAudioCodec
            // 
            lbAudioCodec.Anchor = AnchorStyles.Left;
            lbAudioCodec.AutoSize = true;
            lbAudioCodec.BackColor = Color.Transparent;
            lbAudioCodec.Font = new Font("Microsoft JhengHei UI", 10.5F, FontStyle.Bold);
            lbAudioCodec.ForeColor = Color.FromArgb(24, 20, 22);
            lbAudioCodec.Location = new Point(0, 111);
            lbAudioCodec.Margin = new Padding(0);
            lbAudioCodec.Name = "lbAudioCodec";
            lbAudioCodec.Size = new Size(81, 18);
            lbAudioCodec.TabIndex = 4;
            lbAudioCodec.Text = "Audio 編碼";
            // 
            // cbAudioCodec
            // 
            cbAudioCodec.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cbAudioCodec.BackColor = Color.Transparent;
            cbAudioCodec.ComboItems = new string[]
    {
    "自動",
    "mp4a",
    "opus"
    };
            cbAudioCodec.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            cbAudioCodec.Location = new Point(146, 101);
            cbAudioCodec.Margin = new Padding(0, 4, 0, 4);
            cbAudioCodec.Name = "cbAudioCodec";
            cbAudioCodec.SelectedIndex = 0;
            cbAudioCodec.Size = new Size(280, 38);
            cbAudioCodec.TabIndex = 5;
            cbAudioCodec.Text = "自動";
            // 
            // lbUseMkv
            // 
            lbUseMkv.Anchor = AnchorStyles.Left;
            lbUseMkv.AutoSize = true;
            lbUseMkv.BackColor = Color.Transparent;
            lbUseMkv.Font = new Font("Microsoft JhengHei UI", 10.5F, FontStyle.Bold);
            lbUseMkv.ForeColor = Color.FromArgb(24, 20, 22);
            lbUseMkv.Location = new Point(0, 156);
            lbUseMkv.Margin = new Padding(0);
            lbUseMkv.Name = "lbUseMkv";
            lbUseMkv.Size = new Size(101, 18);
            lbUseMkv.TabIndex = 6;
            lbUseMkv.Text = "MKV 格式封裝";
            // 
            // swUseMkv
            // 
            swUseMkv.Anchor = AnchorStyles.Left;
            swUseMkv.BackColor = Color.Transparent;
            swUseMkv.Location = new Point(146, 151);
            swUseMkv.Margin = new Padding(0, 4, 0, 4);
            swUseMkv.Name = "swUseMkv";
            swUseMkv.Size = new Size(48, 28);
            swUseMkv.TabIndex = 7;
            // 
            // tlpAudioTab
            // 
            tlpAudioTab.BackColor = Color.Transparent;
            tlpAudioTab.ColumnCount = 2;
            tlpAudioTab.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 146F));
            tlpAudioTab.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpAudioTab.Controls.Add(secAudio, 0, 0);
            tlpAudioTab.Controls.Add(lbAudioFormat, 0, 1);
            tlpAudioTab.Controls.Add(cbAudioFormat, 1, 1);
            tlpAudioTab.Controls.Add(lbAudioBitrate, 0, 2);
            tlpAudioTab.Controls.Add(cbAudioBitrate, 1, 2);
            tlpAudioTab.Controls.Add(lbSplitChapters, 0, 3);
            tlpAudioTab.Controls.Add(swSplitChapters, 1, 3);
            tlpAudioTab.Controls.Add(lbNormalizeLoudness, 0, 4);
            tlpAudioTab.Controls.Add(swNormalizeLoudness, 1, 4);
            tlpAudioTab.Controls.Add(cardAudioHint, 0, 5);
            tlpAudioTab.Dock = DockStyle.Fill;
            tlpAudioTab.Location = new Point(16, 14);
            tlpAudioTab.Name = "tlpAudioTab";
            tlpAudioTab.RowCount = 6;
            tlpAudioTab.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tlpAudioTab.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpAudioTab.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpAudioTab.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpAudioTab.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpAudioTab.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpAudioTab.Size = new Size(443, 298);
            tlpAudioTab.TabIndex = 1;
            tlpAudioTab.Visible = false;
            // 
            // secAudio
            // 
            secAudio.BackColor = Color.Transparent;
            tlpAudioTab.SetColumnSpan(secAudio, 2);
            secAudio.Dock = DockStyle.Fill;
            secAudio.Font = new Font("Microsoft JhengHei UI", 12.5F, FontStyle.Bold);
            secAudio.Location = new Point(0, 0);
            secAudio.Margin = new Padding(0, 0, 0, 4);
            secAudio.Name = "secAudio";
            secAudio.Size = new Size(443, 34);
            secAudio.TabIndex = 0;
            secAudio.Text = "音訊下載選項";
            // 
            // lbAudioFormat
            // 
            lbAudioFormat.Anchor = AnchorStyles.Left;
            lbAudioFormat.AutoSize = true;
            lbAudioFormat.BackColor = Color.Transparent;
            lbAudioFormat.Font = new Font("Microsoft JhengHei UI", 10.5F, FontStyle.Bold);
            lbAudioFormat.ForeColor = Color.FromArgb(24, 20, 22);
            lbAudioFormat.Location = new Point(0, 53);
            lbAudioFormat.Margin = new Padding(0);
            lbAudioFormat.Name = "lbAudioFormat";
            lbAudioFormat.Size = new Size(64, 18);
            lbAudioFormat.TabIndex = 1;
            lbAudioFormat.Text = "輸出格式";
            // 
            // cbAudioFormat
            // 
            cbAudioFormat.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cbAudioFormat.BackColor = Color.Transparent;
            cbAudioFormat.ComboItems = new string[]
    {
    "BEST",
    "M4A",
    "MP3",
    "FLAC"
    };
            cbAudioFormat.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            cbAudioFormat.Location = new Point(146, 43);
            cbAudioFormat.Margin = new Padding(0, 4, 0, 4);
            cbAudioFormat.Name = "cbAudioFormat";
            cbAudioFormat.SelectedIndex = 0;
            cbAudioFormat.Size = new Size(297, 38);
            cbAudioFormat.TabIndex = 2;
            cbAudioFormat.Text = "BEST";
            // 
            // lbAudioBitrate
            // 
            lbAudioBitrate.Anchor = AnchorStyles.Left;
            lbAudioBitrate.AutoSize = true;
            lbAudioBitrate.BackColor = Color.Transparent;
            lbAudioBitrate.Font = new Font("Microsoft JhengHei UI", 10.5F, FontStyle.Bold);
            lbAudioBitrate.ForeColor = Color.FromArgb(24, 20, 22);
            lbAudioBitrate.Location = new Point(0, 101);
            lbAudioBitrate.Margin = new Padding(0);
            lbAudioBitrate.Name = "lbAudioBitrate";
            lbAudioBitrate.Size = new Size(64, 18);
            lbAudioBitrate.TabIndex = 3;
            lbAudioBitrate.Text = "轉檔音質";
            // 
            // cbAudioBitrate
            // 
            cbAudioBitrate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cbAudioBitrate.BackColor = Color.Transparent;
            cbAudioBitrate.ComboItems = new string[]
    {
    "96K",
    "128K",
    "192K",
    "256K",
    "320K"
    };
            cbAudioBitrate.Enabled = false;
            cbAudioBitrate.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            cbAudioBitrate.Location = new Point(146, 91);
            cbAudioBitrate.Margin = new Padding(0, 4, 0, 4);
            cbAudioBitrate.Name = "cbAudioBitrate";
            cbAudioBitrate.SelectedIndex = 0;
            cbAudioBitrate.Size = new Size(297, 38);
            cbAudioBitrate.TabIndex = 4;
            cbAudioBitrate.Text = "96K";
            // 
            // lbSplitChapters
            // 
            lbSplitChapters.Anchor = AnchorStyles.Left;
            lbSplitChapters.AutoSize = true;
            lbSplitChapters.BackColor = Color.Transparent;
            lbSplitChapters.Font = new Font("Microsoft JhengHei UI", 10.5F, FontStyle.Bold);
            lbSplitChapters.ForeColor = Color.FromArgb(24, 20, 22);
            lbSplitChapters.Location = new Point(0, 146);
            lbSplitChapters.Margin = new Padding(0);
            lbSplitChapters.Name = "lbSplitChapters";
            lbSplitChapters.Size = new Size(112, 18);
            lbSplitChapters.TabIndex = 5;
            lbSplitChapters.Text = "按章節分割音軌";
            // 
            // swSplitChapters
            // 
            swSplitChapters.Anchor = AnchorStyles.Left;
            swSplitChapters.BackColor = Color.Transparent;
            swSplitChapters.Location = new Point(146, 141);
            swSplitChapters.Margin = new Padding(0, 4, 0, 4);
            swSplitChapters.Name = "swSplitChapters";
            swSplitChapters.Size = new Size(48, 28);
            swSplitChapters.TabIndex = 6;
            // 
            // lbNormalizeLoudness
            // 
            lbNormalizeLoudness.Anchor = AnchorStyles.Left;
            lbNormalizeLoudness.AutoSize = true;
            lbNormalizeLoudness.BackColor = Color.Transparent;
            lbNormalizeLoudness.Font = new Font("Microsoft JhengHei UI", 10.5F, FontStyle.Bold);
            lbNormalizeLoudness.ForeColor = Color.FromArgb(24, 20, 22);
            lbNormalizeLoudness.Location = new Point(0, 188);
            lbNormalizeLoudness.Margin = new Padding(0);
            lbNormalizeLoudness.Name = "lbNormalizeLoudness";
            lbNormalizeLoudness.Size = new Size(80, 18);
            lbNormalizeLoudness.TabIndex = 7;
            lbNormalizeLoudness.Text = "響度正規化";
            // 
            // swNormalizeLoudness
            // 
            swNormalizeLoudness.Anchor = AnchorStyles.Left;
            swNormalizeLoudness.BackColor = Color.Transparent;
            swNormalizeLoudness.Enabled = false;
            swNormalizeLoudness.Location = new Point(146, 183);
            swNormalizeLoudness.Margin = new Padding(0, 4, 0, 4);
            swNormalizeLoudness.Name = "swNormalizeLoudness";
            swNormalizeLoudness.Size = new Size(48, 28);
            swNormalizeLoudness.TabIndex = 8;
            // 
            // cardAudioHint
            // 
            cardAudioHint.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            cardAudioHint.BackColor = Color.Transparent;
            cardAudioHint.BorderColor = Color.FromArgb(255, 194, 206);
            cardAudioHint.CardBackColor = Color.FromArgb(255, 238, 241);
            tlpAudioTab.SetColumnSpan(cardAudioHint, 2);
            cardAudioHint.Controls.Add(tlpAudioHint);
            cardAudioHint.CornerRadius = 12;
            cardAudioHint.Location = new Point(0, 256);
            cardAudioHint.Margin = new Padding(0, 6, 0, 0);
            cardAudioHint.Name = "cardAudioHint";
            cardAudioHint.Padding = new Padding(12, 8, 12, 8);
            cardAudioHint.Size = new Size(443, 42);
            cardAudioHint.TabIndex = 9;
            // 
            // tlpAudioHint
            // 
            tlpAudioHint.BackColor = Color.Transparent;
            tlpAudioHint.ColumnCount = 2;
            tlpAudioHint.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpAudioHint.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpAudioHint.Controls.Add(badgeAudioHint, 0, 0);
            tlpAudioHint.Controls.Add(lbAudioHint, 1, 0);
            tlpAudioHint.Dock = DockStyle.Fill;
            tlpAudioHint.Location = new Point(12, 8);
            tlpAudioHint.Margin = new Padding(0);
            tlpAudioHint.Name = "tlpAudioHint";
            tlpAudioHint.RowCount = 1;
            tlpAudioHint.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpAudioHint.Size = new Size(419, 26);
            tlpAudioHint.TabIndex = 0;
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
            // lbAudioHint
            // 
            lbAudioHint.BackColor = Color.Transparent;
            lbAudioHint.Dock = DockStyle.Fill;
            lbAudioHint.Font = new Font("Microsoft JhengHei UI", 8.5F);
            lbAudioHint.ForeColor = Color.FromArgb(108, 97, 102);
            lbAudioHint.Location = new Point(34, 0);
            lbAudioHint.Margin = new Padding(0);
            lbAudioHint.Name = "lbAudioHint";
            lbAudioHint.Size = new Size(385, 26);
            lbAudioHint.TabIndex = 1;
            lbAudioHint.Text = "此分頁僅會下載純音訊檔案（不含影片畫面）";
            lbAudioHint.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cardBottom
            // 
            cardBottom.BackColor = Color.Transparent;
            cardBottom.Controls.Add(tlpBottom);
            cardBottom.Dock = DockStyle.Fill;
            cardBottom.Location = new Point(20, 358);
            cardBottom.Margin = new Padding(0, 16, 0, 0);
            cardBottom.Name = "cardBottom";
            cardBottom.Padding = new Padding(16);
            cardBottom.Size = new Size(1032, 252);
            cardBottom.TabIndex = 1;
            // 
            // tlpBottom
            // 
            tlpBottom.BackColor = Color.Transparent;
            tlpBottom.ColumnCount = 2;
            tlpBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 356F));
            tlpBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpBottom.Controls.Add(picThumbnail, 0, 0);
            tlpBottom.Controls.Add(tlpBottomRight, 1, 0);
            tlpBottom.Dock = DockStyle.Fill;
            tlpBottom.Location = new Point(16, 16);
            tlpBottom.Name = "tlpBottom";
            tlpBottom.RowCount = 1;
            tlpBottom.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBottom.Size = new Size(1000, 220);
            tlpBottom.TabIndex = 0;
            // 
            // picThumbnail
            // 
            picThumbnail.BackColor = Color.White;
            picThumbnail.Dock = DockStyle.Fill;
            picThumbnail.Location = new Point(0, 0);
            picThumbnail.Margin = new Padding(0, 0, 18, 0);
            picThumbnail.Name = "picThumbnail";
            picThumbnail.Size = new Size(338, 220);
            picThumbnail.SizeMode = PictureBoxSizeMode.Zoom;
            picThumbnail.TabIndex = 0;
            picThumbnail.TabStop = false;
            // 
            // tlpBottomRight
            // 
            tlpBottomRight.BackColor = Color.Transparent;
            tlpBottomRight.ColumnCount = 1;
            tlpBottomRight.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpBottomRight.Controls.Add(lbVideoTitle, 0, 0);
            tlpBottomRight.Controls.Add(progDownload, 0, 1);
            tlpBottomRight.Controls.Add(tlpStatsAndActions, 0, 2);
            tlpBottomRight.Dock = DockStyle.Fill;
            tlpBottomRight.Location = new Point(356, 0);
            tlpBottomRight.Margin = new Padding(0);
            tlpBottomRight.Name = "tlpBottomRight";
            tlpBottomRight.RowCount = 3;
            tlpBottomRight.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBottomRight.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpBottomRight.RowStyles.Add(new RowStyle(SizeType.Absolute, 120F));
            tlpBottomRight.Size = new Size(638, 214);
            tlpBottomRight.TabIndex = 1;
            // 
            // lbVideoTitle
            // 
            lbVideoTitle.AutoEllipsis = true;
            lbVideoTitle.Cursor = Cursors.Hand;
            lbVideoTitle.Dock = DockStyle.Fill;
            lbVideoTitle.Font = new Font("Microsoft JhengHei UI", 11.5F, FontStyle.Bold);
            lbVideoTitle.ForeColor = Color.FromArgb(24, 20, 22);
            lbVideoTitle.Location = new Point(0, 0);
            lbVideoTitle.Margin = new Padding(0);
            lbVideoTitle.Name = "lbVideoTitle";
            lbVideoTitle.Size = new Size(632, 68);
            lbVideoTitle.TabIndex = 0;
            lbVideoTitle.Text = "準備就緒 — 請貼上網址開始下載";
            lbVideoTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // progDownload
            // 
            progDownload.BackColor = Color.White;
            progDownload.Dock = DockStyle.Fill;
            progDownload.Location = new Point(0, 74);
            progDownload.Margin = new Padding(0, 6, 0, 10);
            progDownload.Name = "progDownload";
            progDownload.Size = new Size(638, 10);
            progDownload.TabIndex = 1;
            // 
            // tlpStatsAndActions
            // 
            tlpStatsAndActions.ColumnCount = 2;
            tlpStatsAndActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpStatsAndActions.ColumnStyles.Add(new ColumnStyle());
            tlpStatsAndActions.Controls.Add(tlpStats, 0, 0);
            tlpStatsAndActions.Controls.Add(flpActions, 1, 0);
            tlpStatsAndActions.Dock = DockStyle.Fill;
            tlpStatsAndActions.Location = new Point(0, 94);
            tlpStatsAndActions.Margin = new Padding(0);
            tlpStatsAndActions.Name = "tlpStatsAndActions";
            tlpStatsAndActions.RowCount = 1;
            tlpStatsAndActions.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpStatsAndActions.Size = new Size(638, 120);
            tlpStatsAndActions.TabIndex = 2;
            // 
            // tlpStats
            // 
            tlpStats.ColumnCount = 2;
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpStats.Controls.Add(statSize, 0, 0);
            tlpStats.Controls.Add(statSpeed, 1, 0);
            tlpStats.Controls.Add(statProgress, 0, 1);
            tlpStats.Controls.Add(statEta, 1, 1);
            tlpStats.Dock = DockStyle.Fill;
            tlpStats.Location = new Point(0, 0);
            tlpStats.Margin = new Padding(0, 0, 14, 0);
            tlpStats.Name = "tlpStats";
            tlpStats.RowCount = 2;
            tlpStats.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpStats.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpStats.Size = new Size(366, 120);
            tlpStats.TabIndex = 0;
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
            // flpActions
            // 
            flpActions.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            flpActions.AutoSize = true;
            flpActions.Controls.Add(btnAbort);
            flpActions.Controls.Add(btnDownload);
            flpActions.Location = new Point(380, 73);
            flpActions.Margin = new Padding(0, 0, 0, 3);
            flpActions.Name = "flpActions";
            flpActions.Size = new Size(258, 44);
            flpActions.TabIndex = 1;
            flpActions.WrapContents = false;
            // 
            // btnAbort
            // 
            btnAbort.BackColor = Color.Transparent;
            btnAbort.ButtonStyle = YTDLPGUI.Controls.M3ButtonStyle.Outlined;
            btnAbort.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            btnAbort.Icon = Properties.Resources.stop;
            btnAbort.Location = new Point(0, 0);
            btnAbort.Margin = new Padding(0, 0, 8, 0);
            btnAbort.Name = "btnAbort";
            btnAbort.Size = new Size(108, 44);
            btnAbort.TabIndex = 0;
            btnAbort.Text = "ABORT";
            btnAbort.Click += btnAbort_Click;
            // 
            // btnDownload
            // 
            btnDownload.BackColor = Color.Transparent;
            btnDownload.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            btnDownload.Icon = Properties.Resources.download;
            btnDownload.Location = new Point(116, 0);
            btnDownload.Margin = new Padding(0);
            btnDownload.Name = "btnDownload";
            btnDownload.Size = new Size(142, 44);
            btnDownload.TabIndex = 1;
            btnDownload.Text = "DOWNLOAD";
            btnDownload.Click += btnDownload_Click;
            // 
            // fmGUI
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(236, 229, 232);
            ClientSize = new Size(1080, 700);
            ControlBox = false;
            Controls.Add(tlpShell);
            Font = new Font("Microsoft JhengHei UI", 9.5F);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimumSize = new Size(1000, 650);
            Name = "fmGUI";
            Padding = new Padding(1);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "yt-dlp GUI";
            Load += fmGUI_Load;
            tlpShell.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            tlpHeader.ResumeLayout(false);
            tlpHeader.PerformLayout();
            flpBrand.ResumeLayout(false);
            flpBrand.PerformLayout();
            cardAppIcon.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picAppIcon).EndInit();
            flpHeaderActions.ResumeLayout(false);
            tlpContent.ResumeLayout(false);
            tlpTopRow.ResumeLayout(false);
            tlpLeftCol.ResumeLayout(false);
            cardUrl.ResumeLayout(false);
            tlpUrlCard.ResumeLayout(false);
            tlpUrlHeader.ResumeLayout(false);
            tlpUrlHeader.PerformLayout();
            boxUrl.ResumeLayout(false);
            boxUrl.PerformLayout();
            cardPath.ResumeLayout(false);
            tlpPathCard.ResumeLayout(false);
            tlpPathCard.PerformLayout();
            tlpPathRow.ResumeLayout(false);
            boxDownloadPath.ResumeLayout(false);
            boxDownloadPath.PerformLayout();
            cardOptions.ResumeLayout(false);
            tlpVideoTab.ResumeLayout(false);
            tlpFormatCards.ResumeLayout(false);
            tlpCodec.ResumeLayout(false);
            tlpCodec.PerformLayout();
            tlpAudioTab.ResumeLayout(false);
            tlpAudioTab.PerformLayout();
            cardAudioHint.ResumeLayout(false);
            tlpAudioHint.ResumeLayout(false);
            cardBottom.ResumeLayout(false);
            tlpBottom.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picThumbnail).EndInit();
            tlpBottomRight.ResumeLayout(false);
            tlpStatsAndActions.ResumeLayout(false);
            tlpStatsAndActions.PerformLayout();
            tlpStats.ResumeLayout(false);
            flpActions.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpShell;
        private Panel pnlHeader;
        private TableLayoutPanel tlpHeader;
        private FlowLayoutPanel flpBrand;
        private YTDLPGUI.Controls.M3Card cardAppIcon;
        private PictureBox picAppIcon;
        private Label lbAppTitle;
        private YTDLPGUI.Controls.M3SegmentedTabs tabsMode;
        private FlowLayoutPanel flpHeaderActions;
        private YTDLPGUI.Controls.M3Button btnUpdate;
        private YTDLPGUI.Controls.M3Button btnConsole;
        private YTDLPGUI.Controls.M3WindowButton btnMinimize;
        private YTDLPGUI.Controls.M3WindowButton btnClose;
        private TableLayoutPanel tlpContent;
        private TableLayoutPanel tlpTopRow;
        private TableLayoutPanel tlpLeftCol;
        private YTDLPGUI.Controls.M3Card cardUrl;
        private TableLayoutPanel tlpUrlCard;
        private TableLayoutPanel tlpUrlHeader;
        private Label lbUrl;
        private YTDLPGUI.Controls.M3Card boxUrl;
        private TextBox tbUrl;
        private YTDLPGUI.Controls.M3Card cardPath;
        private TableLayoutPanel tlpPathCard;
        private Label lbDownloadPath;
        private TableLayoutPanel tlpPathRow;
        private YTDLPGUI.Controls.M3Card boxDownloadPath;
        private TextBox tbDownloadPath;
        private YTDLPGUI.Controls.M3Button btnOpenFolder;
        private YTDLPGUI.Controls.M3Button btnChangeFolder;
        private YTDLPGUI.Controls.M3Card cardOptions;
        private TableLayoutPanel tlpVideoTab;
        private YTDLPGUI.Controls.M3SectionHeader secVideo;
        private TableLayoutPanel tlpFormatCards;
        private YTDLPGUI.Controls.M3OptionCard optDefault;
        private YTDLPGUI.Controls.M3OptionCard optCustom;
        private TableLayoutPanel tlpCodec;
        private Label lbMaxRes;
        private YTDLPGUI.Controls.M3ComboBox cbMaxRes;
        private Label lbVideoCodec;
        private YTDLPGUI.Controls.M3ComboBox cbVideoCodec;
        private Label lbAudioCodec;
        private YTDLPGUI.Controls.M3ComboBox cbAudioCodec;
        private Label lbUseMkv;
        private YTDLPGUI.Controls.M3ToggleSwitch swUseMkv;
        private TableLayoutPanel tlpAudioTab;
        private YTDLPGUI.Controls.M3SectionHeader secAudio;
        private Label lbAudioFormat;
        private YTDLPGUI.Controls.M3ComboBox cbAudioFormat;
        private Label lbAudioBitrate;
        private YTDLPGUI.Controls.M3ComboBox cbAudioBitrate;
        private Label lbSplitChapters;
        private YTDLPGUI.Controls.M3ToggleSwitch swSplitChapters;
        private Label lbNormalizeLoudness;
        private YTDLPGUI.Controls.M3ToggleSwitch swNormalizeLoudness;
        private YTDLPGUI.Controls.M3Card cardAudioHint;
        private TableLayoutPanel tlpAudioHint;
        private YTDLPGUI.Controls.M3IconBadge badgeAudioHint;
        private Label lbAudioHint;
        private YTDLPGUI.Controls.M3Card cardBottom;
        private TableLayoutPanel tlpBottom;
        private YTDLPGUI.Controls.M3RoundedPictureBox picThumbnail;
        private TableLayoutPanel tlpBottomRight;
        private Label lbVideoTitle;
        private YTDLPGUI.Controls.M3LinearProgressBar progDownload;
        private TableLayoutPanel tlpStatsAndActions;
        private TableLayoutPanel tlpStats;
        private YTDLPGUI.Controls.M3StatCard statSize;
        private YTDLPGUI.Controls.M3StatCard statSpeed;
        private YTDLPGUI.Controls.M3StatCard statProgress;
        private YTDLPGUI.Controls.M3StatCard statEta;
        private FlowLayoutPanel flpActions;
        private YTDLPGUI.Controls.M3Button btnAbort;
        private YTDLPGUI.Controls.M3Button btnDownload;
    }
}
