namespace YTDLPGUI
{
    partial class fmOptions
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
            scrollPanel = new Panel();
            optionsGrid = new TableLayoutPanel();
            secDownload = new YTDLPGUI.Controls.M3SectionHeader();
            lblCookies = new Label();
            sw_Cookies = new YTDLPGUI.Controls.M3ToggleSwitch();
            lblYtMusicHq = new Label();
            sw_YtMusicHq = new YTDLPGUI.Controls.M3ToggleSwitch();
            lblLimitRate = new Label();
            combo_LimitRate = new YTDLPGUI.Controls.M3ComboBox();
            lblFragments = new Label();
            combo_Fragments = new YTDLPGUI.Controls.M3ComboBox();
            secOutputTemplate = new YTDLPGUI.Controls.M3SectionHeader();
            flowOutputPresets = new FlowLayoutPanel();
            btnTplDefault = new YTDLPGUI.Controls.M3Button();
            btnTplArchive = new YTDLPGUI.Controls.M3Button();
            btnTplPlaylist = new YTDLPGUI.Controls.M3Button();
            btnTplAlbum = new YTDLPGUI.Controls.M3Button();
            btnTplSingle = new YTDLPGUI.Controls.M3Button();
            boxOutputTemplate = new YTDLPGUI.Controls.M3Card();
            tb_OutputTemplate = new TextBox();
            secPlaylist = new YTDLPGUI.Controls.M3SectionHeader();
            lblPlayList = new Label();
            sw_PlayList = new YTDLPGUI.Controls.M3ToggleSwitch();
            lblPlaylistItems = new Label();
            boxPlaylistItems = new YTDLPGUI.Controls.M3Card();
            tb_PlaylistItems = new TextBox();
            lblLive = new Label();
            sw_LiveFromStart = new YTDLPGUI.Controls.M3ToggleSwitch();
            secSubtitle = new YTDLPGUI.Controls.M3SectionHeader();
            lblWriteSubs = new Label();
            sw_WriteSubs = new YTDLPGUI.Controls.M3ToggleSwitch();
            lblEmbedSubs = new Label();
            sw_EmbedSubs = new YTDLPGUI.Controls.M3ToggleSwitch();
            lblSubFormat = new Label();
            combo_SubFormat = new YTDLPGUI.Controls.M3ComboBox();
            lblSubLangs = new Label();
            boxSubLangs = new YTDLPGUI.Controls.M3Card();
            tb_SubLangs = new TextBox();
            secPostProcess = new YTDLPGUI.Controls.M3SectionHeader();
            lblEmbedMetadata = new Label();
            sw_EmbedMetadata = new YTDLPGUI.Controls.M3ToggleSwitch();
            lblEmbedThumbnail = new Label();
            sw_EmbedThumbnail = new YTDLPGUI.Controls.M3ToggleSwitch();
            lblWriteThumbnail = new Label();
            sw_WriteThumbnail = new YTDLPGUI.Controls.M3ToggleSwitch();
            lblEmbedChapters = new Label();
            sw_EmbedChapters = new YTDLPGUI.Controls.M3ToggleSwitch();
            footerGrid = new TableLayoutPanel();
            leftFooterFlow = new FlowLayoutPanel();
            btnOpenConf = new YTDLPGUI.Controls.M3Button();
            lblSaveStatus = new Label();
            btnReset = new YTDLPGUI.Controls.M3Button();
            shellLayout.SuspendLayout();
            headerPanel.SuspendLayout();
            headerGrid.SuspendLayout();
            bodyCard.SuspendLayout();
            scrollPanel.SuspendLayout();
            optionsGrid.SuspendLayout();
            flowOutputPresets.SuspendLayout();
            boxOutputTemplate.SuspendLayout();
            boxPlaylistItems.SuspendLayout();
            boxSubLangs.SuspendLayout();
            footerGrid.SuspendLayout();
            leftFooterFlow.SuspendLayout();
            SuspendLayout();
            // 
            // shellLayout
            // 
            shellLayout.BackColor = Color.FromArgb(250, 248, 249);
            shellLayout.ColumnCount = 1;
            shellLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            shellLayout.Controls.Add(headerPanel, 0, 0);
            shellLayout.Controls.Add(bodyCard, 0, 1);
            shellLayout.Controls.Add(footerGrid, 0, 2);
            shellLayout.Dock = DockStyle.Fill;
            shellLayout.Location = new Point(1, 1);
            shellLayout.Margin = new Padding(0);
            shellLayout.Name = "shellLayout";
            shellLayout.RowCount = 3;
            shellLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            shellLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            shellLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            shellLayout.Size = new Size(658, 558);
            shellLayout.TabIndex = 0;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.White;
            headerPanel.Controls.Add(headerGrid);
            headerPanel.Dock = DockStyle.Fill;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Margin = new Padding(0);
            headerPanel.Name = "headerPanel";
            headerPanel.Padding = new Padding(18, 0, 12, 1);
            headerPanel.Size = new Size(658, 56);
            headerPanel.TabIndex = 0;
            headerPanel.Paint += headerPanel_Paint;
            // 
            // headerGrid
            // 
            headerGrid.BackColor = Color.Transparent;
            headerGrid.ColumnCount = 3;
            headerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 38F));
            headerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            headerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            headerGrid.Controls.Add(iconBadge, 0, 0);
            headerGrid.Controls.Add(lblTitle, 1, 0);
            headerGrid.Controls.Add(btnClose, 2, 0);
            headerGrid.Dock = DockStyle.Fill;
            headerGrid.Location = new Point(18, 0);
            headerGrid.Name = "headerGrid";
            headerGrid.RowCount = 1;
            headerGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            headerGrid.Size = new Size(628, 55);
            headerGrid.TabIndex = 0;
            // 
            // iconBadge
            // 
            iconBadge.Anchor = AnchorStyles.Left;
            iconBadge.BackColor = Color.Transparent;
            iconBadge.Font = new Font("Microsoft JhengHei UI", 11F, FontStyle.Bold);
            iconBadge.Glyph = "⚙";
            iconBadge.Location = new Point(0, 12);
            iconBadge.Margin = new Padding(0);
            iconBadge.Name = "iconBadge";
            iconBadge.Size = new Size(30, 30);
            iconBadge.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Left;
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(24, 20, 22);
            lblTitle.Location = new Point(41, 17);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(123, 20);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "yt-dlp 進階設定";
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Right;
            btnClose.BackColor = Color.Transparent;
            btnClose.Location = new Point(594, 10);
            btnClose.Margin = new Padding(0);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(34, 34);
            btnClose.TabIndex = 2;
            btnClose.Click += btnClose_Click;
            // 
            // bodyCard
            // 
            bodyCard.BackColor = Color.Transparent;
            bodyCard.Controls.Add(scrollPanel);
            bodyCard.CornerRadius = 18;
            bodyCard.Dock = DockStyle.Fill;
            bodyCard.Location = new Point(18, 70);
            bodyCard.Margin = new Padding(18, 14, 18, 6);
            bodyCard.Name = "bodyCard";
            bodyCard.Padding = new Padding(14, 12, 10, 12);
            bodyCard.Size = new Size(622, 420);
            bodyCard.TabIndex = 1;
            // 
            // scrollPanel
            // 
            scrollPanel.AutoScroll = true;
            scrollPanel.BackColor = Color.White;
            scrollPanel.Controls.Add(optionsGrid);
            scrollPanel.Dock = DockStyle.Fill;
            scrollPanel.Location = new Point(14, 12);
            scrollPanel.Name = "scrollPanel";
            scrollPanel.Size = new Size(598, 396);
            scrollPanel.TabIndex = 0;
            // 
            // optionsGrid
            // 
            optionsGrid.AutoSize = true;
            optionsGrid.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            optionsGrid.BackColor = Color.White;
            optionsGrid.ColumnCount = 2;
            optionsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            optionsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 230F));
            optionsGrid.Controls.Add(secDownload, 0, 0);
            optionsGrid.Controls.Add(lblCookies, 0, 1);
            optionsGrid.Controls.Add(sw_Cookies, 1, 1);
            optionsGrid.Controls.Add(lblYtMusicHq, 0, 2);
            optionsGrid.Controls.Add(sw_YtMusicHq, 1, 2);
            optionsGrid.Controls.Add(lblLimitRate, 0, 3);
            optionsGrid.Controls.Add(combo_LimitRate, 1, 3);
            optionsGrid.Controls.Add(lblFragments, 0, 4);
            optionsGrid.Controls.Add(combo_Fragments, 1, 4);
            optionsGrid.Controls.Add(secOutputTemplate, 0, 5);
            optionsGrid.Controls.Add(flowOutputPresets, 0, 6);
            optionsGrid.Controls.Add(boxOutputTemplate, 0, 7);
            optionsGrid.Controls.Add(secPlaylist, 0, 8);
            optionsGrid.Controls.Add(lblPlayList, 0, 9);
            optionsGrid.Controls.Add(sw_PlayList, 1, 9);
            optionsGrid.Controls.Add(lblPlaylistItems, 0, 10);
            optionsGrid.Controls.Add(boxPlaylistItems, 1, 10);
            optionsGrid.Controls.Add(lblLive, 0, 11);
            optionsGrid.Controls.Add(sw_LiveFromStart, 1, 11);
            optionsGrid.Controls.Add(secSubtitle, 0, 12);
            optionsGrid.Controls.Add(lblWriteSubs, 0, 13);
            optionsGrid.Controls.Add(sw_WriteSubs, 1, 13);
            optionsGrid.Controls.Add(lblEmbedSubs, 0, 14);
            optionsGrid.Controls.Add(sw_EmbedSubs, 1, 14);
            optionsGrid.Controls.Add(lblSubFormat, 0, 15);
            optionsGrid.Controls.Add(combo_SubFormat, 1, 15);
            optionsGrid.Controls.Add(lblSubLangs, 0, 16);
            optionsGrid.Controls.Add(boxSubLangs, 1, 16);
            optionsGrid.Controls.Add(secPostProcess, 0, 17);
            optionsGrid.Controls.Add(lblWriteThumbnail, 0, 18);
            optionsGrid.Controls.Add(sw_WriteThumbnail, 1, 18);
            optionsGrid.Controls.Add(lblEmbedMetadata, 0, 19);
            optionsGrid.Controls.Add(sw_EmbedMetadata, 1, 19);
            optionsGrid.Controls.Add(lblEmbedThumbnail, 0, 20);
            optionsGrid.Controls.Add(sw_EmbedThumbnail, 1, 20);
            optionsGrid.Controls.Add(lblEmbedChapters, 0, 21);
            optionsGrid.Controls.Add(sw_EmbedChapters, 1, 21);
            optionsGrid.Dock = DockStyle.Top;
            optionsGrid.Location = new Point(0, 0);
            optionsGrid.Name = "optionsGrid";
            optionsGrid.Padding = new Padding(8, 6, 16, 20);
            optionsGrid.RowCount = 22;
            optionsGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            optionsGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            optionsGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            optionsGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            optionsGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            optionsGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
            optionsGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            optionsGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            optionsGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
            optionsGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            optionsGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            optionsGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            optionsGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
            optionsGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            optionsGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            optionsGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            optionsGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            optionsGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
            optionsGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            optionsGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            optionsGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            optionsGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            optionsGrid.Size = new Size(581, 1110);
            optionsGrid.TabIndex = 0;
            // 
            // secDownload
            // 
            secDownload.BackColor = Color.Transparent;
            optionsGrid.SetColumnSpan(secDownload, 2);
            secDownload.Dock = DockStyle.Fill;
            secDownload.Font = new Font("Microsoft JhengHei UI", 12.5F, FontStyle.Bold);
            secDownload.Location = new Point(8, 12);
            secDownload.Margin = new Padding(0, 6, 0, 10);
            secDownload.Name = "secDownload";
            secDownload.Size = new Size(557, 34);
            secDownload.TabIndex = 0;
            secDownload.Text = "下載與效能設定";
            // 
            // lblCookies
            // 
            lblCookies.Anchor = AnchorStyles.Left;
            lblCookies.AutoSize = true;
            lblCookies.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lblCookies.ForeColor = Color.FromArgb(24, 20, 22);
            lblCookies.Location = new Point(8, 55);
            lblCookies.Margin = new Padding(0);
            lblCookies.Name = "lblCookies";
            lblCookies.Size = new Size(113, 18);
            lblCookies.TabIndex = 1;
            lblCookies.Text = "使用 cookies.txt";
            // 
            // sw_Cookies
            // 
            sw_Cookies.Anchor = AnchorStyles.Right;
            sw_Cookies.BackColor = Color.Transparent;
            sw_Cookies.Location = new Point(514, 50);
            sw_Cookies.MinimumSize = new Size(48, 28);
            sw_Cookies.Name = "sw_Cookies";
            sw_Cookies.Size = new Size(48, 28);
            sw_Cookies.TabIndex = 2;
            // 
            // lblYtMusicHq
            // 
            lblYtMusicHq.Anchor = AnchorStyles.Left;
            lblYtMusicHq.AutoSize = true;
            lblYtMusicHq.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            lblYtMusicHq.ForeColor = Color.FromArgb(108, 97, 102);
            lblYtMusicHq.Location = new Point(24, 99);
            lblYtMusicHq.Margin = new Padding(16, 0, 0, 0);
            lblYtMusicHq.Name = "lblYtMusicHq";
            lblYtMusicHq.Size = new Size(156, 17);
            lblYtMusicHq.TabIndex = 3;
            lblYtMusicHq.Text = "Premium / Music 高音質";
            // 
            // sw_YtMusicHq
            // 
            sw_YtMusicHq.Anchor = AnchorStyles.Right;
            sw_YtMusicHq.BackColor = Color.Transparent;
            sw_YtMusicHq.Location = new Point(514, 94);
            sw_YtMusicHq.MinimumSize = new Size(48, 28);
            sw_YtMusicHq.Name = "sw_YtMusicHq";
            sw_YtMusicHq.Size = new Size(48, 28);
            sw_YtMusicHq.TabIndex = 4;
            // 
            // lblLimitRate
            // 
            lblLimitRate.Anchor = AnchorStyles.Left;
            lblLimitRate.AutoSize = true;
            lblLimitRate.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lblLimitRate.ForeColor = Color.FromArgb(24, 20, 22);
            lblLimitRate.Location = new Point(8, 145);
            lblLimitRate.Margin = new Padding(0);
            lblLimitRate.Name = "lblLimitRate";
            lblLimitRate.Size = new Size(92, 18);
            lblLimitRate.TabIndex = 5;
            lblLimitRate.Text = "下載速率限制";
            // 
            // combo_LimitRate
            // 
            combo_LimitRate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            combo_LimitRate.BackColor = Color.Transparent;
            combo_LimitRate.ComboItems = new string[]
    {
    "無限制",
    "2M",
    "5M",
    "10M",
    "20M",
    "50M"
    };
            combo_LimitRate.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            combo_LimitRate.Location = new Point(335, 135);
            combo_LimitRate.Margin = new Padding(0, 4, 0, 4);
            combo_LimitRate.MinimumSize = new Size(100, 36);
            combo_LimitRate.Name = "combo_LimitRate";
            combo_LimitRate.SelectedIndex = 0;
            combo_LimitRate.Size = new Size(230, 38);
            combo_LimitRate.TabIndex = 6;
            combo_LimitRate.Text = "無限制";
            // 
            // lblFragments
            // 
            lblFragments.Anchor = AnchorStyles.Left;
            lblFragments.AutoSize = true;
            lblFragments.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lblFragments.ForeColor = Color.FromArgb(24, 20, 22);
            lblFragments.Location = new Point(8, 193);
            lblFragments.Margin = new Padding(0);
            lblFragments.Name = "lblFragments";
            lblFragments.Size = new Size(106, 18);
            lblFragments.TabIndex = 7;
            lblFragments.Text = "下載併發分片數";
            // 
            // combo_Fragments
            // 
            combo_Fragments.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            combo_Fragments.BackColor = Color.Transparent;
            combo_Fragments.ComboItems = new string[]
    {
    "1",
    "2",
    "3",
    "5"
    };
            combo_Fragments.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            combo_Fragments.Location = new Point(335, 183);
            combo_Fragments.Margin = new Padding(0, 4, 0, 4);
            combo_Fragments.MinimumSize = new Size(100, 36);
            combo_Fragments.Name = "combo_Fragments";
            combo_Fragments.SelectedIndex = 0;
            combo_Fragments.Size = new Size(230, 38);
            combo_Fragments.TabIndex = 8;
            combo_Fragments.Text = "1";
            // 
            // secOutputTemplate
            // 
            secOutputTemplate.BackColor = Color.Transparent;
            optionsGrid.SetColumnSpan(secOutputTemplate, 2);
            secOutputTemplate.Dock = DockStyle.Fill;
            secOutputTemplate.Font = new Font("Microsoft JhengHei UI", 12.5F, FontStyle.Bold);
            secOutputTemplate.Location = new Point(8, 256);
            secOutputTemplate.Margin = new Padding(0, 22, 0, 10);
            secOutputTemplate.Name = "secOutputTemplate";
            secOutputTemplate.Size = new Size(557, 34);
            secOutputTemplate.TabIndex = 8;
            secOutputTemplate.Text = "輸出檔名模版";
            // 
            // flowOutputPresets
            // 
            flowOutputPresets.AutoSize = true;
            flowOutputPresets.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowOutputPresets.BackColor = Color.Transparent;
            optionsGrid.SetColumnSpan(flowOutputPresets, 2);
            flowOutputPresets.Controls.Add(btnTplDefault);
            flowOutputPresets.Controls.Add(btnTplArchive);
            flowOutputPresets.Controls.Add(btnTplPlaylist);
            flowOutputPresets.Controls.Add(btnTplAlbum);
            flowOutputPresets.Controls.Add(btnTplSingle);
            flowOutputPresets.Dock = DockStyle.Fill;
            flowOutputPresets.Location = new Point(8, 276);
            flowOutputPresets.Margin = new Padding(0, 4, 0, 4);
            flowOutputPresets.Name = "flowOutputPresets";
            flowOutputPresets.Size = new Size(557, 38);
            flowOutputPresets.TabIndex = 8;
            // 
            // btnTplDefault
            // 
            btnTplDefault.BackColor = Color.Transparent;
            btnTplDefault.ButtonStyle = YTDLPGUI.Controls.M3ButtonStyle.NeutralTonal;
            btnTplDefault.Font = new Font("Microsoft JhengHei UI", 9F, FontStyle.Bold);
            btnTplDefault.Location = new Point(0, 2);
            btnTplDefault.Margin = new Padding(0, 2, 8, 2);
            btnTplDefault.Name = "btnTplDefault";
            btnTplDefault.Size = new Size(100, 34);
            btnTplDefault.TabIndex = 0;
            btnTplDefault.Text = "一般下載";
            // 
            // btnTplArchive
            // 
            btnTplArchive.BackColor = Color.Transparent;
            btnTplArchive.ButtonStyle = YTDLPGUI.Controls.M3ButtonStyle.NeutralTonal;
            btnTplArchive.Font = new Font("Microsoft JhengHei UI", 9F, FontStyle.Bold);
            btnTplArchive.Location = new Point(108, 2);
            btnTplArchive.Margin = new Padding(0, 2, 8, 2);
            btnTplArchive.Name = "btnTplArchive";
            btnTplArchive.Size = new Size(100, 34);
            btnTplArchive.TabIndex = 1;
            btnTplArchive.Text = "頻道＋日期";
            // 
            // btnTplPlaylist
            // 
            btnTplPlaylist.BackColor = Color.Transparent;
            btnTplPlaylist.ButtonStyle = YTDLPGUI.Controls.M3ButtonStyle.NeutralTonal;
            btnTplPlaylist.Font = new Font("Microsoft JhengHei UI", 9F, FontStyle.Bold);
            btnTplPlaylist.Location = new Point(216, 2);
            btnTplPlaylist.Margin = new Padding(0, 2, 8, 2);
            btnTplPlaylist.Name = "btnTplPlaylist";
            btnTplPlaylist.Size = new Size(100, 34);
            btnTplPlaylist.TabIndex = 2;
            btnTplPlaylist.Text = "播放清單";
            // 
            // btnTplAlbum
            // 
            btnTplAlbum.BackColor = Color.Transparent;
            btnTplAlbum.ButtonStyle = YTDLPGUI.Controls.M3ButtonStyle.NeutralTonal;
            btnTplAlbum.Font = new Font("Microsoft JhengHei UI", 9F, FontStyle.Bold);
            btnTplAlbum.Location = new Point(324, 2);
            btnTplAlbum.Margin = new Padding(0, 2, 8, 2);
            btnTplAlbum.Name = "btnTplAlbum";
            btnTplAlbum.Size = new Size(100, 34);
            btnTplAlbum.TabIndex = 3;
            btnTplAlbum.Text = "音樂專輯";
            // 
            // btnTplSingle
            // 
            btnTplSingle.BackColor = Color.Transparent;
            btnTplSingle.ButtonStyle = YTDLPGUI.Controls.M3ButtonStyle.NeutralTonal;
            btnTplSingle.Font = new Font("Microsoft JhengHei UI", 9F, FontStyle.Bold);
            btnTplSingle.Location = new Point(432, 2);
            btnTplSingle.Margin = new Padding(0, 2, 0, 2);
            btnTplSingle.Name = "btnTplSingle";
            btnTplSingle.Size = new Size(100, 34);
            btnTplSingle.TabIndex = 4;
            btnTplSingle.Text = "音樂單曲";
            // 
            // boxOutputTemplate
            // 
            boxOutputTemplate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            boxOutputTemplate.BackColor = Color.Transparent;
            boxOutputTemplate.CardBackColor = Color.FromArgb(246, 242, 244);
            optionsGrid.SetColumnSpan(boxOutputTemplate, 2);
            boxOutputTemplate.Controls.Add(tb_OutputTemplate);
            boxOutputTemplate.CornerRadius = 10;
            boxOutputTemplate.Location = new Point(8, 324);
            boxOutputTemplate.Margin = new Padding(0, 5, 0, 5);
            boxOutputTemplate.Name = "boxOutputTemplate";
            boxOutputTemplate.Padding = new Padding(12, 10, 12, 6);
            boxOutputTemplate.Size = new Size(557, 38);
            boxOutputTemplate.TabIndex = 8;
            // 
            // tb_OutputTemplate
            // 
            tb_OutputTemplate.BackColor = Color.FromArgb(246, 242, 244);
            tb_OutputTemplate.BorderStyle = BorderStyle.None;
            tb_OutputTemplate.Dock = DockStyle.Fill;
            tb_OutputTemplate.Font = new Font("Microsoft JhengHei UI", 9.5F);
            tb_OutputTemplate.ForeColor = Color.FromArgb(24, 20, 22);
            tb_OutputTemplate.Location = new Point(12, 8);
            tb_OutputTemplate.Name = "tb_OutputTemplate";
            tb_OutputTemplate.PlaceholderText = "輸出檔名模版，例如 %(title)s.%(ext)s";
            tb_OutputTemplate.Size = new Size(533, 17);
            tb_OutputTemplate.TabIndex = 0;
            // 
            // secPlaylist
            // 
            secPlaylist.BackColor = Color.Transparent;
            optionsGrid.SetColumnSpan(secPlaylist, 2);
            secPlaylist.Dock = DockStyle.Fill;
            secPlaylist.Font = new Font("Microsoft JhengHei UI", 12.5F, FontStyle.Bold);
            secPlaylist.Location = new Point(8, 412);
            secPlaylist.Margin = new Padding(0, 22, 0, 10);
            secPlaylist.Name = "secPlaylist";
            secPlaylist.Size = new Size(557, 34);
            secPlaylist.TabIndex = 9;
            secPlaylist.Text = "播放清單與直播";
            // 
            // lblPlayList
            // 
            lblPlayList.Anchor = AnchorStyles.Left;
            lblPlayList.AutoSize = true;
            lblPlayList.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lblPlayList.ForeColor = Color.FromArgb(24, 20, 22);
            lblPlayList.Location = new Point(8, 285);
            lblPlayList.Margin = new Padding(0);
            lblPlayList.Name = "lblPlayList";
            lblPlayList.Size = new Size(92, 18);
            lblPlayList.TabIndex = 10;
            lblPlayList.Text = "使用播放清單";
            // 
            // sw_PlayList
            // 
            sw_PlayList.Anchor = AnchorStyles.Right;
            sw_PlayList.BackColor = Color.Transparent;
            sw_PlayList.Location = new Point(514, 280);
            sw_PlayList.MinimumSize = new Size(48, 28);
            sw_PlayList.Name = "sw_PlayList";
            sw_PlayList.Size = new Size(48, 28);
            sw_PlayList.TabIndex = 11;
            // 
            // lblPlaylistItems
            // 
            lblPlaylistItems.Anchor = AnchorStyles.Left;
            lblPlaylistItems.AutoSize = true;
            lblPlaylistItems.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            lblPlaylistItems.ForeColor = Color.FromArgb(108, 97, 102);
            lblPlaylistItems.Location = new Point(24, 331);
            lblPlaylistItems.Margin = new Padding(16, 0, 0, 0);
            lblPlaylistItems.Name = "lblPlaylistItems";
            lblPlaylistItems.Size = new Size(112, 17);
            lblPlaylistItems.TabIndex = 12;
            lblPlaylistItems.Text = "播放清單選取範圍";
            // 
            // boxPlaylistItems
            // 
            boxPlaylistItems.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            boxPlaylistItems.BackColor = Color.Transparent;
            boxPlaylistItems.CardBackColor = Color.FromArgb(246, 242, 244);
            boxPlaylistItems.Controls.Add(tb_PlaylistItems);
            boxPlaylistItems.CornerRadius = 10;
            boxPlaylistItems.Location = new Point(335, 322);
            boxPlaylistItems.Margin = new Padding(0, 5, 0, 5);
            boxPlaylistItems.Name = "boxPlaylistItems";
            boxPlaylistItems.Padding = new Padding(10, 9, 10, 7);
            boxPlaylistItems.Size = new Size(230, 36);
            boxPlaylistItems.TabIndex = 13;
            // 
            // tb_PlaylistItems
            // 
            tb_PlaylistItems.BackColor = Color.FromArgb(246, 242, 244);
            tb_PlaylistItems.BorderStyle = BorderStyle.None;
            tb_PlaylistItems.Dock = DockStyle.Fill;
            tb_PlaylistItems.Font = new Font("Microsoft JhengHei UI", 9.5F);
            tb_PlaylistItems.ForeColor = Color.FromArgb(24, 20, 22);
            tb_PlaylistItems.Location = new Point(10, 7);
            tb_PlaylistItems.Name = "tb_PlaylistItems";
            tb_PlaylistItems.PlaceholderText = "例如 1:10 或 1,3,5";
            tb_PlaylistItems.Size = new Size(210, 17);
            tb_PlaylistItems.TabIndex = 0;
            // 
            // lblLive
            // 
            lblLive.Anchor = AnchorStyles.Left;
            lblLive.AutoSize = true;
            lblLive.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lblLive.ForeColor = Color.FromArgb(24, 20, 22);
            lblLive.Location = new Point(8, 377);
            lblLive.Margin = new Padding(0);
            lblLive.Name = "lblLive";
            lblLive.Size = new Size(92, 18);
            lblLive.TabIndex = 14;
            lblLive.Text = "從頭下載直播";
            // 
            // sw_LiveFromStart
            // 
            sw_LiveFromStart.Anchor = AnchorStyles.Right;
            sw_LiveFromStart.BackColor = Color.Transparent;
            sw_LiveFromStart.Location = new Point(514, 372);
            sw_LiveFromStart.MinimumSize = new Size(48, 28);
            sw_LiveFromStart.Name = "sw_LiveFromStart";
            sw_LiveFromStart.Size = new Size(48, 28);
            sw_LiveFromStart.TabIndex = 15;
            // 
            // secSubtitle
            // 
            secSubtitle.BackColor = Color.Transparent;
            optionsGrid.SetColumnSpan(secSubtitle, 2);
            secSubtitle.Dock = DockStyle.Fill;
            secSubtitle.Font = new Font("Microsoft JhengHei UI", 12.5F, FontStyle.Bold);
            secSubtitle.Location = new Point(8, 614);
            secSubtitle.Margin = new Padding(0, 22, 0, 10);
            secSubtitle.Name = "secSubtitle";
            secSubtitle.Size = new Size(557, 34);
            secSubtitle.TabIndex = 16;
            secSubtitle.Text = "字幕設定";
            // 
            // lblWriteSubs
            // 
            lblWriteSubs.Anchor = AnchorStyles.Left;
            lblWriteSubs.AutoSize = true;
            lblWriteSubs.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lblWriteSubs.ForeColor = Color.FromArgb(24, 20, 22);
            lblWriteSubs.Location = new Point(8, 467);
            lblWriteSubs.Margin = new Padding(0);
            lblWriteSubs.Name = "lblWriteSubs";
            lblWriteSubs.Size = new Size(92, 18);
            lblWriteSubs.TabIndex = 17;
            lblWriteSubs.Text = "下載字幕檔案";
            // 
            // sw_WriteSubs
            // 
            sw_WriteSubs.Anchor = AnchorStyles.Right;
            sw_WriteSubs.BackColor = Color.Transparent;
            sw_WriteSubs.Location = new Point(514, 462);
            sw_WriteSubs.MinimumSize = new Size(48, 28);
            sw_WriteSubs.Name = "sw_WriteSubs";
            sw_WriteSubs.Size = new Size(48, 28);
            sw_WriteSubs.TabIndex = 18;
            // 
            // lblEmbedSubs
            // 
            lblEmbedSubs.Anchor = AnchorStyles.Left;
            lblEmbedSubs.AutoSize = true;
            lblEmbedSubs.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lblEmbedSubs.ForeColor = Color.FromArgb(24, 20, 22);
            lblEmbedSubs.Location = new Point(8, 511);
            lblEmbedSubs.Margin = new Padding(0);
            lblEmbedSubs.Name = "lblEmbedSubs";
            lblEmbedSubs.Size = new Size(92, 18);
            lblEmbedSubs.TabIndex = 19;
            lblEmbedSubs.Text = "影片內嵌字幕";
            // 
            // sw_EmbedSubs
            // 
            sw_EmbedSubs.Anchor = AnchorStyles.Right;
            sw_EmbedSubs.BackColor = Color.Transparent;
            sw_EmbedSubs.Location = new Point(514, 506);
            sw_EmbedSubs.MinimumSize = new Size(48, 28);
            sw_EmbedSubs.Name = "sw_EmbedSubs";
            sw_EmbedSubs.Size = new Size(48, 28);
            sw_EmbedSubs.TabIndex = 20;
            // 
            // lblSubFormat
            // 
            lblSubFormat.Anchor = AnchorStyles.Left;
            lblSubFormat.AutoSize = true;
            lblSubFormat.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lblSubFormat.ForeColor = Color.FromArgb(24, 20, 22);
            lblSubFormat.Location = new Point(8, 557);
            lblSubFormat.Margin = new Padding(0);
            lblSubFormat.Name = "lblSubFormat";
            lblSubFormat.Size = new Size(90, 17);
            lblSubFormat.TabIndex = 21;
            lblSubFormat.Text = "字幕轉換格式";
            // 
            // combo_SubFormat
            // 
            combo_SubFormat.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            combo_SubFormat.BackColor = Color.Transparent;
            combo_SubFormat.ComboItems = new string[]
    {
    "none",
    "ass",
    "lrc",
    "srt",
    "vtt"
    };
            combo_SubFormat.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            combo_SubFormat.Location = new Point(335, 547);
            combo_SubFormat.Margin = new Padding(0, 4, 0, 4);
            combo_SubFormat.MinimumSize = new Size(100, 36);
            combo_SubFormat.Name = "combo_SubFormat";
            combo_SubFormat.SelectedIndex = 0;
            combo_SubFormat.Size = new Size(230, 38);
            combo_SubFormat.TabIndex = 22;
            combo_SubFormat.Text = "none";
            // 
            // lblSubLangs
            // 
            lblSubLangs.Anchor = AnchorStyles.Left;
            lblSubLangs.AutoSize = true;
            lblSubLangs.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lblSubLangs.ForeColor = Color.FromArgb(24, 20, 22);
            lblSubLangs.Location = new Point(8, 605);
            lblSubLangs.Margin = new Padding(0);
            lblSubLangs.Name = "lblSubLangs";
            lblSubLangs.Size = new Size(60, 17);
            lblSubLangs.TabIndex = 23;
            lblSubLangs.Text = "字幕語言";
            // 
            // boxSubLangs
            // 
            boxSubLangs.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            boxSubLangs.BackColor = Color.Transparent;
            boxSubLangs.CardBackColor = Color.FromArgb(246, 242, 244);
            boxSubLangs.Controls.Add(tb_SubLangs);
            boxSubLangs.CornerRadius = 10;
            boxSubLangs.Location = new Point(335, 596);
            boxSubLangs.Margin = new Padding(0, 5, 0, 5);
            boxSubLangs.Name = "boxSubLangs";
            boxSubLangs.Padding = new Padding(10, 9, 10, 7);
            boxSubLangs.Size = new Size(230, 36);
            boxSubLangs.TabIndex = 24;
            // 
            // tb_SubLangs
            // 
            tb_SubLangs.BackColor = Color.FromArgb(246, 242, 244);
            tb_SubLangs.BorderStyle = BorderStyle.None;
            tb_SubLangs.Dock = DockStyle.Fill;
            tb_SubLangs.Font = new Font("Microsoft JhengHei UI", 9.5F);
            tb_SubLangs.ForeColor = Color.FromArgb(24, 20, 22);
            tb_SubLangs.Location = new Point(10, 7);
            tb_SubLangs.Name = "tb_SubLangs";
            tb_SubLangs.PlaceholderText = "en,ja,zh-Hant,-live_chat";
            tb_SubLangs.Size = new Size(210, 17);
            tb_SubLangs.TabIndex = 0;
            // 
            // secPostProcess
            // 
            secPostProcess.BackColor = Color.Transparent;
            optionsGrid.SetColumnSpan(secPostProcess, 2);
            secPostProcess.Dock = DockStyle.Fill;
            secPostProcess.Font = new Font("Microsoft JhengHei UI", 12.5F, FontStyle.Bold);
            secPostProcess.Location = new Point(8, 864);
            secPostProcess.Margin = new Padding(0, 22, 0, 10);
            secPostProcess.Name = "secPostProcess";
            secPostProcess.Size = new Size(557, 34);
            secPostProcess.TabIndex = 25;
            secPostProcess.Text = "縮圖與中繼資料";
            // 
            // lblEmbedMetadata
            // 
            lblEmbedMetadata.Anchor = AnchorStyles.Left;
            lblEmbedMetadata.AutoSize = true;
            lblEmbedMetadata.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lblEmbedMetadata.ForeColor = Color.FromArgb(24, 20, 22);
            lblEmbedMetadata.Location = new Point(8, 697);
            lblEmbedMetadata.Margin = new Padding(0);
            lblEmbedMetadata.Name = "lblEmbedMetadata";
            lblEmbedMetadata.Size = new Size(92, 18);
            lblEmbedMetadata.TabIndex = 26;
            lblEmbedMetadata.Text = "內嵌中繼資料";
            // 
            // sw_EmbedMetadata
            // 
            sw_EmbedMetadata.Anchor = AnchorStyles.Right;
            sw_EmbedMetadata.BackColor = Color.Transparent;
            sw_EmbedMetadata.Checked = true;
            sw_EmbedMetadata.Location = new Point(514, 692);
            sw_EmbedMetadata.MinimumSize = new Size(48, 28);
            sw_EmbedMetadata.Name = "sw_EmbedMetadata";
            sw_EmbedMetadata.Size = new Size(48, 28);
            sw_EmbedMetadata.TabIndex = 27;
            // 
            // lblEmbedThumbnail
            // 
            lblEmbedThumbnail.Anchor = AnchorStyles.Left;
            lblEmbedThumbnail.AutoSize = true;
            lblEmbedThumbnail.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lblEmbedThumbnail.ForeColor = Color.FromArgb(24, 20, 22);
            lblEmbedThumbnail.Location = new Point(8, 741);
            lblEmbedThumbnail.Margin = new Padding(0);
            lblEmbedThumbnail.Name = "lblEmbedThumbnail";
            lblEmbedThumbnail.Size = new Size(92, 18);
            lblEmbedThumbnail.TabIndex = 28;
            lblEmbedThumbnail.Text = "內嵌縮圖封面";
            // 
            // sw_EmbedThumbnail
            // 
            sw_EmbedThumbnail.Anchor = AnchorStyles.Right;
            sw_EmbedThumbnail.BackColor = Color.Transparent;
            sw_EmbedThumbnail.Checked = true;
            sw_EmbedThumbnail.Location = new Point(514, 736);
            sw_EmbedThumbnail.MinimumSize = new Size(48, 28);
            sw_EmbedThumbnail.Name = "sw_EmbedThumbnail";
            sw_EmbedThumbnail.Size = new Size(48, 28);
            sw_EmbedThumbnail.TabIndex = 29;
            // 
            // lblWriteThumbnail
            // 
            lblWriteThumbnail.Anchor = AnchorStyles.Left;
            lblWriteThumbnail.AutoSize = true;
            lblWriteThumbnail.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lblWriteThumbnail.ForeColor = Color.FromArgb(24, 20, 22);
            lblWriteThumbnail.Location = new Point(8, 785);
            lblWriteThumbnail.Margin = new Padding(0);
            lblWriteThumbnail.Name = "lblWriteThumbnail";
            lblWriteThumbnail.Size = new Size(92, 18);
            lblWriteThumbnail.TabIndex = 30;
            lblWriteThumbnail.Text = "下載縮圖檔案";
            // 
            // sw_WriteThumbnail
            // 
            sw_WriteThumbnail.Anchor = AnchorStyles.Right;
            sw_WriteThumbnail.BackColor = Color.Transparent;
            sw_WriteThumbnail.Location = new Point(514, 780);
            sw_WriteThumbnail.MinimumSize = new Size(48, 28);
            sw_WriteThumbnail.Name = "sw_WriteThumbnail";
            sw_WriteThumbnail.Size = new Size(48, 28);
            sw_WriteThumbnail.TabIndex = 31;
            // 
            // lblEmbedChapters
            // 
            lblEmbedChapters.Anchor = AnchorStyles.Left;
            lblEmbedChapters.AutoSize = true;
            lblEmbedChapters.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lblEmbedChapters.ForeColor = Color.FromArgb(24, 20, 22);
            lblEmbedChapters.Location = new Point(8, 829);
            lblEmbedChapters.Margin = new Padding(0);
            lblEmbedChapters.Name = "lblEmbedChapters";
            lblEmbedChapters.Size = new Size(92, 18);
            lblEmbedChapters.TabIndex = 32;
            lblEmbedChapters.Text = "內嵌章節資訊";
            // 
            // sw_EmbedChapters
            // 
            sw_EmbedChapters.Anchor = AnchorStyles.Right;
            sw_EmbedChapters.BackColor = Color.Transparent;
            sw_EmbedChapters.Checked = true;
            sw_EmbedChapters.Location = new Point(514, 824);
            sw_EmbedChapters.MinimumSize = new Size(48, 28);
            sw_EmbedChapters.Name = "sw_EmbedChapters";
            sw_EmbedChapters.Size = new Size(48, 28);
            sw_EmbedChapters.TabIndex = 33;
            // 
            // footerGrid
            // 
            footerGrid.BackColor = Color.FromArgb(250, 248, 249);
            footerGrid.ColumnCount = 2;
            footerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            footerGrid.ColumnStyles.Add(new ColumnStyle());
            footerGrid.Controls.Add(leftFooterFlow, 0, 0);
            footerGrid.Controls.Add(btnReset, 1, 0);
            footerGrid.Dock = DockStyle.Fill;
            footerGrid.Location = new Point(0, 496);
            footerGrid.Margin = new Padding(0);
            footerGrid.Name = "footerGrid";
            footerGrid.Padding = new Padding(18, 8, 18, 12);
            footerGrid.RowCount = 1;
            footerGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            footerGrid.Size = new Size(658, 62);
            footerGrid.TabIndex = 2;
            // 
            // leftFooterFlow
            // 
            leftFooterFlow.Anchor = AnchorStyles.Left;
            leftFooterFlow.AutoSize = true;
            leftFooterFlow.BackColor = Color.Transparent;
            leftFooterFlow.Controls.Add(btnOpenConf);
            leftFooterFlow.Controls.Add(lblSaveStatus);
            leftFooterFlow.Location = new Point(21, 11);
            leftFooterFlow.Name = "leftFooterFlow";
            leftFooterFlow.Size = new Size(285, 36);
            leftFooterFlow.TabIndex = 0;
            leftFooterFlow.WrapContents = false;
            // 
            // btnOpenConf
            // 
            btnOpenConf.BackColor = Color.Transparent;
            btnOpenConf.ButtonStyle = YTDLPGUI.Controls.M3ButtonStyle.NeutralTonal;
            btnOpenConf.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            btnOpenConf.Location = new Point(0, 0);
            btnOpenConf.Margin = new Padding(0, 0, 12, 0);
            btnOpenConf.Name = "btnOpenConf";
            btnOpenConf.Size = new Size(116, 36);
            btnOpenConf.TabIndex = 0;
            btnOpenConf.Text = "開啟 conf 檔";
            btnOpenConf.Click += btnOpenConf_Click;
            // 
            // lblSaveStatus
            // 
            lblSaveStatus.Anchor = AnchorStyles.Left;
            lblSaveStatus.AutoSize = true;
            lblSaveStatus.Font = new Font("Microsoft JhengHei UI", 9F);
            lblSaveStatus.ForeColor = Color.FromArgb(108, 97, 102);
            lblSaveStatus.Location = new Point(131, 10);
            lblSaveStatus.Name = "lblSaveStatus";
            lblSaveStatus.Size = new Size(151, 15);
            lblSaveStatus.TabIndex = 1;
            lblSaveStatus.Text = "變更將自動儲存至 yt-dlp.gui.conf";
            // 
            // btnReset
            // 
            btnReset.Anchor = AnchorStyles.Right;
            btnReset.BackColor = Color.Transparent;
            btnReset.ButtonStyle = YTDLPGUI.Controls.M3ButtonStyle.Outlined;
            btnReset.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            btnReset.Location = new Point(534, 11);
            btnReset.Margin = new Padding(0);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(106, 36);
            btnReset.TabIndex = 1;
            btnReset.Text = "重設預設值";
            btnReset.Click += btnReset_Click;
            // 
            // fmOptions
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(236, 229, 232);
            ClientSize = new Size(660, 560);
            ControlBox = false;
            Controls.Add(shellLayout);
            Font = new Font("Microsoft JhengHei UI", 9.5F);
            FormBorderStyle = FormBorderStyle.None;
            KeyPreview = true;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "fmOptions";
            Padding = new Padding(1);
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "yt-dlp 進階設定";
            Load += fmOptions_Load;
            shellLayout.ResumeLayout(false);
            headerPanel.ResumeLayout(false);
            headerGrid.ResumeLayout(false);
            headerGrid.PerformLayout();
            bodyCard.ResumeLayout(false);
            scrollPanel.ResumeLayout(false);
            scrollPanel.PerformLayout();
            optionsGrid.ResumeLayout(false);
            optionsGrid.PerformLayout();
            flowOutputPresets.ResumeLayout(false);
            boxOutputTemplate.ResumeLayout(false);
            boxOutputTemplate.PerformLayout();
            boxPlaylistItems.ResumeLayout(false);
            boxPlaylistItems.PerformLayout();
            boxSubLangs.ResumeLayout(false);
            boxSubLangs.PerformLayout();
            footerGrid.ResumeLayout(false);
            footerGrid.PerformLayout();
            leftFooterFlow.ResumeLayout(false);
            leftFooterFlow.PerformLayout();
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
        private Panel scrollPanel;
        private TableLayoutPanel optionsGrid;
        private YTDLPGUI.Controls.M3SectionHeader secDownload;
        private Label lblCookies;
        private YTDLPGUI.Controls.M3ToggleSwitch sw_Cookies;
        private Label lblYtMusicHq;
        private YTDLPGUI.Controls.M3ToggleSwitch sw_YtMusicHq;
        private Label lblLimitRate;
        private YTDLPGUI.Controls.M3ComboBox combo_LimitRate;
        private Label lblFragments;
        private YTDLPGUI.Controls.M3ComboBox combo_Fragments;
        private YTDLPGUI.Controls.M3SectionHeader secOutputTemplate;
        private FlowLayoutPanel flowOutputPresets;
        private YTDLPGUI.Controls.M3Button btnTplDefault;
        private YTDLPGUI.Controls.M3Button btnTplArchive;
        private YTDLPGUI.Controls.M3Button btnTplPlaylist;
        private YTDLPGUI.Controls.M3Button btnTplAlbum;
        private YTDLPGUI.Controls.M3Button btnTplSingle;
        private YTDLPGUI.Controls.M3Card boxOutputTemplate;
        private TextBox tb_OutputTemplate;
        private YTDLPGUI.Controls.M3SectionHeader secPlaylist;
        private Label lblPlayList;
        private YTDLPGUI.Controls.M3ToggleSwitch sw_PlayList;
        private Label lblPlaylistItems;
        private YTDLPGUI.Controls.M3Card boxPlaylistItems;
        private TextBox tb_PlaylistItems;
        private Label lblLive;
        private YTDLPGUI.Controls.M3ToggleSwitch sw_LiveFromStart;
        private YTDLPGUI.Controls.M3SectionHeader secSubtitle;
        private Label lblWriteSubs;
        private YTDLPGUI.Controls.M3ToggleSwitch sw_WriteSubs;
        private Label lblEmbedSubs;
        private YTDLPGUI.Controls.M3ToggleSwitch sw_EmbedSubs;
        private Label lblSubFormat;
        private YTDLPGUI.Controls.M3ComboBox combo_SubFormat;
        private Label lblSubLangs;
        private YTDLPGUI.Controls.M3Card boxSubLangs;
        private TextBox tb_SubLangs;
        private YTDLPGUI.Controls.M3SectionHeader secPostProcess;
        private Label lblEmbedMetadata;
        private YTDLPGUI.Controls.M3ToggleSwitch sw_EmbedMetadata;
        private Label lblEmbedThumbnail;
        private YTDLPGUI.Controls.M3ToggleSwitch sw_EmbedThumbnail;
        private Label lblWriteThumbnail;
        private YTDLPGUI.Controls.M3ToggleSwitch sw_WriteThumbnail;
        private Label lblEmbedChapters;
        private YTDLPGUI.Controls.M3ToggleSwitch sw_EmbedChapters;
        private TableLayoutPanel footerGrid;
        private FlowLayoutPanel leftFooterFlow;
        private YTDLPGUI.Controls.M3Button btnOpenConf;
        private Label lblSaveStatus;
        private YTDLPGUI.Controls.M3Button btnReset;
    }
}
