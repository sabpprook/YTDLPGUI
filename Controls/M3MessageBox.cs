using System.ComponentModel;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace YTDLPGUI.Controls;

/// <summary>
/// M3 Expressive 樣式訊息視窗，取代原生 WinForms MessageBox。
/// 具備動態自適應寬高與防截斷捲軸，並完整整合柔霧遮罩、彈簧浮現／淡出、
/// 點擊外部果凍微晃、語意徽章彈跳光環與翠綠複製漸變回饋。
/// </summary>
public static class M3MessageBox
{
    public static DialogResult Show(
        string text,
        string caption = "提示",
        MessageBoxButtons buttons = MessageBoxButtons.OK,
        MessageBoxIcon icon = MessageBoxIcon.Information) =>
        Show(owner: null, text, caption, buttons, icon);

    public static DialogResult Show(
        IWin32Window? owner,
        string text,
        string caption = "提示",
        MessageBoxButtons buttons = MessageBoxButtons.OK,
        MessageBoxIcon icon = MessageBoxIcon.Information)
    {
        Form? ownerForm = owner switch
        {
            Form f => f,
            Control c => c.FindForm(),
            _ => null
        };

        bool useScrim = ownerForm is { IsDisposed: false, Visible: true, WindowState: not FormWindowState.Minimized };
        M3ScrimOverlay? scrim = null;

        try
        {
            using var dialog = new M3MessageBoxForm(text ?? string.Empty, caption ?? string.Empty, buttons, icon);

            if (useScrim && ownerForm is not null)
            {
                scrim = new M3ScrimOverlay(ownerForm, () => dialog.TriggerAttentionShake());
                scrim.Show(ownerForm);
                dialog.AttachScrim(scrim, ownerForm);
                return dialog.ShowDialog(scrim);
            }

            if (ownerForm is { IsDisposed: false, IsHandleCreated: true })
            {
                dialog.AttachScrim(null, ownerForm);
                return dialog.ShowDialog(ownerForm);
            }

            if (owner is not null)
                return dialog.ShowDialog(owner);

            dialog.StartPosition = FormStartPosition.CenterScreen;
            return dialog.ShowDialog();
        }
        finally
        {
            if (scrim is not null)
            {
                if (!scrim.IsDisposed)
                {
                    scrim.Hide();
                    scrim.Dispose();
                }
            }
        }
    }

    /// <summary>貼合父視窗圓角的半透明柔霧暗幕；被模態視窗停用時仍可攔截點擊並通知對話框觸發微晃提示。</summary>
    private sealed class M3ScrimOverlay : Form
    {
        private const int WM_SETCURSOR = 0x0020;
        private const int WM_LBUTTONDOWN = 0x0201;
        private const int WM_RBUTTONDOWN = 0x0204;

        private readonly Action _onOutsideClick;

        public M3ScrimOverlay(Form ownerForm, Action onOutsideClick)
        {
            _onOutsideClick = onOutsideClick;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            BackColor = Color.FromArgb(24, 20, 22);
            Opacity = 0.0;
            Bounds = ownerForm.Bounds;
        }

        protected override bool ShowWithoutActivation => true;

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            this.ApplyRoundedWindow();
        }

