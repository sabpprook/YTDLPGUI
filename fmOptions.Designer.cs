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
            tlpShell = new TableLayoutPanel();
            pnlHeader = new Panel();
            tlpHeader = new TableLayoutPanel();
            badgeIcon = new YTDLPGUI.Controls.M3IconBadge();
            lbTitle = new Label();
            btnClose = new YTDLPGUI.Controls.M3WindowButton();
            cardBody = new YTDLPGUI.Controls.M3Card();
            pnlScroll = new Panel();
            tlpOptions = new TableLayoutPanel();
            secDownload = new YTDLPGUI.Controls.M3SectionHeader();
            lbCookies = new Label();
            swCookies = new YTDLPGUI.Controls.M3ToggleSwitch();
            lbYtMusicHq = new Label();
            swYtMusicHq = new YTDLPGUI.Controls.M3ToggleSwitch();
            lbLimitRate = new Label();
            cbLimitRate = new YTDLPGUI.Controls.M3ComboBox();
            lbFragments = new Label();
            cbFragments = new YTDLPGUI.Controls.M3ComboBox();
            secOutputTemplate = new YTDLPGUI.Controls.M3SectionHeader();
            flpOutputPresets = new FlowLayoutPanel();
            btnTplDefault = new YTDLPGUI.Controls.M3Button();
            btnTplArchive = new YTDLPGUI.Controls.M3Button();
            btnTplPlaylist = new YTDLPGUI.Controls.M3Button();
            btnTplAlbum = new YTDLPGUI.Controls.M3Button();
            btnTplSingle = new YTDLPGUI.Controls.M3Button();
            boxOutputTemplate = new YTDLPGUI.Controls.M3Card();
            tbOutputTemplate = new TextBox();
            secPlaylist = new YTDLPGUI.Controls.M3SectionHeader();
            lbPlaylist = new Label();
            swPlaylist = new YTDLPGUI.Controls.M3ToggleSwitch();
            lbPlaylistItems = new Label();
            boxPlaylistItems = new YTDLPGUI.Controls.M3Card();
            tbPlaylistItems = new TextBox();
            lbLiveFromStart = new Label();
            swLiveFromStart = new YTDLPGUI.Controls.M3ToggleSwitch();
            secSubtitle = new YTDLPGUI.Controls.M3SectionHeader();
            lbWriteSubs = new Label();
            swWriteSubs = new YTDLPGUI.Controls.M3ToggleSwitch();
            lbEmbedSubs = new Label();
            swEmbedSubs = new YTDLPGUI.Controls.M3ToggleSwitch();
            lbSubFormat = new Label();
            cbSubFormat = new YTDLPGUI.Controls.M3ComboBox();
            lbSubLangs = new Label();
            boxSubLangs = new YTDLPGUI.Controls.M3Card();
            tbSubLangs = new TextBox();
            secPostProcess = new YTDLPGUI.Controls.M3SectionHeader();
            lbEmbedMetadata = new Label();
            swEmbedMetadata = new YTDLPGUI.Controls.M3ToggleSwitch();
            lbEmbedThumbnail = new Label();
            swEmbedThumbnail = new YTDLPGUI.Controls.M3ToggleSwitch();
            lbWriteThumbnail = new Label();
            swWriteThumbnail = new YTDLPGUI.Controls.M3ToggleSwitch();
            lbEmbedChapters = new Label();
            swEmbedChapters = new YTDLPGUI.Controls.M3ToggleSwitch();
            tlpFooter = new TableLayoutPanel();
            flpFooterLeft = new FlowLayoutPanel();
            btnOpenConf = new YTDLPGUI.Controls.M3Button();
            lbSaveStatus = new Label();
            btnReset = new YTDLPGUI.Controls.M3Button();
            tlpShell.SuspendLayout();
            pnlHeader.SuspendLayout();
            tlpHeader.SuspendLayout();
            cardBody.SuspendLayout();
            pnlScroll.SuspendLayout();
            tlpOptions.SuspendLayout();
            flpOutputPresets.SuspendLayout();
            boxOutputTemplate.SuspendLayout();
            boxPlaylistItems.SuspendLayout();
            boxSubLangs.SuspendLayout();
            tlpFooter.SuspendLayout();
            flpFooterLeft.SuspendLayout();
            SuspendLayout();
            // 
            // tlpShell
            // 
            tlpShell.BackColor = Color.FromArgb(250, 248, 249);
            tlpShell.ColumnCount = 1;
            tlpShell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpShell.Controls.Add(pnlHeader, 0, 0);
            tlpShell.Controls.Add(cardBody, 0, 1);
            tlpShell.Controls.Add(tlpFooter, 0, 2);
            tlpShell.Dock = DockStyle.Fill;
            tlpShell.Location = new Point(1, 1);
            tlpShell.Margin = new Padding(0);
            tlpShell.Name = "tlpShell";
            tlpShell.RowCount = 3;
            tlpShell.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tlpShell.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpShell.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            tlpShell.Size = new Size(658, 558);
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
            pnlHeader.Padding = new Padding(18, 0, 12, 1);
            pnlHeader.Size = new Size(658, 56);
            pnlHeader.TabIndex = 0;
            pnlHeader.Paint += pnlHeader_Paint;
            // 
            // tlpHeader
            // 
            tlpHeader.BackColor = Color.Transparent;
            tlpHeader.ColumnCount = 3;
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 38F));
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpHeader.Controls.Add(badgeIcon, 0, 0);
            tlpHeader.Controls.Add(lbTitle, 1, 0);
            tlpHeader.Controls.Add(btnClose, 2, 0);
            tlpHeader.Dock = DockStyle.Fill;
            tlpHeader.Location = new Point(18, 0);
            tlpHeader.Name = "tlpHeader";
            tlpHeader.RowCount = 1;
            tlpHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpHeader.Size = new Size(628, 55);
            tlpHeader.TabIndex = 0;
            // 
            // badgeIcon
            // 
            badgeIcon.Anchor = AnchorStyles.Left;
            badgeIcon.BackColor = Color.Transparent;
            badgeIcon.Font = new Font("Microsoft JhengHei UI", 11F, FontStyle.Bold);
            badgeIcon.Glyph = "⚙";
            badgeIcon.Location = new Point(0, 12);
            badgeIcon.Margin = new Padding(0);
            badgeIcon.Name = "badgeIcon";
            badgeIcon.Size = new Size(30, 30);
            badgeIcon.TabIndex = 0;
            // 
            // lbTitle
            // 
            lbTitle.Anchor = AnchorStyles.Left;
            lbTitle.AutoSize = true;
            lbTitle.BackColor = Color.Transparent;
            lbTitle.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Bold);
            lbTitle.ForeColor = Color.FromArgb(24, 20, 22);
            lbTitle.Location = new Point(41, 17);
            lbTitle.Name = "lbTitle";
            lbTitle.Size = new Size(123, 20);
            lbTitle.TabIndex = 1;
            lbTitle.Text = "yt-dlp 進階設定";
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
            // cardBody
            // 
            cardBody.BackColor = Color.Transparent;
            cardBody.Controls.Add(pnlScroll);
            cardBody.CornerRadius = 18;
            cardBody.Dock = DockStyle.Fill;
            cardBody.Location = new Point(18, 70);
            cardBody.Margin = new Padding(18, 14, 18, 6);
            cardBody.Name = "cardBody";
            cardBody.Padding = new Padding(14, 12, 10, 12);
            cardBody.Size = new Size(622, 420);
            cardBody.TabIndex = 1;
            // 
            // pnlScroll
            // 
            pnlScroll.AutoScroll = true;
            pnlScroll.BackColor = Color.White;
            pnlScroll.Controls.Add(tlpOptions);
            pnlScroll.Dock = DockStyle.Fill;
            pnlScroll.Location = new Point(14, 12);
            pnlScroll.Name = "pnlScroll";
            pnlScroll.Size = new Size(598, 396);
            pnlScroll.TabIndex = 0;
            // 
            // tlpOptions
            // 
            tlpOptions.AutoSize = true;
            tlpOptions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpOptions.BackColor = Color.White;
            tlpOptions.ColumnCount = 2;
            tlpOptions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpOptions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 230F));
            tlpOptions.Controls.Add(secDownload, 0, 0);
            tlpOptions.Controls.Add(lbCookies, 0, 1);
            tlpOptions.Controls.Add(swCookies, 1, 1);
            tlpOptions.Controls.Add(lbYtMusicHq, 0, 2);
            tlpOptions.Controls.Add(swYtMusicHq, 1, 2);
            tlpOptions.Controls.Add(lbLimitRate, 0, 3);
            tlpOptions.Controls.Add(cbLimitRate, 1, 3);
            tlpOptions.Controls.Add(lbFragments, 0, 4);
            tlpOptions.Controls.Add(cbFragments, 1, 4);
            tlpOptions.Controls.Add(secOutputTemplate, 0, 5);
            tlpOptions.Controls.Add(flpOutputPresets, 0, 6);
            tlpOptions.Controls.Add(boxOutputTemplate, 0, 7);
            tlpOptions.Controls.Add(secPlaylist, 0, 8);
            tlpOptions.Controls.Add(lbPlaylist, 0, 9);
            tlpOptions.Controls.Add(swPlaylist, 1, 9);
            tlpOptions.Controls.Add(lbPlaylistItems, 0, 10);
            tlpOptions.Controls.Add(boxPlaylistItems, 1, 10);
            tlpOptions.Controls.Add(lbLiveFromStart, 0, 11);
            tlpOptions.Controls.Add(swLiveFromStart, 1, 11);
            tlpOptions.Controls.Add(secSubtitle, 0, 12);
            tlpOptions.Controls.Add(lbWriteSubs, 0, 13);
            tlpOptions.Controls.Add(swWriteSubs, 1, 13);
            tlpOptions.Controls.Add(lbEmbedSubs, 0, 14);
            tlpOptions.Controls.Add(swEmbedSubs, 1, 14);
            tlpOptions.Controls.Add(lbSubFormat, 0, 15);
            tlpOptions.Controls.Add(cbSubFormat, 1, 15);
            tlpOptions.Controls.Add(lbSubLangs, 0, 16);
            tlpOptions.Controls.Add(boxSubLangs, 1, 16);
            tlpOptions.Controls.Add(secPostProcess, 0, 17);
            tlpOptions.Controls.Add(lbWriteThumbnail, 0, 18);
            tlpOptions.Controls.Add(swWriteThumbnail, 1, 18);
            tlpOptions.Controls.Add(lbEmbedMetadata, 0, 19);
            tlpOptions.Controls.Add(swEmbedMetadata, 1, 19);
            tlpOptions.Controls.Add(lbEmbedThumbnail, 0, 20);
            tlpOptions.Controls.Add(swEmbedThumbnail, 1, 20);
            tlpOptions.Controls.Add(lbEmbedChapters, 0, 21);
            tlpOptions.Controls.Add(swEmbedChapters, 1, 21);
            tlpOptions.Dock = DockStyle.Top;
            tlpOptions.Location = new Point(0, 0);
            tlpOptions.Name = "tlpOptions";
            tlpOptions.Padding = new Padding(8, 6, 16, 20);
            tlpOptions.RowCount = 22;
            tlpOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
            tlpOptions.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
            tlpOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
            tlpOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
            tlpOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpOptions.Size = new Size(581, 1110);
            tlpOptions.TabIndex = 0;
            // 
            // secDownload
            // 
            secDownload.BackColor = Color.Transparent;
            tlpOptions.SetColumnSpan(secDownload, 2);
            secDownload.Dock = DockStyle.Fill;
            secDownload.Font = new Font("Microsoft JhengHei UI", 12.5F, FontStyle.Bold);
            secDownload.Location = new Point(8, 12);
            secDownload.Margin = new Padding(0, 6, 0, 10);
            secDownload.Name = "secDownload";
            secDownload.Size = new Size(557, 34);
            secDownload.TabIndex = 0;
            secDownload.Text = "下載與效能設定";
            // 
            // lbCookies
            // 
            lbCookies.Anchor = AnchorStyles.Left;
            lbCookies.AutoSize = true;
            lbCookies.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lbCookies.ForeColor = Color.FromArgb(24, 20, 22);
            lbCookies.Location = new Point(8, 55);
            lbCookies.Margin = new Padding(0);
            lbCookies.Name = "lbCookies";
            lbCookies.Size = new Size(113, 18);
            lbCookies.TabIndex = 1;
            lbCookies.Text = "使用 cookies.txt";
            // 
            // swCookies
            // 
            swCookies.Anchor = AnchorStyles.Right;
            swCookies.BackColor = Color.Transparent;
            swCookies.Location = new Point(514, 50);
            swCookies.MinimumSize = new Size(48, 28);
            swCookies.Name = "swCookies";
            swCookies.Size = new Size(48, 28);
            swCookies.TabIndex = 2;
            // 
            // lbYtMusicHq
            // 
            lbYtMusicHq.Anchor = AnchorStyles.Left;
            lbYtMusicHq.AutoSize = true;
            lbYtMusicHq.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            lbYtMusicHq.ForeColor = Color.FromArgb(108, 97, 102);
            lbYtMusicHq.Location = new Point(24, 99);
            lbYtMusicHq.Margin = new Padding(16, 0, 0, 0);
            lbYtMusicHq.Name = "lbYtMusicHq";
            lbYtMusicHq.Size = new Size(156, 17);
            lbYtMusicHq.TabIndex = 3;
            lbYtMusicHq.Text = "Premium / Music 高音質";
            // 
            // swYtMusicHq
            // 
            swYtMusicHq.Anchor = AnchorStyles.Right;
            swYtMusicHq.BackColor = Color.Transparent;
            swYtMusicHq.Location = new Point(514, 94);
            swYtMusicHq.MinimumSize = new Size(48, 28);
            swYtMusicHq.Name = "swYtMusicHq";
            swYtMusicHq.Size = new Size(48, 28);
            swYtMusicHq.TabIndex = 4;
            // 
            // lbLimitRate
            // 
            lbLimitRate.Anchor = AnchorStyles.Left;
            lbLimitRate.AutoSize = true;
            lbLimitRate.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lbLimitRate.ForeColor = Color.FromArgb(24, 20, 22);
            lbLimitRate.Location = new Point(8, 145);
            lbLimitRate.Margin = new Padding(0);
            lbLimitRate.Name = "lbLimitRate";
            lbLimitRate.Size = new Size(92, 18);
            lbLimitRate.TabIndex = 5;
            lbLimitRate.Text = "下載速率限制";
            // 
            // cbLimitRate
            // 
            cbLimitRate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cbLimitRate.BackColor = Color.Transparent;
            cbLimitRate.ComboItems = new string[]
    {
    "無限制",
    "2M",
    "5M",
    "10M",
    "20M",
    "50M"
    };
            cbLimitRate.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            cbLimitRate.Location = new Point(335, 135);
            cbLimitRate.Margin = new Padding(0, 4, 0, 4);
            cbLimitRate.MinimumSize = new Size(100, 36);
            cbLimitRate.Name = "cbLimitRate";
            cbLimitRate.SelectedIndex = 0;
            cbLimitRate.Size = new Size(230, 38);
            cbLimitRate.TabIndex = 6;
            cbLimitRate.Text = "無限制";
            // 
            // lbFragments
            // 
            lbFragments.Anchor = AnchorStyles.Left;
            lbFragments.AutoSize = true;
            lbFragments.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lbFragments.ForeColor = Color.FromArgb(24, 20, 22);
            lbFragments.Location = new Point(8, 193);
            lbFragments.Margin = new Padding(0);
            lbFragments.Name = "lbFragments";
            lbFragments.Size = new Size(106, 18);
            lbFragments.TabIndex = 7;
            lbFragments.Text = "下載併發分片數";
            // 
            // cbFragments
            // 
            cbFragments.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cbFragments.BackColor = Color.Transparent;
            cbFragments.ComboItems = new string[]
    {
    "1",
    "2",
    "3",
    "5"
    };
            cbFragments.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            cbFragments.Location = new Point(335, 183);
            cbFragments.Margin = new Padding(0, 4, 0, 4);
            cbFragments.MinimumSize = new Size(100, 36);
            cbFragments.Name = "cbFragments";
            cbFragments.SelectedIndex = 0;
            cbFragments.Size = new Size(230, 38);
            cbFragments.TabIndex = 8;
            cbFragments.Text = "1";
            // 
            // secOutputTemplate
            // 
            secOutputTemplate.BackColor = Color.Transparent;
            tlpOptions.SetColumnSpan(secOutputTemplate, 2);
            secOutputTemplate.Dock = DockStyle.Fill;
            secOutputTemplate.Font = new Font("Microsoft JhengHei UI", 12.5F, FontStyle.Bold);
            secOutputTemplate.Location = new Point(8, 256);
            secOutputTemplate.Margin = new Padding(0, 22, 0, 10);
            secOutputTemplate.Name = "secOutputTemplate";
            secOutputTemplate.Size = new Size(557, 34);
            secOutputTemplate.TabIndex = 8;
            secOutputTemplate.Text = "輸出檔名模版";
            // 
            // flpOutputPresets
            // 
            flpOutputPresets.AutoSize = true;
            flpOutputPresets.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpOutputPresets.BackColor = Color.Transparent;
            tlpOptions.SetColumnSpan(flpOutputPresets, 2);
            flpOutputPresets.Controls.Add(btnTplDefault);
            flpOutputPresets.Controls.Add(btnTplArchive);
            flpOutputPresets.Controls.Add(btnTplPlaylist);
            flpOutputPresets.Controls.Add(btnTplAlbum);
            flpOutputPresets.Controls.Add(btnTplSingle);
            flpOutputPresets.Dock = DockStyle.Fill;
            flpOutputPresets.Location = new Point(8, 276);
            flpOutputPresets.Margin = new Padding(0, 4, 0, 4);
            flpOutputPresets.Name = "flpOutputPresets";
            flpOutputPresets.Size = new Size(557, 38);
            flpOutputPresets.TabIndex = 8;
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
            tlpOptions.SetColumnSpan(boxOutputTemplate, 2);
            boxOutputTemplate.Controls.Add(tbOutputTemplate);
            boxOutputTemplate.CornerRadius = 10;
            boxOutputTemplate.Location = new Point(8, 324);
            boxOutputTemplate.Margin = new Padding(0, 5, 0, 5);
            boxOutputTemplate.Name = "boxOutputTemplate";
            boxOutputTemplate.Padding = new Padding(12, 10, 12, 6);
            boxOutputTemplate.Size = new Size(557, 38);
            boxOutputTemplate.TabIndex = 8;
            // 
            // tbOutputTemplate
            // 
            tbOutputTemplate.BackColor = Color.FromArgb(246, 242, 244);
            tbOutputTemplate.BorderStyle = BorderStyle.None;
            tbOutputTemplate.Dock = DockStyle.Fill;
            tbOutputTemplate.Font = new Font("Microsoft JhengHei UI", 9.5F);
            tbOutputTemplate.ForeColor = Color.FromArgb(24, 20, 22);
            tbOutputTemplate.Location = new Point(12, 8);
            tbOutputTemplate.Name = "tbOutputTemplate";
            tbOutputTemplate.PlaceholderText = "輸出檔名模版，例如 %(title)s.%(ext)s";
            tbOutputTemplate.Size = new Size(533, 17);
            tbOutputTemplate.TabIndex = 0;
            // 
            // secPlaylist
            // 
            secPlaylist.BackColor = Color.Transparent;
            tlpOptions.SetColumnSpan(secPlaylist, 2);
            secPlaylist.Dock = DockStyle.Fill;
            secPlaylist.Font = new Font("Microsoft JhengHei UI", 12.5F, FontStyle.Bold);
            secPlaylist.Location = new Point(8, 412);
            secPlaylist.Margin = new Padding(0, 22, 0, 10);
            secPlaylist.Name = "secPlaylist";
            secPlaylist.Size = new Size(557, 34);
            secPlaylist.TabIndex = 9;
            secPlaylist.Text = "播放清單與直播";
            // 
            // lbPlaylist
            // 
            lbPlaylist.Anchor = AnchorStyles.Left;
            lbPlaylist.AutoSize = true;
            lbPlaylist.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lbPlaylist.ForeColor = Color.FromArgb(24, 20, 22);
            lbPlaylist.Location = new Point(8, 285);
            lbPlaylist.Margin = new Padding(0);
            lbPlaylist.Name = "lbPlaylist";
            lbPlaylist.Size = new Size(92, 18);
            lbPlaylist.TabIndex = 10;
            lbPlaylist.Text = "使用播放清單";
            // 
            // swPlaylist
            // 
            swPlaylist.Anchor = AnchorStyles.Right;
            swPlaylist.BackColor = Color.Transparent;
            swPlaylist.Location = new Point(514, 280);
            swPlaylist.MinimumSize = new Size(48, 28);
            swPlaylist.Name = "swPlaylist";
            swPlaylist.Size = new Size(48, 28);
            swPlaylist.TabIndex = 11;
            // 
            // lbPlaylistItems
            // 
            lbPlaylistItems.Anchor = AnchorStyles.Left;
            lbPlaylistItems.AutoSize = true;
            lbPlaylistItems.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            lbPlaylistItems.ForeColor = Color.FromArgb(108, 97, 102);
            lbPlaylistItems.Location = new Point(24, 331);
            lbPlaylistItems.Margin = new Padding(16, 0, 0, 0);
            lbPlaylistItems.Name = "lbPlaylistItems";
            lbPlaylistItems.Size = new Size(112, 17);
            lbPlaylistItems.TabIndex = 12;
            lbPlaylistItems.Text = "播放清單選取範圍";
            // 
            // boxPlaylistItems
            // 
            boxPlaylistItems.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            boxPlaylistItems.BackColor = Color.Transparent;
            boxPlaylistItems.CardBackColor = Color.FromArgb(246, 242, 244);
            boxPlaylistItems.Controls.Add(tbPlaylistItems);
            boxPlaylistItems.CornerRadius = 10;
            boxPlaylistItems.Location = new Point(335, 322);
            boxPlaylistItems.Margin = new Padding(0, 5, 0, 5);
            boxPlaylistItems.Name = "boxPlaylistItems";
            boxPlaylistItems.Padding = new Padding(10, 9, 10, 7);
            boxPlaylistItems.Size = new Size(230, 36);
            boxPlaylistItems.TabIndex = 13;
            // 
            // tbPlaylistItems
            // 
            tbPlaylistItems.BackColor = Color.FromArgb(246, 242, 244);
            tbPlaylistItems.BorderStyle = BorderStyle.None;
            tbPlaylistItems.Dock = DockStyle.Fill;
            tbPlaylistItems.Font = new Font("Microsoft JhengHei UI", 9.5F);
            tbPlaylistItems.ForeColor = Color.FromArgb(24, 20, 22);
            tbPlaylistItems.Location = new Point(10, 7);
            tbPlaylistItems.Name = "tbPlaylistItems";
            tbPlaylistItems.PlaceholderText = "例如 1:10 或 1,3,5";
            tbPlaylistItems.Size = new Size(210, 17);
            tbPlaylistItems.TabIndex = 0;
            // 
            // lbLiveFromStart
            // 
            lbLiveFromStart.Anchor = AnchorStyles.Left;
            lbLiveFromStart.AutoSize = true;
            lbLiveFromStart.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lbLiveFromStart.ForeColor = Color.FromArgb(24, 20, 22);
            lbLiveFromStart.Location = new Point(8, 377);
            lbLiveFromStart.Margin = new Padding(0);
            lbLiveFromStart.Name = "lbLiveFromStart";
            lbLiveFromStart.Size = new Size(92, 18);
            lbLiveFromStart.TabIndex = 14;
            lbLiveFromStart.Text = "從頭下載直播";
            // 
            // swLiveFromStart
            // 
            swLiveFromStart.Anchor = AnchorStyles.Right;
            swLiveFromStart.BackColor = Color.Transparent;
            swLiveFromStart.Location = new Point(514, 372);
            swLiveFromStart.MinimumSize = new Size(48, 28);
            swLiveFromStart.Name = "swLiveFromStart";
            swLiveFromStart.Size = new Size(48, 28);
            swLiveFromStart.TabIndex = 15;
            // 
            // secSubtitle
            // 
            secSubtitle.BackColor = Color.Transparent;
            tlpOptions.SetColumnSpan(secSubtitle, 2);
            secSubtitle.Dock = DockStyle.Fill;
            secSubtitle.Font = new Font("Microsoft JhengHei UI", 12.5F, FontStyle.Bold);
            secSubtitle.Location = new Point(8, 614);
            secSubtitle.Margin = new Padding(0, 22, 0, 10);
            secSubtitle.Name = "secSubtitle";
            secSubtitle.Size = new Size(557, 34);
            secSubtitle.TabIndex = 16;
            secSubtitle.Text = "字幕設定";
            // 
            // lbWriteSubs
            // 
            lbWriteSubs.Anchor = AnchorStyles.Left;
            lbWriteSubs.AutoSize = true;
            lbWriteSubs.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lbWriteSubs.ForeColor = Color.FromArgb(24, 20, 22);
            lbWriteSubs.Location = new Point(8, 467);
            lbWriteSubs.Margin = new Padding(0);
            lbWriteSubs.Name = "lbWriteSubs";
            lbWriteSubs.Size = new Size(92, 18);
            lbWriteSubs.TabIndex = 17;
            lbWriteSubs.Text = "下載字幕檔案";
            // 
            // swWriteSubs
            // 
            swWriteSubs.Anchor = AnchorStyles.Right;
            swWriteSubs.BackColor = Color.Transparent;
            swWriteSubs.Location = new Point(514, 462);
            swWriteSubs.MinimumSize = new Size(48, 28);
            swWriteSubs.Name = "swWriteSubs";
            swWriteSubs.Size = new Size(48, 28);
            swWriteSubs.TabIndex = 18;
            // 
            // lbEmbedSubs
            // 
            lbEmbedSubs.Anchor = AnchorStyles.Left;
            lbEmbedSubs.AutoSize = true;
            lbEmbedSubs.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lbEmbedSubs.ForeColor = Color.FromArgb(24, 20, 22);
            lbEmbedSubs.Location = new Point(8, 511);
            lbEmbedSubs.Margin = new Padding(0);
            lbEmbedSubs.Name = "lbEmbedSubs";
            lbEmbedSubs.Size = new Size(92, 18);
            lbEmbedSubs.TabIndex = 19;
            lbEmbedSubs.Text = "影片內嵌字幕";
            // 
            // swEmbedSubs
            // 
            swEmbedSubs.Anchor = AnchorStyles.Right;
            swEmbedSubs.BackColor = Color.Transparent;
            swEmbedSubs.Location = new Point(514, 506);
            swEmbedSubs.MinimumSize = new Size(48, 28);
            swEmbedSubs.Name = "swEmbedSubs";
            swEmbedSubs.Size = new Size(48, 28);
            swEmbedSubs.TabIndex = 20;
            // 
            // lbSubFormat
            // 
            lbSubFormat.Anchor = AnchorStyles.Left;
            lbSubFormat.AutoSize = true;
            lbSubFormat.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lbSubFormat.ForeColor = Color.FromArgb(24, 20, 22);
            lbSubFormat.Location = new Point(8, 557);
            lbSubFormat.Margin = new Padding(0);
            lbSubFormat.Name = "lbSubFormat";
            lbSubFormat.Size = new Size(90, 17);
            lbSubFormat.TabIndex = 21;
            lbSubFormat.Text = "字幕轉換格式";
            // 
            // cbSubFormat
            // 
            cbSubFormat.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cbSubFormat.BackColor = Color.Transparent;
            cbSubFormat.ComboItems = new string[]
    {
    "none",
    "ass",
    "lrc",
    "srt",
    "vtt"
    };
            cbSubFormat.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            cbSubFormat.Location = new Point(335, 547);
            cbSubFormat.Margin = new Padding(0, 4, 0, 4);
            cbSubFormat.MinimumSize = new Size(100, 36);
            cbSubFormat.Name = "cbSubFormat";
            cbSubFormat.SelectedIndex = 0;
            cbSubFormat.Size = new Size(230, 38);
            cbSubFormat.TabIndex = 22;
            cbSubFormat.Text = "none";
            // 
            // lbSubLangs
            // 
            lbSubLangs.Anchor = AnchorStyles.Left;
            lbSubLangs.AutoSize = true;
            lbSubLangs.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lbSubLangs.ForeColor = Color.FromArgb(24, 20, 22);
            lbSubLangs.Location = new Point(8, 605);
            lbSubLangs.Margin = new Padding(0);
            lbSubLangs.Name = "lbSubLangs";
            lbSubLangs.Size = new Size(60, 17);
            lbSubLangs.TabIndex = 23;
            lbSubLangs.Text = "字幕語言";
            // 
            // boxSubLangs
            // 
            boxSubLangs.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            boxSubLangs.BackColor = Color.Transparent;
            boxSubLangs.CardBackColor = Color.FromArgb(246, 242, 244);
            boxSubLangs.Controls.Add(tbSubLangs);
            boxSubLangs.CornerRadius = 10;
            boxSubLangs.Location = new Point(335, 596);
            boxSubLangs.Margin = new Padding(0, 5, 0, 5);
            boxSubLangs.Name = "boxSubLangs";
            boxSubLangs.Padding = new Padding(10, 9, 10, 7);
            boxSubLangs.Size = new Size(230, 36);
            boxSubLangs.TabIndex = 24;
            // 
            // tbSubLangs
            // 
            tbSubLangs.BackColor = Color.FromArgb(246, 242, 244);
            tbSubLangs.BorderStyle = BorderStyle.None;
            tbSubLangs.Dock = DockStyle.Fill;
            tbSubLangs.Font = new Font("Microsoft JhengHei UI", 9.5F);
            tbSubLangs.ForeColor = Color.FromArgb(24, 20, 22);
            tbSubLangs.Location = new Point(10, 7);
            tbSubLangs.Name = "tbSubLangs";
            tbSubLangs.PlaceholderText = "en,ja,zh-Hant,-live_chat";
            tbSubLangs.Size = new Size(210, 17);
            tbSubLangs.TabIndex = 0;
            // 
            // secPostProcess
            // 
            secPostProcess.BackColor = Color.Transparent;
            tlpOptions.SetColumnSpan(secPostProcess, 2);
            secPostProcess.Dock = DockStyle.Fill;
            secPostProcess.Font = new Font("Microsoft JhengHei UI", 12.5F, FontStyle.Bold);
            secPostProcess.Location = new Point(8, 864);
            secPostProcess.Margin = new Padding(0, 22, 0, 10);
            secPostProcess.Name = "secPostProcess";
            secPostProcess.Size = new Size(557, 34);
            secPostProcess.TabIndex = 25;
            secPostProcess.Text = "縮圖與中繼資料";
            // 
            // lbEmbedMetadata
            // 
            lbEmbedMetadata.Anchor = AnchorStyles.Left;
            lbEmbedMetadata.AutoSize = true;
            lbEmbedMetadata.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lbEmbedMetadata.ForeColor = Color.FromArgb(24, 20, 22);
            lbEmbedMetadata.Location = new Point(8, 697);
            lbEmbedMetadata.Margin = new Padding(0);
            lbEmbedMetadata.Name = "lbEmbedMetadata";
            lbEmbedMetadata.Size = new Size(92, 18);
            lbEmbedMetadata.TabIndex = 26;
            lbEmbedMetadata.Text = "內嵌中繼資料";
            // 
            // swEmbedMetadata
            // 
            swEmbedMetadata.Anchor = AnchorStyles.Right;
            swEmbedMetadata.BackColor = Color.Transparent;
            swEmbedMetadata.Checked = true;
            swEmbedMetadata.Location = new Point(514, 692);
            swEmbedMetadata.MinimumSize = new Size(48, 28);
            swEmbedMetadata.Name = "swEmbedMetadata";
            swEmbedMetadata.Size = new Size(48, 28);
            swEmbedMetadata.TabIndex = 27;
            // 
            // lbEmbedThumbnail
            // 
            lbEmbedThumbnail.Anchor = AnchorStyles.Left;
            lbEmbedThumbnail.AutoSize = true;
            lbEmbedThumbnail.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lbEmbedThumbnail.ForeColor = Color.FromArgb(24, 20, 22);
            lbEmbedThumbnail.Location = new Point(8, 741);
            lbEmbedThumbnail.Margin = new Padding(0);
            lbEmbedThumbnail.Name = "lbEmbedThumbnail";
            lbEmbedThumbnail.Size = new Size(92, 18);
            lbEmbedThumbnail.TabIndex = 28;
            lbEmbedThumbnail.Text = "內嵌縮圖封面";
            // 
            // swEmbedThumbnail
            // 
            swEmbedThumbnail.Anchor = AnchorStyles.Right;
            swEmbedThumbnail.BackColor = Color.Transparent;
            swEmbedThumbnail.Checked = true;
            swEmbedThumbnail.Location = new Point(514, 736);
            swEmbedThumbnail.MinimumSize = new Size(48, 28);
            swEmbedThumbnail.Name = "swEmbedThumbnail";
            swEmbedThumbnail.Size = new Size(48, 28);
            swEmbedThumbnail.TabIndex = 29;
            // 
            // lbWriteThumbnail
            // 
            lbWriteThumbnail.Anchor = AnchorStyles.Left;
            lbWriteThumbnail.AutoSize = true;
            lbWriteThumbnail.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lbWriteThumbnail.ForeColor = Color.FromArgb(24, 20, 22);
            lbWriteThumbnail.Location = new Point(8, 785);
            lbWriteThumbnail.Margin = new Padding(0);
            lbWriteThumbnail.Name = "lbWriteThumbnail";
            lbWriteThumbnail.Size = new Size(92, 18);
            lbWriteThumbnail.TabIndex = 30;
            lbWriteThumbnail.Text = "下載縮圖檔案";
            // 
            // swWriteThumbnail
            // 
            swWriteThumbnail.Anchor = AnchorStyles.Right;
            swWriteThumbnail.BackColor = Color.Transparent;
            swWriteThumbnail.Location = new Point(514, 780);
            swWriteThumbnail.MinimumSize = new Size(48, 28);
            swWriteThumbnail.Name = "swWriteThumbnail";
            swWriteThumbnail.Size = new Size(48, 28);
            swWriteThumbnail.TabIndex = 31;
            // 
            // lbEmbedChapters
            // 
            lbEmbedChapters.Anchor = AnchorStyles.Left;
            lbEmbedChapters.AutoSize = true;
            lbEmbedChapters.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lbEmbedChapters.ForeColor = Color.FromArgb(24, 20, 22);
            lbEmbedChapters.Location = new Point(8, 829);
            lbEmbedChapters.Margin = new Padding(0);
            lbEmbedChapters.Name = "lbEmbedChapters";
            lbEmbedChapters.Size = new Size(92, 18);
            lbEmbedChapters.TabIndex = 32;
            lbEmbedChapters.Text = "內嵌章節資訊";
            // 
            // swEmbedChapters
            // 
            swEmbedChapters.Anchor = AnchorStyles.Right;
            swEmbedChapters.BackColor = Color.Transparent;
            swEmbedChapters.Checked = true;
            swEmbedChapters.Location = new Point(514, 824);
            swEmbedChapters.MinimumSize = new Size(48, 28);
            swEmbedChapters.Name = "swEmbedChapters";
            swEmbedChapters.Size = new Size(48, 28);
            swEmbedChapters.TabIndex = 33;
            // 
            // tlpFooter
            // 
            tlpFooter.BackColor = Color.FromArgb(250, 248, 249);
            tlpFooter.ColumnCount = 2;
            tlpFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpFooter.ColumnStyles.Add(new ColumnStyle());
            tlpFooter.Controls.Add(flpFooterLeft, 0, 0);
            tlpFooter.Controls.Add(btnReset, 1, 0);
            tlpFooter.Dock = DockStyle.Fill;
            tlpFooter.Location = new Point(0, 496);
            tlpFooter.Margin = new Padding(0);
            tlpFooter.Name = "tlpFooter";
            tlpFooter.Padding = new Padding(18, 8, 18, 12);
            tlpFooter.RowCount = 1;
            tlpFooter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpFooter.Size = new Size(658, 62);
            tlpFooter.TabIndex = 2;
            // 
            // flpFooterLeft
            // 
            flpFooterLeft.Anchor = AnchorStyles.Left;
            flpFooterLeft.AutoSize = true;
            flpFooterLeft.BackColor = Color.Transparent;
            flpFooterLeft.Controls.Add(btnOpenConf);
            flpFooterLeft.Controls.Add(lbSaveStatus);
            flpFooterLeft.Location = new Point(21, 11);
            flpFooterLeft.Name = "flpFooterLeft";
            flpFooterLeft.Size = new Size(285, 36);
            flpFooterLeft.TabIndex = 0;
            flpFooterLeft.WrapContents = false;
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
            // lbSaveStatus
            // 
            lbSaveStatus.Anchor = AnchorStyles.Left;
            lbSaveStatus.AutoSize = true;
            lbSaveStatus.Font = new Font("Microsoft JhengHei UI", 9F);
            lbSaveStatus.ForeColor = Color.FromArgb(108, 97, 102);
            lbSaveStatus.Location = new Point(131, 10);
            lbSaveStatus.Name = "lbSaveStatus";
            lbSaveStatus.Size = new Size(151, 15);
            lbSaveStatus.TabIndex = 1;
            lbSaveStatus.Text = "變更將自動儲存至 yt-dlp.gui.conf";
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
            Controls.Add(tlpShell);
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
            tlpShell.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            tlpHeader.ResumeLayout(false);
            tlpHeader.PerformLayout();
            cardBody.ResumeLayout(false);
            pnlScroll.ResumeLayout(false);
            pnlScroll.PerformLayout();
            tlpOptions.ResumeLayout(false);
            tlpOptions.PerformLayout();
            flpOutputPresets.ResumeLayout(false);
            boxOutputTemplate.ResumeLayout(false);
            boxOutputTemplate.PerformLayout();
            boxPlaylistItems.ResumeLayout(false);
            boxPlaylistItems.PerformLayout();
            boxSubLangs.ResumeLayout(false);
            boxSubLangs.PerformLayout();
            tlpFooter.ResumeLayout(false);
            tlpFooter.PerformLayout();
            flpFooterLeft.ResumeLayout(false);
            flpFooterLeft.PerformLayout();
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
        private Panel pnlScroll;
        private TableLayoutPanel tlpOptions;
        private YTDLPGUI.Controls.M3SectionHeader secDownload;
        private Label lbCookies;
        private YTDLPGUI.Controls.M3ToggleSwitch swCookies;
        private Label lbYtMusicHq;
        private YTDLPGUI.Controls.M3ToggleSwitch swYtMusicHq;
        private Label lbLimitRate;
        private YTDLPGUI.Controls.M3ComboBox cbLimitRate;
        private Label lbFragments;
        private YTDLPGUI.Controls.M3ComboBox cbFragments;
        private YTDLPGUI.Controls.M3SectionHeader secOutputTemplate;
        private FlowLayoutPanel flpOutputPresets;
        private YTDLPGUI.Controls.M3Button btnTplDefault;
        private YTDLPGUI.Controls.M3Button btnTplArchive;
        private YTDLPGUI.Controls.M3Button btnTplPlaylist;
        private YTDLPGUI.Controls.M3Button btnTplAlbum;
        private YTDLPGUI.Controls.M3Button btnTplSingle;
        private YTDLPGUI.Controls.M3Card boxOutputTemplate;
        private TextBox tbOutputTemplate;
        private YTDLPGUI.Controls.M3SectionHeader secPlaylist;
        private Label lbPlaylist;
        private YTDLPGUI.Controls.M3ToggleSwitch swPlaylist;
        private Label lbPlaylistItems;
        private YTDLPGUI.Controls.M3Card boxPlaylistItems;
        private TextBox tbPlaylistItems;
        private Label lbLiveFromStart;
        private YTDLPGUI.Controls.M3ToggleSwitch swLiveFromStart;
        private YTDLPGUI.Controls.M3SectionHeader secSubtitle;
        private Label lbWriteSubs;
        private YTDLPGUI.Controls.M3ToggleSwitch swWriteSubs;
        private Label lbEmbedSubs;
        private YTDLPGUI.Controls.M3ToggleSwitch swEmbedSubs;
        private Label lbSubFormat;
        private YTDLPGUI.Controls.M3ComboBox cbSubFormat;
        private Label lbSubLangs;
        private YTDLPGUI.Controls.M3Card boxSubLangs;
        private TextBox tbSubLangs;
        private YTDLPGUI.Controls.M3SectionHeader secPostProcess;
        private Label lbEmbedMetadata;
        private YTDLPGUI.Controls.M3ToggleSwitch swEmbedMetadata;
        private Label lbEmbedThumbnail;
        private YTDLPGUI.Controls.M3ToggleSwitch swEmbedThumbnail;
        private Label lbWriteThumbnail;
        private YTDLPGUI.Controls.M3ToggleSwitch swWriteThumbnail;
        private Label lbEmbedChapters;
        private YTDLPGUI.Controls.M3ToggleSwitch swEmbedChapters;
        private TableLayoutPanel tlpFooter;
        private FlowLayoutPanel flpFooterLeft;
        private YTDLPGUI.Controls.M3Button btnOpenConf;
        private Label lbSaveStatus;
        private YTDLPGUI.Controls.M3Button btnReset;
    }
}