        protected override void WndProc(ref Message m)
        {
            // 模態視窗停用父層後，點擊遮罩會送出 WM_SETCURSOR（高 16 位為滑鼠按下訊息）
            if (m.Msg == WM_SETCURSOR)
            {
                int mouseMsg = (int)(((long)m.LParam >> 16) & 0xFFFF);
                if (mouseMsg is WM_LBUTTONDOWN or WM_RBUTTONDOWN)
                {
                    _onOutsideClick();
                    m.Result = (nint)1;
                    return;
                }
            }
            base.WndProc(ref m);
        }
    }

    /// <summary>附帶彈簧縮放進場與柔和光環擴散動畫的語意圖示徽章（純向量精準置中，確保光環與圖形同心對齊）。</summary>
    private sealed class M3AnimatedBadge : Control
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public MessageBoxIcon IconKind { get; set; } = MessageBoxIcon.Information;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color BadgeBackColor { get; set; } = M3Palette.PrimaryTonal;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color GlyphColor { get; set; } = M3Palette.Primary;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float ScaleFactor { get; set; } = 0.45f;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float HaloProgress { get; set; }

        public M3AnimatedBadge()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Font = M3Fonts.GetUi(11.5F, FontStyle.Bold);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            float s = this.DpiScale;
            float cx = Width / 2f;
            float cy = Height / 2f;
            float maxDia = Math.Min(Width, Height) - 2f * s;
            float baseDia = maxDia * 0.68f;
            if (baseDia <= 4f) return;

            // 外擴柔和光環（限制於控制項範圍內，保持完整正圓且與核心嚴格同心）
            if (HaloProgress is > 0.01f and < 0.99f)
            {
                float ease = 1f - MathF.Pow(1f - HaloProgress, 2.2f);
                float haloDia = baseDia * 0.92f + (maxDia - baseDia * 0.92f) * ease;
                int alpha = Math.Clamp((int)((1f - ease) * 110f), 0, 255);
                if (alpha > 2)
                {
                    using var haloBrush = new SolidBrush(Color.FromArgb(alpha, GlyphColor));
                    g.FillEllipse(haloBrush, cx - haloDia / 2f, cy - haloDia / 2f, haloDia, haloDia);
                }
            }

            // 彈簧縮放核心徽章與向量圖形（統一以 (cx, cy) 為原點繪製）
            float curScale = Math.Clamp(ScaleFactor, 0.1f, 1.25f);
            float r = baseDia / 2f;

            var state = g.Save();
            g.TranslateTransform(cx, cy);
            g.ScaleTransform(curScale, curScale);

            using (var bgBrush = new SolidBrush(BadgeBackColor))
            {
                g.FillEllipse(bgBrush, -r, -r, baseDia, baseDia);
            }

            DrawCenteredVectorIcon(g, r, s);
            g.Restore(state);
        }

        private void DrawCenteredVectorIcon(Graphics g, float r, float s)
        {
            using var pen = new Pen(GlyphColor, 2.1f * s)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };
            using var dotBrush = new SolidBrush(GlyphColor);

            switch (IconKind)
            {
                case MessageBoxIcon.Error:
                {
                    float arm = r * 0.34f;
                    g.DrawLine(pen, -arm, -arm, arm, arm);
                    g.DrawLine(pen, arm, -arm, -arm, arm);
                    break;
                }
                case MessageBoxIcon.Warning:
                {
                    float dotR = 1.35f * s;
                    g.DrawLine(pen, 0f, -r * 0.40f, 0f, r * 0.08f);
                    g.FillEllipse(dotBrush, -dotR, r * 0.38f - dotR, dotR * 2f, dotR * 2f);
                    break;
                }
                case MessageBoxIcon.Question:
                {
                    // 以文字輪廓真實墨跡邊界（GetBounds）反推中心並歸零，消除字型上下左右留白偏移
                    using var path = new GraphicsPath();
                    path.AddString("?", Font.FontFamily, (int)FontStyle.Bold, r * 1.32f, PointF.Empty, StringFormat.GenericTypographic);
                    RectangleF bounds = path.GetBounds();
                    if (bounds.Width > 0f && bounds.Height > 0f)
                    {
                        using var shift = new Matrix();
                        shift.Translate(-(bounds.Left + bounds.Width / 2f), -(bounds.Top + bounds.Height / 2f));
                        path.Transform(shift);
                        g.FillPath(dotBrush, path);
                    }
                    break;
                }
                default:
                {
                    float dotR = 1.35f * s;
                    g.FillEllipse(dotBrush, -dotR, -r * 0.38f - dotR, dotR * 2f, dotR * 2f);
                    g.DrawLine(pen, 0f, -r * 0.08f, 0f, r * 0.40f);
                    break;
                }
            }
        }
    }

    private sealed class M3MessageBoxForm : Form
    {
        private const double MaxScrimOpacity = 0.28;
        private static readonly Color CopySuccessBg = Color.FromArgb(220, 252, 231);     // #DCFCE7
        private static readonly Color CopySuccessFg = Color.FromArgb(4, 120, 87);        // #047857

        private readonly string _normalizedText;
        private readonly MessageBoxButtons _buttons;
        private readonly DialogResult _acceptResult;
        private readonly DialogResult _cancelResult;

        private readonly TableLayoutPanel _shellLayout;
        private readonly Panel _headerPanel;
        private readonly TableLayoutPanel _headerGrid;
        private readonly M3AnimatedBadge _iconBadge;
        private readonly Label _lblTitle;
        private readonly M3WindowButton _btnClose;
        private readonly M3Card _bodyCard;
        private readonly TextBox _tbMessage;
        private readonly TableLayoutPanel _footerGrid;
        private readonly M3Button _btnCopy;
        private readonly FlowLayoutPanel _actionsFlow;
        private readonly System.Windows.Forms.Timer _animTimer;
        private readonly System.Windows.Forms.Timer _copyHoldTimer;

        private M3ScrimOverlay? _scrim;
        private Form? _anchorOwner;
        private long _lastTimestamp;
        private Point _restLocation;
        private bool _isApplyingAnimPos;

        // 進場／離場動畫狀態
        private M3Spring _slideSpring;
        private float _enterFade;
        private bool _isEntering;
        private bool _isExiting;
        private float _exitProgress;
        private DialogResult _pendingResult;

        // 徽章彈跳與光環動畫狀態
        private float _badgeDelay;
        private M3Spring _badgeSpring;
        private float _badgeHalo;

        // 點擊外部果凍微晃狀態
        private bool _isShaking;
        private float _shakeElapsed;

        // 複製成功翠綠漸變回饋狀態
        private bool _copyHighlightActive;
        private float _copyHighlight;

        public M3MessageBoxForm(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            _normalizedText = text.ReplaceLineEndings();
            _buttons = buttons;
            (_acceptResult, _cancelResult) = GetDefaultResults(buttons);

            SuspendLayout();

            BackColor = M3Palette.Border;
            ControlBox = false;
            Font = M3Fonts.GetUi(9.5F);
            FormBorderStyle = FormBorderStyle.None;
            KeyPreview = true;
            Opacity = 0.0;
            Padding = new Padding(1);
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            Text = caption;

            _shellLayout = new TableLayoutPanel
            {
                BackColor = M3Palette.Surface,
                ColumnCount = 1,
                RowCount = 3,
                Dock = DockStyle.Fill,
                Margin = Padding.Empty
            };
            _shellLayout.SuspendLayout();
            _shellLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _shellLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            _shellLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _shellLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // 標題列
            _headerPanel = new Panel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = M3Palette.Card,
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                Padding = new Padding(12, 7, 12, 8)
            };
            _headerPanel.SuspendLayout();
            _headerPanel.Paint += (_, e) => M3Style.DrawBottomDivider(e.Graphics, _headerPanel);

            bool hasIcon = icon != MessageBoxIcon.None;
            _headerGrid = new TableLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Color.Transparent,
                ColumnCount = 3,
                RowCount = 1,
                Dock = DockStyle.Fill,
                Margin = Padding.Empty
            };
            _headerGrid.SuspendLayout();
            _headerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            _headerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _headerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            _headerGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var (badgeBg, glyphColor) = GetIconVisuals(icon);
            _iconBadge = new M3AnimatedBadge
            {
                Anchor = AnchorStyles.None,
                IconKind = icon,
                BadgeBackColor = badgeBg,
                GlyphColor = glyphColor,
                Margin = new Padding(0, 0, hasIcon ? 4 : 0, 0),
                Size = new Size(44, 44),
                Visible = hasIcon
            };

            _lblTitle = new Label
            {
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                AutoEllipsis = true,
                AutoSize = true,
                BackColor = Color.Transparent,
                Font = M3Fonts.GetUi(11.5F, FontStyle.Bold),
                ForeColor = M3Palette.TextPrimary,
                Margin = new Padding(hasIcon ? 0 : 4, 0, 8, 0),
                Text = string.IsNullOrWhiteSpace(caption) ? "提示" : caption,
                TextAlign = ContentAlignment.MiddleLeft
            };

            _btnClose = new M3WindowButton
            {
                Anchor = AnchorStyles.Right,
                Kind = M3WindowButtonKind.Close,
                Margin = Padding.Empty,
                Size = new Size(34, 34)
            };
            _btnClose.Click += (_, _) => BeginExit(_cancelResult);

            _headerGrid.Controls.Add(_iconBadge, 0, 0);
            _headerGrid.Controls.Add(_lblTitle, 1, 0);
            _headerGrid.Controls.Add(_btnClose, 2, 0);
            _headerPanel.Controls.Add(_headerGrid);

            // 內容卡片
            _bodyCard = new M3Card
            {
                CornerRadius = 16,
                Dock = DockStyle.Fill,
                Margin = new Padding(16, 14, 16, 4),
                Padding = new Padding(18, 14, 14, 14)
            };
            _bodyCard.SuspendLayout();

            _tbMessage = new TextBox
            {
                BackColor = M3Palette.Card,
                BorderStyle = BorderStyle.None,
                Dock = DockStyle.Fill,
                Font = M3Fonts.GetUi(9.75F),
                ForeColor = M3Palette.TextPrimary,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.None,
                TabStop = false,
                WordWrap = true,
                Text = _normalizedText
            };
            _bodyCard.Controls.Add(_tbMessage);

            // 底部操作列
            _footerGrid = new TableLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Color.Transparent,
                ColumnCount = 2,
                RowCount = 1,
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                Padding = new Padding(16, 10, 16, 14)
            };
            _footerGrid.SuspendLayout();
            _footerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            _footerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _footerGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            _btnCopy = new M3Button
            {
                Anchor = AnchorStyles.Left,
                ButtonStyle = M3ButtonStyle.NeutralTonal,
                Font = M3Fonts.GetUi(8.75F, FontStyle.Bold),
                Margin = Padding.Empty,
                Size = new Size(88, 36),
                Text = "複製訊息",
                Visible = !string.IsNullOrWhiteSpace(_normalizedText)
            };
            _btnCopy.Click += (_, _) => CopyMessageToClipboard();

            _copyHoldTimer = new System.Windows.Forms.Timer { Interval = 1400 };
            _copyHoldTimer.Tick += (_, _) =>
            {
                _copyHoldTimer.Stop();
                _copyHighlightActive = false;
                StartAnimation();
            };

            _actionsFlow = new FlowLayoutPanel
            {
                Anchor = AnchorStyles.Right,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Color.Transparent,
                FlowDirection = FlowDirection.RightToLeft,
                Margin = Padding.Empty,
                WrapContents = false
            };
            _actionsFlow.SuspendLayout();
            BuildActionButtons();

            _footerGrid.Controls.Add(_btnCopy, 0, 0);
            _footerGrid.Controls.Add(_actionsFlow, 1, 0);

            _shellLayout.Controls.Add(_headerPanel, 0, 0);
            _shellLayout.Controls.Add(_bodyCard, 0, 1);
            _shellLayout.Controls.Add(_footerGrid, 0, 2);
            Controls.Add(_shellLayout);

            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;

            _actionsFlow.ResumeLayout(false);
            _actionsFlow.PerformLayout();
            _footerGrid.ResumeLayout(false);
            _footerGrid.PerformLayout();
            _bodyCard.ResumeLayout(false);
            _headerGrid.ResumeLayout(false);
            _headerGrid.PerformLayout();
            _headerPanel.ResumeLayout(false);
            _headerPanel.PerformLayout();
            _shellLayout.ResumeLayout(false);
            _shellLayout.PerformLayout();
            ResumeLayout(false);

            _animTimer = new System.Windows.Forms.Timer { Interval = 15 };
            _animTimer.Tick += OnAnimationTick;

            this.EnableWindowDrag(_headerPanel, _headerGrid, _iconBadge, _lblTitle);
        }

        public void AttachScrim(M3ScrimOverlay? scrim, Form? anchorOwner)
        {
            _scrim = scrim;
            _anchorOwner = anchorOwner;
        }

        public void TriggerAttentionShake()
        {
            if (IsDisposed || _isExiting) return;
            _isShaking = true;
            _shakeElapsed = 0f;
            StartAnimation();
        }

        private void BuildActionButtons()
        {
            ReadOnlySpan<(string Label, DialogResult Result, M3ButtonStyle Style)> specs = _buttons switch
            {
                MessageBoxButtons.OKCancel =>
                [
                    ("確定", DialogResult.OK, M3ButtonStyle.Filled),
                    ("取消", DialogResult.Cancel, M3ButtonStyle.Outlined)
                ],
                MessageBoxButtons.YesNo =>
                [
                    ("是", DialogResult.Yes, M3ButtonStyle.Filled),
                    ("否", DialogResult.No, M3ButtonStyle.Outlined)
                ],
                MessageBoxButtons.YesNoCancel =>
                [
                    ("是", DialogResult.Yes, M3ButtonStyle.Filled),
                    ("否", DialogResult.No, M3ButtonStyle.NeutralTonal),
                    ("取消", DialogResult.Cancel, M3ButtonStyle.Outlined)
                ],
                MessageBoxButtons.RetryCancel =>
                [
                    ("重試", DialogResult.Retry, M3ButtonStyle.Filled),
                    ("取消", DialogResult.Cancel, M3ButtonStyle.Outlined)
                ],
                MessageBoxButtons.AbortRetryIgnore =>
                [
                    ("重試", DialogResult.Retry, M3ButtonStyle.Filled),
                    ("中止", DialogResult.Abort, M3ButtonStyle.Outlined),
                    ("略過", DialogResult.Ignore, M3ButtonStyle.NeutralTonal)
                ],
                _ =>
                [
                    ("確定", DialogResult.OK, M3ButtonStyle.Filled)
                ]
            };

            for (int i = 0; i < specs.Length; i++)
            {
                var (label, result, style) = specs[i];
                var btn = new M3Button
                {
                    ButtonStyle = style,
                    Font = M3Fonts.GetUi(9.5F, FontStyle.Bold),
                    Margin = new Padding(i == specs.Length - 1 ? 0 : 8, 0, 0, 0),
                    Size = new Size(92, 38),
                    Text = label
                };
                btn.Click += (_, _) => BeginExit(result);
                _actionsFlow.Controls.Add(btn);
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            this.ApplyRoundedWindow();
            AdjustDialogSize();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            AdjustDialogSize();
            ComputeRestLocation();

            _tbMessage.SelectionStart = 0;
            _tbMessage.SelectionLength = 0;
            ActiveControl = _actionsFlow.Controls.Count > 0 ? _actionsFlow.Controls[0] : null;

            // 啟動 M3 Expressive 彈簧浮現進場＋徽章彈跳光環
            _isEntering = true;
            _enterFade = 0f;
            _slideSpring.Snap(this.ScaleF(16f));
            _badgeDelay = 0.045f;
            _badgeSpring.Snap(0.42f);
            _badgeHalo = 0f;
            _iconBadge.ScaleFactor = 0.42f;
            _iconBadge.HaloProgress = 0f;

            ApplyAnimatedLocation(_restLocation.X, _restLocation.Y + (int)MathF.Round(_slideSpring.Value));
            StartAnimation();
        }

        protected override void OnLocationChanged(EventArgs e)
        {
            base.OnLocationChanged(e);
            // 使用者手動拖曳視窗時同步基準座標，確保後續晃動與離場從新位置銜接
            if (!_isApplyingAnimPos && !_isEntering && !_isExiting && !_isShaking)
                _restLocation = Location;
        }

        protected override void OnDpiChanged(DpiChangedEventArgs e)
        {
            base.OnDpiChanged(e);
            AdjustDialogSize();
            this.FitToWorkingArea();
            _restLocation = Location;
            Invalidate(true);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (_isExiting) return;

            if (e.Control && e.KeyCode == Keys.C && _tbMessage.SelectionLength == 0)
            {
                CopyMessageToClipboard();
                e.Handled = true;
                return;
            }

            if (e.KeyCode == Keys.Escape)
            {
                BeginExit(_cancelResult);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Enter)
            {
                BeginExit(_acceptResult);
                e.Handled = true;
            }
        }

        private void StartAnimation()
        {
            if (IsDisposed) return;
            if (!_animTimer.Enabled)
            {
                _lastTimestamp = Stopwatch.GetTimestamp();
                _animTimer.Start();
            }
        }

        private void OnAnimationTick(object? sender, EventArgs e)
        {
            if (IsDisposed)
            {
                _animTimer.Stop();
                return;
            }

            float dt = M3Anim.StepDelta(ref _lastTimestamp);
            bool keepRunning = false;

            float offsetX = 0f;
            float offsetY = 0f;

            // 1. 離場淡出微降
            if (_isExiting)
            {
                _exitProgress = Math.Min(1f, _exitProgress + dt / 0.11f);
                float easeIn = _exitProgress * _exitProgress;
                double opacity = Math.Clamp(1.0 - easeIn, 0.0, 1.0);
                Opacity = opacity;
                if (_scrim is { IsDisposed: false })
                    _scrim.Opacity = opacity * MaxScrimOpacity;

                offsetY = this.ScaleF(10f) * easeIn;
                ApplyAnimatedLocation(_restLocation.X, _restLocation.Y + (int)MathF.Round(offsetY));

                if (_exitProgress >= 1f)
                {
                    _animTimer.Stop();
                    DialogResult = _pendingResult;
                    Close();
                }
                return;
            }

            // 2. 進場彈簧浮現＋柔霧遮罩淡入
            if (_isEntering)
            {
                bool springMoving = _slideSpring.Step(0f, stiffness: 360f, damping: 24f, dt, posEpsilon: 0.15f, velEpsilon: 0.4f);
                _enterFade = Math.Min(1f, _enterFade + dt / 0.17f);
                float fadeEase = 1f - MathF.Pow(1f - _enterFade, 3f);

                Opacity = fadeEase;
                if (_scrim is { IsDisposed: false })
                    _scrim.Opacity = fadeEase * MaxScrimOpacity;

                offsetY = _slideSpring.Value;

                if (springMoving || _enterFade < 1f)
                    keepRunning = true;
                else
                    _isEntering = false;
            }

            // 3. 左上角徽章彈簧彈入＋光環擴散
            if (_iconBadge.Visible)
            {
                if (_badgeDelay > 0f)
                {
                    _badgeDelay = Math.Max(0f, _badgeDelay - dt);
                    keepRunning = true;
                }
                else
                {
                    bool badgeMoving = _badgeSpring.Step(1f, stiffness: 420f, damping: 20f, dt, posEpsilon: 0.002f, velEpsilon: 0.008f);
                    bool haloMoving = _badgeHalo < 1f;
                    if (haloMoving)
                        _badgeHalo = Math.Min(1f, _badgeHalo + dt / 0.46f);

                    if (badgeMoving || haloMoving)
                    {
                        _iconBadge.ScaleFactor = _badgeSpring.Value;
                        _iconBadge.HaloProgress = _badgeHalo;
                        _iconBadge.Invalidate();
                        keepRunning = true;
                    }
                    else if (_iconBadge.ScaleFactor != 1f || _iconBadge.HaloProgress < 1f)
                    {
                        _iconBadge.ScaleFactor = 1f;
                        _iconBadge.HaloProgress = 1f;
                        _iconBadge.Invalidate();
                    }
                }
            }

            // 4. 點擊遮罩外部時的果凍微晃回饋
            if (_isShaking)
            {
                _shakeElapsed += dt;
                const float shakeDuration = 0.32f;
                if (_shakeElapsed < shakeDuration)
                {
                    float t = _shakeElapsed / shakeDuration;
                    offsetX = MathF.Sin(t * MathF.PI * 4.5f) * MathF.Exp(-4.5f * t) * this.ScaleF(7.5f);
                    keepRunning = true;
                }
                else
                {
                    _isShaking = false;
                    offsetX = 0f;
                }
            }

            if (_isEntering || _isShaking || Location != _restLocation)
            {
                ApplyAnimatedLocation(
                    _restLocation.X + (int)MathF.Round(offsetX),
                    _restLocation.Y + (int)MathF.Round(offsetY));
            }

            // 5. 「複製訊息」按鈕翠綠平滑漸變回饋
            float targetCopy = _copyHighlightActive ? 1f : 0f;
            float copySpeed = _copyHighlightActive ? 18f : 10f;
            bool copyMoving = M3Anim.StepExp(ref _copyHighlight, targetCopy, copySpeed, dt);
            if (copyMoving || _copyHighlight > 0.005f || !_btnCopy.CustomFillColor.IsEmpty)
            {
                if (_copyHighlight <= 0.005f && !_copyHighlightActive)
                {
                    _btnCopy.CustomFillColor = Color.Empty;
                    _btnCopy.CustomTextColor = Color.Empty;
                    _btnCopy.Text = "複製訊息";
                }
                else
                {
                    _btnCopy.CustomFillColor = M3Palette.NeutralTonal.Blend(CopySuccessBg, _copyHighlight);
                    _btnCopy.CustomTextColor = M3Palette.TextPrimary.Blend(CopySuccessFg, _copyHighlight);
                }

                if (copyMoving)
                    keepRunning = true;
            }

            if (!keepRunning)
                _animTimer.Stop();
        }

        private void ApplyAnimatedLocation(int x, int y)
        {
            if (Location.X == x && Location.Y == y) return;
            _isApplyingAnimPos = true;
            try
            {
                Location = new Point(x, y);
            }
            finally
            {
                _isApplyingAnimPos = false;
            }
        }

        private void BeginExit(DialogResult result)
        {
            if (_isExiting || IsDisposed) return;

            _pendingResult = result;
            _isExiting = true;
            _isEntering = false;
            _isShaking = false;
            _exitProgress = 0f;
            _restLocation = Location;
            _actionsFlow.Enabled = false;
            _btnClose.Enabled = false;
            StartAnimation();
        }

        /// <summary>依據實際換行後文字尺寸與螢幕工作區動態計算視窗寬高，必要時自動啟用垂直捲軸。</summary>
        private void AdjustDialogSize()
        {
            if (IsDisposed) return;

            Form? refForm = _anchorOwner is { IsDisposed: false } ? _anchorOwner : Owner;
            Rectangle workArea = refForm is { IsDisposed: false }
                ? Screen.FromControl(refForm).WorkingArea
                : Screen.FromPoint(Cursor.Position).WorkingArea;

            int footerMinW = (_btnCopy.Visible ? _btnCopy.Width : 0) + _actionsFlow.GetPreferredSize(Size.Empty).Width + this.ScalePx(56);
            int minW = Math.Max(this.ScalePx(400), footerMinW);
            int maxW = Math.Max(minW, Math.Min(this.ScalePx(640), workArea.Width - this.ScalePx(48)));
            int chromeW = this.ScalePx(16 + 16 + 18 + 14 + 2);
            int scrollbarW = SystemInformation.VerticalScrollBarWidth;

            Size singleLine = TextRenderer.MeasureText(
                _normalizedText,
                _tbMessage.Font,
                new Size(int.MaxValue, int.MaxValue),
                TextFormatFlags.TextBoxControl);

            int targetW = Math.Clamp(singleLine.Width + chromeW + this.ScalePx(16), minW, maxW);
            int textAvailW = Math.Max(this.ScalePx(200), targetW - chromeW);

            Size wrapped = MeasureWrappedText(_normalizedText, _tbMessage.Font, textAvailW);

            int headerH = Math.Max(_headerPanel.GetPreferredSize(Size.Empty).Height, this.ScalePx(58));
            int footerH = Math.Max(_footerGrid.GetPreferredSize(Size.Empty).Height, this.ScalePx(66));
            int bodyChromeH = _bodyCard.Margin.Vertical + _bodyCard.Padding.Vertical + Padding.Vertical;
            int minBodyTextH = this.ScalePx(44);
            int maxDialogH = Math.Max(this.ScalePx(260), Math.Min(this.ScalePx(560), workArea.Height - this.ScalePx(64)));
            int maxBodyTextH = Math.Max(minBodyTextH, maxDialogH - headerH - footerH - bodyChromeH);

            int neededTextH = wrapped.Height + this.ScalePx(14);
            bool needScroll = neededTextH > maxBodyTextH;

            if (needScroll)
            {
                targetW = maxW;
                textAvailW = Math.Max(this.ScalePx(200), targetW - chromeW - scrollbarW);
                wrapped = MeasureWrappedText(_normalizedText, _tbMessage.Font, textAvailW);
                neededTextH = wrapped.Height + this.ScalePx(14);
                needScroll = neededTextH > maxBodyTextH;
            }

            _tbMessage.ScrollBars = needScroll ? ScrollBars.Vertical : ScrollBars.None;
            int finalTextH = Math.Clamp(neededTextH, minBodyTextH, maxBodyTextH);
            ClientSize = new Size(targetW, headerH + footerH + bodyChromeH + finalTextH);

            // 二次校驗：透過原生 EDIT 控制項實際換行行數反推高度，徹底杜絕 CJK／超長無空白網址底部裁切
            if (_tbMessage.IsHandleCreated && _normalizedText.Length > 0)
            {
                PerformLayout();
                int actualLines = _tbMessage.GetLineFromCharIndex(_tbMessage.TextLength) + 1;
                int actualNeededH = actualLines * _tbMessage.Font.Height + this.ScalePx(12);
                if (actualNeededH > _tbMessage.ClientSize.Height)
                {
                    if (actualNeededH <= maxBodyTextH)
                    {
                        _tbMessage.ScrollBars = ScrollBars.None;
                        ClientSize = new Size(targetW, headerH + footerH + bodyChromeH + actualNeededH);
                    }
                    else
                    {
                        _tbMessage.ScrollBars = ScrollBars.Vertical;
                        ClientSize = new Size(maxW, headerH + footerH + bodyChromeH + maxBodyTextH);
                    }
                }
            }
        }

        private static Size MeasureWrappedText(string text, Font font, int maxWidth)
        {
            if (string.IsNullOrEmpty(text))
                return new Size(0, font.Height);

            Size size = TextRenderer.MeasureText(
                text,
                font,
                new Size(maxWidth, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPadding);

            int extraLines = text.EndsWith("\r\n", StringComparison.Ordinal) ? 1 : 0;
            return new Size(size.Width, size.Height + extraLines * font.Height);
        }

        private void ComputeRestLocation()
        {
            Form? refForm = _anchorOwner is { IsDisposed: false } ? _anchorOwner : Owner;
            if (refForm is { IsDisposed: false })
            {
                Location = new Point(
                    refForm.Left + (refForm.Width - Width) / 2,
                    refForm.Top + (refForm.Height - Height) / 2);
                this.ClampToWorkingArea();
            }
            else
            {
                this.FitToWorkingArea(recenter: true);
            }
            _restLocation = Location;
        }

        private void CopyMessageToClipboard()
        {
            if (string.IsNullOrEmpty(_normalizedText)) return;
            try
            {
                Clipboard.SetText(_normalizedText);
                _btnCopy.Text = "已複製";
                _copyHighlightActive = true;
                _copyHoldTimer.Stop();
                _copyHoldTimer.Start();
                StartAnimation();
            }
            catch
            {
                // 剪貼簿暫時被其他程式佔用時安靜略過
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _animTimer.Stop();
                _animTimer.Dispose();
                _copyHoldTimer.Stop();
                _copyHoldTimer.Dispose();
            }
            base.Dispose(disposing);
        }

        private static (DialogResult Accept, DialogResult Cancel) GetDefaultResults(MessageBoxButtons buttons) =>
            buttons switch
            {
                MessageBoxButtons.OKCancel => (DialogResult.OK, DialogResult.Cancel),
                MessageBoxButtons.YesNo => (DialogResult.Yes, DialogResult.No),
                MessageBoxButtons.YesNoCancel => (DialogResult.Yes, DialogResult.Cancel),
                MessageBoxButtons.RetryCancel => (DialogResult.Retry, DialogResult.Cancel),
                MessageBoxButtons.AbortRetryIgnore => (DialogResult.Retry, DialogResult.Abort),
                _ => (DialogResult.OK, DialogResult.OK)
            };

        private static (Color BadgeBg, Color GlyphColor) GetIconVisuals(MessageBoxIcon icon) =>
            icon switch
            {
                MessageBoxIcon.Error => (M3Palette.PrimaryTonal, M3Palette.Primary),
                MessageBoxIcon.Warning => (Color.FromArgb(254, 243, 199), Color.FromArgb(217, 119, 6)),
                MessageBoxIcon.Question => (Color.FromArgb(239, 246, 255), Color.FromArgb(37, 99, 235)),
                _ => (M3Palette.PrimaryTonal, M3Palette.Primary)
            };
    }
}
