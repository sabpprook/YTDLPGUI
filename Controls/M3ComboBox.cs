using System.ComponentModel;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace YTDLPGUI.Controls;

/// <summary>
/// M3 Expressive 下拉選單：
/// 支援 180° 平滑旋轉箭頭、選項切換微捲動、點擊漣漪，以及自繪非焦點圓角彈出清單。
/// </summary>
[ToolboxItem(true)]
[DefaultProperty(nameof(ComboItems))]
[DefaultEvent(nameof(SelectedIndexChanged))]
public class M3ComboBox : M3AnimatedControl
{
    private readonly List<string> _items = [];

    private bool _hovered;
    private float _hoverAmount;
    private bool _isOpen;
    private M3Spring _openSpring;
    private long _lastClosedTick;

    private string _prevText = string.Empty;
    private int _swapDirection;
    private float _swapProgress = 1f;

    private PointF _rippleOrigin;
    private float _rippleProgress = 1f;
    private bool _rippleActive;

    private M3DropDownPopup? _popup;
    private Font? _menuRegularFont;
    private Font? _menuBoldFont;

    public event EventHandler? SelectedIndexChanged;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsDropDownOpen => _isOpen;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IReadOnlyList<string> Items => _items;

    [Category("M3 Expressive"), Description("下拉選單項目清單。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string[] ComboItems
    {
        get => [.. _items];
        set => SetItems(value ?? []);
    }

    [Category("M3 Expressive"), Description("目前選取的項目索引。"), DefaultValue(-1)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int SelectedIndex
    {
        get;
        set
        {
            if (value < -1 || value >= _items.Count || value == field) return;
            int oldIndex = field;
            string oldText = Text;
            field = value;
            Text = field >= 0 ? _items[field] : string.Empty;

            if (IsHandleCreated && !DesignMode && EnableAnimation && oldIndex >= 0 && !string.IsNullOrEmpty(oldText) && oldText != Text)
            {
                _prevText = oldText;
                _swapDirection = field > oldIndex ? 1 : -1;
                _swapProgress = 0f;
                StartAnimation();
            }
            else
            {
                _swapProgress = 1f;
                _prevText = string.Empty;
            }

            SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
            Invalidate();
        }
    } = -1;

    [Category("M3 Expressive"), Description("未選取任何項目時顯示的提示文字。"), DefaultValue("")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string PlaceholderText
    {
        get;
        set { field = value ?? string.Empty; Invalidate(); }
    } = string.Empty;

    [Category("M3 Expressive"), Description("下拉選單外框圓角半徑 (px)。"), DefaultValue(12)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int CornerRadius
    {
        get;
        set { field = Math.Max(0, value); Invalidate(); }
    } = 12;

    [Category("M3 Expressive"), Description("展開選單每一列的高度 (px)。"), DefaultValue(38)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int DropDownItemHeight
    {
        get;
        set => field = Math.Max(24, value);
    } = 38;

    [Category("M3 Expressive"), Description("下拉清單同時顯示的最大項目數（0 代表不限制，超過時支援滾輪捲動）。"), DefaultValue(0)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int MaxDropDownItems
    {
        get;
        set => field = Math.Max(0, value);
    } = 0;

    [Category("M3 Expressive"), Description("輸入框背景底色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color FillColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.InputBg;
    private bool ShouldSerializeFillColor() => FillColor != M3Palette.InputBg;
    private void ResetFillColor() => FillColor = M3Palette.InputBg;

    [Category("M3 Expressive"), Description("文字顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color TextColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.TextPrimary;
    private bool ShouldSerializeTextColor() => TextColor != M3Palette.TextPrimary;
    private void ResetTextColor() => TextColor = M3Palette.TextPrimary;

    [Category("M3 Expressive"), Description("未選取時的佔位提示文字顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color PlaceholderColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.TextDisabled;
    private bool ShouldSerializePlaceholderColor() => PlaceholderColor != M3Palette.TextDisabled;
    private void ResetPlaceholderColor() => PlaceholderColor = M3Palette.TextDisabled;

    [Category("M3 Expressive"), Description("預設外框顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color BorderColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.Border;
    private bool ShouldSerializeBorderColor() => BorderColor != M3Palette.Border;
    private void ResetBorderColor() => BorderColor = M3Palette.Border;

    [Category("M3 Expressive"), Description("展開時的外框與箭頭強調色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color ActiveBorderColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.Primary;
    private bool ShouldSerializeActiveBorderColor() => ActiveBorderColor != M3Palette.Primary;
    private void ResetActiveBorderColor() => ActiveBorderColor = M3Palette.Primary;

    protected override Size DefaultSize => new(280, 40);
    protected override Size DefaultMinimumSize => new(100, 36);

    public M3ComboBox() : base(supportsTransparent: true, timerIntervalMs: 15)
    {
        Font = M3Palette.CreateFont(9.5F, FontStyle.Bold);
        Cursor = Cursors.Hand;
    }

    protected override void OnEnableAnimationChanged()
    {
        if (!EnableAnimation)
        {
            _openSpring.Snap(_isOpen ? 1f : 0f);
            _hoverAmount = _hovered && Enabled ? 1f : 0f;
            _swapProgress = 1f;
            _prevText = string.Empty;
            _rippleActive = false;
        }
        base.OnEnableAnimationChanged();
    }

    protected override bool HasPendingAnimation() =>
        EnableAnimation &&
        (Math.Abs(_openSpring.Value - (_isOpen ? 1f : 0f)) > 0.002f ||
         Math.Abs(_openSpring.Velocity) > 0.01f ||
         _swapProgress < 1f ||
         _rippleActive);

    protected override bool StepAnimation(float dt)
    {
        bool keepRunning = _openSpring.Step(_isOpen ? 1f : 0f, stiffness: 320f, damping: 26f, dt, posEpsilon: 0.002f);
        keepRunning |= M3Anim.StepExp(ref _hoverAmount, _hovered && Enabled ? 1f : 0f, speed: 18f, dt);

        if (_swapProgress < 1f)
        {
            _swapProgress = Math.Min(1f, _swapProgress + dt / 0.18f);
            if (_swapProgress < 1f)
                keepRunning = true;
            else
                _prevText = string.Empty;
        }

        if (_rippleActive)
        {
            _rippleProgress += dt / 0.38f;
            if (_rippleProgress >= 1f)
            {
                _rippleProgress = 1f;
                _rippleActive = false;
            }
            else
            {
                keepRunning = true;
            }
        }

        return keepRunning;
    }

    protected override void RescaleConstantsForDpi(int deviceDpiOld, int deviceDpiNew)
    {
        base.RescaleConstantsForDpi(deviceDpiOld, deviceDpiNew);
        MinimumSize = new Size(this.ScalePx(100), this.ScalePx(36));
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (_popup is not null)
            {
                _popup.ClosePopup();
                _popup.Dispose();
                _popup = null;
            }
            DisposeMenuFonts();
        }
        base.Dispose(disposing);
    }

    private void DisposeMenuFonts()
    {
        _menuRegularFont?.Dispose();
        _menuRegularFont = null;
        _menuBoldFont?.Dispose();
        _menuBoldFont = null;
    }

    private (Font Regular, Font Bold) GetMenuFonts()
    {
        _menuRegularFont ??= new Font(Font.FontFamily, Font.Size, FontStyle.Regular, Font.Unit);
        _menuBoldFont ??= new Font(Font.FontFamily, Font.Size, FontStyle.Bold, Font.Unit);
        return (_menuRegularFont, _menuBoldFont);
    }

    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        DisposeMenuFonts();
        Invalidate();
    }

    public override Size GetPreferredSize(Size proposedSize) =>
        DesignMode ? Size : new(Math.Max(Width, MinimumSize.Width), Math.Max(Height, MinimumSize.Height));

    public void SetItems(IEnumerable<string> items)
    {
        _items.Clear();
        _items.AddRange(items);
        if (_items.Count > 0 && SelectedIndex < 0)
            SelectedIndex = 0;
        else if (SelectedIndex >= _items.Count)
            SelectedIndex = _items.Count - 1;
        Invalidate();
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        if (!Enabled) return;
        _hovered = true;
        if (EnableAnimation) StartAnimation();
        else { _hoverAmount = 1f; Invalidate(); }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hovered = false;
        if (EnableAnimation) StartAnimation();
        else { _hoverAmount = 0f; Invalidate(); }
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        Cursor = Enabled ? Cursors.Hand : Cursors.Default;
        if (!Enabled)
        {
            _hovered = false;
            _hoverAmount = 0f;
            _popup?.ClosePopup();
        }
        Invalidate();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (!Enabled || e.Button != MouseButtons.Left || _items.Count == 0) return;

        if (EnableAnimation)
        {
            _rippleOrigin = new PointF(e.X, e.Y);
            _rippleProgress = 0f;
            _rippleActive = true;
            StartAnimation();
        }

        if (_popup is { IsShowing: true })
        {
            _popup.ClosePopup();
            return;
        }

        // 點擊自身收回選單時，透過時間門檻防止同一次點擊立刻重新展開
        if (Environment.TickCount64 - _lastClosedTick < 200)
            return;

        ShowDropDown();
    }

    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        _popup?.ClosePopup();
        DisposeMenuFonts();
        base.OnDpiChangedAfterParent(e);
    }

    private void ShowDropDown()
    {
        if (_popup is null || _popup.IsDisposed)
        {
            _popup = new M3DropDownPopup(this);
            _popup.ItemSelected += idx => SelectedIndex = idx;
            _popup.PopupClosed += () =>
            {
                _isOpen = false;
                _lastClosedTick = Environment.TickCount64;
                if (EnableAnimation) StartAnimation();
                else _openSpring.Snap(0f);
                Invalidate();
            };
        }

        var (regularFont, boldFont) = GetMenuFonts();
        _isOpen = true;
        if (EnableAnimation) StartAnimation();
        else _openSpring.Snap(1f);
        Invalidate();

        _popup.ShowFor(
            _items,
            SelectedIndex,
            regularFont,
            boldFont,
            ActiveBorderColor,
            TextColor,
            this.ScalePx(DropDownItemHeight),
            MaxDropDownItems,
            this.DpiScale,
            EnableAnimation);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        float s = this.DpiScale;
        bool animateNow = EnableAnimation && !DesignMode;
        float open = animateNow ? Math.Clamp(_openSpring.Value, 0f, 1f) : (_isOpen ? 1f : 0f);
        float hover = DesignMode ? 0f : _hoverAmount;

        float inset = 1.0f * s;
        var rect = new RectangleF(inset, inset, Width - inset * 2f - 1f, Height - inset * 2f - 1f);
        if (rect.Width <= 4f || rect.Height <= 4f) return;

        Color fill = Enabled
            ? M3Palette.Blend(FillColor, Color.White, Math.Max(hover * 0.35f, open * 0.65f))
            : M3Palette.NeutralTonal;

        Color restBorder = M3Palette.Blend(BorderColor, M3Palette.BorderHover, hover);
        Color border = Enabled ? M3Palette.Blend(restBorder, ActiveBorderColor, open) : BorderColor;
        float borderW = (1.0f + 0.35f * open) * s;

        using var path = M3Palette.CreateRoundedRect(rect, CornerRadius * s);
        using (var fillBrush = new SolidBrush(fill))
        {
            g.FillPath(fillBrush, path);
        }

        if (_rippleActive && animateNow)
        {
            var clipState = g.Save();
            g.SetClip(path);
            float easeR = 1f - MathF.Pow(1f - _rippleProgress, 2.2f);
            float maxR = MathF.Max(rect.Width, rect.Height) * 0.85f;
            float r = maxR * easeR;
            int alpha = Math.Clamp((int)(MathF.Pow(1f - _rippleProgress, 1.8f) * 34f), 0, 255);
            if (alpha > 0 && r > 0.5f)
            {
                using var rippleBrush = new SolidBrush(Color.FromArgb(alpha, ActiveBorderColor));
                g.FillEllipse(rippleBrush, _rippleOrigin.X - r, _rippleOrigin.Y - r, r * 2f, r * 2f);
            }
            g.Restore(clipState);
        }

        using (var pen = new Pen(border, borderW))
        {
            g.DrawPath(pen, path);
        }

        // 選項文字（含切換微捲動淡入淡出與佔位提示）
        bool showPlaceholder = string.IsNullOrEmpty(Text) && !string.IsNullOrEmpty(PlaceholderText);
        Color fg = !Enabled
            ? M3Palette.TextDisabled
            : (showPlaceholder ? PlaceholderColor : TextColor);
        string displayText = showPlaceholder ? PlaceholderText : Text;

        var sf = M3Palette.GetTypographicFormat(ellipsis: true);
        float leftPad = rect.X + 13f * s;
        var textArea = new RectangleF(leftPad, rect.Top + 1f * s, Math.Max(0f, rect.Right - leftPad - 28f * s), Math.Max(1f, rect.Height - 2f * s));

        if (_swapProgress < 1f && !string.IsNullOrEmpty(_prevText) && animateNow)
        {
            var textClip = g.Save();
            g.SetClip(textArea);

            float ease = 1f - MathF.Pow(1f - _swapProgress, 3f);
            float travel = 9f * s;
            int oldAlpha = Math.Clamp((int)((1f - ease) * 255f), 0, 255);
            int newAlpha = Math.Clamp((int)(ease * 255f), 0, 255);

            var oldRect = new RectangleF(textArea.X, textArea.Y - _swapDirection * travel * ease, textArea.Width, textArea.Height);
            var newRect = new RectangleF(textArea.X, textArea.Y + _swapDirection * travel * (1f - ease), textArea.Width, textArea.Height);

            if (oldAlpha > 0)
            {
                using var oldBrush = new SolidBrush(Color.FromArgb(oldAlpha, fg));
                g.DrawString(_prevText, Font, oldBrush, oldRect, sf);
            }
            if (newAlpha > 0)
            {
                using var newBrush = new SolidBrush(Color.FromArgb(newAlpha, fg));
                g.DrawString(displayText, Font, newBrush, newRect, sf);
            }

            g.Restore(textClip);
        }
        else
        {
            using var textBrush = new SolidBrush(fg);
            g.DrawString(displayText, Font, textBrush, textArea, sf);
        }

        // 右側 180° 平滑旋轉箭頭
        float cx = rect.Right - 16f * s;
        float cy = rect.Top + rect.Height / 2f;
        Color chevronColor = Enabled
            ? M3Palette.Blend(M3Palette.TextSecondary, ActiveBorderColor, open)
            : M3Palette.TextDisabled;

        var arrowState = g.Save();
        g.TranslateTransform(cx, cy);
        g.RotateTransform((animateNow ? _openSpring.Value : (_isOpen ? 1f : 0f)) * 180f);
        using (var chevronPen = new Pen(chevronColor, 1.8f * s)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        })
        {
            g.DrawLines(chevronPen,
            [
                new PointF(-4.5f * s, -2f * s),
                new PointF(0f, 2.5f * s),
                new PointF(4.5f * s, -2f * s)
            ]);
        }
        g.Restore(arrowState);
    }

    /// <summary>
    /// 自繪非焦點 M3 下拉彈出選單：
    /// 採用 WS_POPUP + WS_EX_NOACTIVATE 避免搶奪主視窗／模態視窗焦點，並透過 IMessageFilter 處理外部點擊、滾輪與鍵盤操作。
    /// </summary>
    private sealed class M3DropDownPopup : Control, IMessageFilter
    {
        private const int WM_MOUSEACTIVATE = 0x0021;
        private const int MA_NOACTIVATE = 3;
        private const int WM_LBUTTONDOWN = 0x0201;
        private const int WM_RBUTTONDOWN = 0x0204;
        private const int WM_MBUTTONDOWN = 0x0207;
        private const int WM_NCLBUTTONDOWN = 0x00A1;
        private const int WM_NCRBUTTONDOWN = 0x00A4;
        private const int WM_MOUSEWHEEL = 0x020A;
        private const int WM_KEYDOWN = 0x0100;

        private readonly M3ComboBox _owner;
        private readonly System.Windows.Forms.Timer _animTimer;
        private long _lastTimestamp;

        private IReadOnlyList<string> _items = [];
        private int _selectedIndex = -1;
        private int _hoveredIndex = -1;
        private int _visibleCount;
        private int _scrollOffset;
        private Font _regularFont = SystemFonts.DefaultFont;
        private Font _boldFont = SystemFonts.DefaultFont;
        private Color _accentColor = M3Palette.Primary;
        private Color _textColor = M3Palette.TextPrimary;
        private int _itemHeight = 38;
        private int _padY = 6;
        private float _dpiScale = 1f;
        private bool _enableAnimation = true;

        private float _enterProgress = 1f;
        private int _targetX;
        private int _targetY;
        private int _slideStartOffset;

        private float _hoverPos;
        private float _hoverAlpha;
        private bool _hoverInitialized;

        private bool _isShowing;
        private bool _filterRegistered;
        private Form? _ownerForm;

        public bool IsShowing => _isShowing;
        public event Action<int>? ItemSelected;
        public event Action? PopupClosed;

        public M3DropDownPopup(M3ComboBox owner)
        {
            _owner = owner;
            SetTopLevel(true);
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            Visible = false;
            BackColor = M3Palette.Card;
            Cursor = Cursors.Hand;

            _animTimer = new System.Windows.Forms.Timer { Interval = 15 };
            _animTimer.Tick += OnAnimationTick;
        }

        protected override CreateParams CreateParams
        {
            get
            {
                const int WS_POPUP = unchecked((int)0x80000000);
                const int WS_EX_TOPMOST = 0x00000008;
                const int WS_EX_TOOLWINDOW = 0x00000080;
                const int WS_EX_NOACTIVATE = 0x08000000;
                const int WS_EX_LAYERED = 0x00080000;
                var cp = base.CreateParams;
                cp.Style = WS_POPUP;
                cp.ExStyle |= WS_EX_TOPMOST | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE | WS_EX_LAYERED;
                return cp;
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_MOUSEACTIVATE)
            {
                m.Result = (nint)MA_NOACTIVATE;
                return;
            }
            base.WndProc(ref m);
        }

        public void ShowFor(
            IReadOnlyList<string> items,
            int selectedIndex,
            Font regularFont,
            Font boldFont,
            Color accentColor,
            Color textColor,
            int itemHeight,
            int maxDropDownItems,
            float dpiScale,
            bool enableAnimation)
        {
            if (IsDisposed || items.Count == 0 || !_owner.IsHandleCreated) return;

            _items = items;
            _selectedIndex = selectedIndex;
            _hoveredIndex = selectedIndex;
            _visibleCount = maxDropDownItems > 0 ? Math.Min(items.Count, maxDropDownItems) : items.Count;
            _scrollOffset = selectedIndex >= 0
                ? Math.Clamp(selectedIndex - _visibleCount / 2, 0, Math.Max(0, items.Count - _visibleCount))
                : 0;
            _hoverPos = selectedIndex >= 0 ? selectedIndex - _scrollOffset : 0f;
            _hoverAlpha = selectedIndex >= 0 ? 1f : 0f;
            _hoverInitialized = selectedIndex >= 0;
            _regularFont = regularFont;
            _boldFont = boldFont;
            _accentColor = accentColor;
            _textColor = textColor;
            _itemHeight = itemHeight;
            _dpiScale = dpiScale;
            _enableAnimation = enableAnimation;
            _padY = (int)MathF.Round(6f * dpiScale);

            int menuW = _owner.Width;
            int menuH = _visibleCount * _itemHeight + _padY * 2;

            Point below = _owner.PointToScreen(new Point(0, _owner.Height + (int)MathF.Round(5f * dpiScale)));
            Point above = _owner.PointToScreen(new Point(0, -menuH - (int)MathF.Round(5f * dpiScale)));
            Rectangle wa = Screen.FromControl(_owner).WorkingArea;

            bool openUpward = below.Y + menuH > wa.Bottom - 6 && above.Y >= wa.Top + 6;
            _targetX = Math.Clamp(below.X, wa.Left + 4, Math.Max(wa.Left + 4, wa.Right - menuW - 4));
            _targetY = openUpward ? above.Y : Math.Clamp(below.Y, wa.Top + 4, Math.Max(wa.Top + 4, wa.Bottom - menuH - 4));
            _slideStartOffset = (int)MathF.Round((openUpward ? 8f : -8f) * dpiScale);

            if (!IsHandleCreated)
                CreateHandle();

            Size = new Size(menuW, menuH);
            M3Style.ApplyRoundedWindow(Handle);

            _enterProgress = enableAnimation ? 0f : 1f;
            _isShowing = true;
            Visible = true;

            M3Style.SetWindowAlpha(Handle, enableAnimation ? (byte)0 : (byte)255);
            M3Style.ShowTopMostNoActivate(Handle, _targetX, _targetY + (enableAnimation ? _slideStartOffset : 0), menuW, menuH);

            AttachDismissHooks();
            if (enableAnimation) StartAnimation();
            Invalidate();
        }

        public void ClosePopup()
        {
            if (!_isShowing) return;
            _isShowing = false;
            _animTimer.Stop();
            DetachDismissHooks();

            if (IsHandleCreated && !IsDisposed)
            {
                M3Style.HideNoActivate(Handle);
                Visible = false;
            }

            PopupClosed?.Invoke();
        }

        private void AttachDismissHooks()
        {
            if (!_filterRegistered)
            {
                Application.AddMessageFilter(this);
                _filterRegistered = true;
            }

            _ownerForm = _owner.FindForm();
            if (_ownerForm is not null)
            {
                _ownerForm.Deactivate += OnOwnerDismiss;
                _ownerForm.Move += OnOwnerDismiss;
                _ownerForm.Resize += OnOwnerDismiss;
                _ownerForm.FormClosing += OnOwnerFormClosing;
            }
        }

        private void DetachDismissHooks()
        {
            if (_filterRegistered)
            {
                Application.RemoveMessageFilter(this);
                _filterRegistered = false;
            }

            if (_ownerForm is not null)
            {
                _ownerForm.Deactivate -= OnOwnerDismiss;
                _ownerForm.Move -= OnOwnerDismiss;
                _ownerForm.Resize -= OnOwnerDismiss;
                _ownerForm.FormClosing -= OnOwnerFormClosing;
                _ownerForm = null;
            }
        }

        private void OnOwnerDismiss(object? sender, EventArgs e) => ClosePopup();
        private void OnOwnerFormClosing(object? sender, FormClosingEventArgs e) => ClosePopup();

        private void EnsureItemVisible(int idx)
        {
            if (idx < 0 || _visibleCount >= _items.Count) return;
            if (idx < _scrollOffset)
                _scrollOffset = idx;
            else if (idx >= _scrollOffset + _visibleCount)
                _scrollOffset = idx - _visibleCount + 1;
        }

        public bool PreFilterMessage(ref Message m)
        {
            if (!_isShowing || IsDisposed) return false;

            if (m.Msg == WM_MOUSEWHEEL)
            {
                if (Bounds.Contains(Cursor.Position))
                {
                    if (_visibleCount < _items.Count)
                    {
                        int delta = (short)((long)m.WParam >> 16);
                        int maxOffset = Math.Max(0, _items.Count - _visibleCount);
                        _scrollOffset = Math.Clamp(_scrollOffset + (delta > 0 ? -1 : 1), 0, maxOffset);
                        Invalidate();
                    }
                    return true;
                }
                ClosePopup();
                return false;
            }

            if (m.Msg is WM_LBUTTONDOWN or WM_RBUTTONDOWN or WM_MBUTTONDOWN or WM_NCLBUTTONDOWN or WM_NCRBUTTONDOWN)
            {
                if (!Bounds.Contains(Cursor.Position))
                    ClosePopup();
                return false;
            }

            if (m.Msg == WM_KEYDOWN)
            {
                Keys key = (Keys)(int)m.WParam;
                if (key == Keys.Escape)
                {
                    ClosePopup();
                    return true;
                }
                if (key == Keys.Down && _items.Count > 0)
                {
                    int next = _hoveredIndex < 0 ? 0 : (_hoveredIndex + 1) % _items.Count;
                    EnsureItemVisible(next);
                    SetHoveredIndex(next);
                    return true;
                }
                if (key == Keys.Up && _items.Count > 0)
                {
                    int prev = _hoveredIndex <= 0 ? _items.Count - 1 : _hoveredIndex - 1;
                    EnsureItemVisible(prev);
                    SetHoveredIndex(prev);
                    return true;
                }
                if (key == Keys.Enter && _hoveredIndex >= 0 && _hoveredIndex < _items.Count)
                {
                    SelectAndClose(_hoveredIndex);
                    return true;
                }
            }

            return false;
        }

        private void StartAnimation()
        {
            if (IsDisposed || !_enableAnimation) return;
            if (!_animTimer.Enabled)
            {
                _lastTimestamp = Stopwatch.GetTimestamp();
                _animTimer.Start();
            }
        }

        private void OnAnimationTick(object? sender, EventArgs e)
        {
            if (!_isShowing || IsDisposed)
            {
                _animTimer.Stop();
                return;
            }

            float dt = M3Anim.StepDelta(ref _lastTimestamp);
            bool keepRunning = false;

            if (_enterProgress < 1f)
            {
                _enterProgress = Math.Min(1f, _enterProgress + dt / 0.16f);
                float ease = 1f - MathF.Pow(1f - _enterProgress, 3f);
                int curY = _targetY + (int)MathF.Round(_slideStartOffset * (1f - ease));
                byte alpha = (byte)Math.Clamp((int)MathF.Round(ease * 255f), 0, 255);
                if (IsHandleCreated)
                {
                    M3Style.SetWindowAlpha(Handle, alpha);
                    M3Style.MoveNoActivate(Handle, _targetX, curY);
                }
                if (_enterProgress < 1f)
                    keepRunning = true;
            }

            int visibleHover = _hoveredIndex - _scrollOffset;
            bool hoverInView = visibleHover >= 0 && visibleHover < _visibleCount;
            keepRunning |= M3Anim.StepExp(ref _hoverAlpha, hoverInView ? 1f : 0f, speed: 20f, dt);

            if (hoverInView)
            {
                if (!_hoverInitialized)
                {
                    _hoverPos = visibleHover;
                    _hoverInitialized = true;
                }
                else
                {
                    keepRunning |= M3Anim.StepExp(ref _hoverPos, visibleHover, speed: 24f, dt, epsilon: 0.003f);
                }
            }

            if (!keepRunning)
                _animTimer.Stop();

            Invalidate();
        }

        private void SetHoveredIndex(int idx)
        {
            if (idx == _hoveredIndex) return;
            int visIdx = idx - _scrollOffset;
            if (_hoveredIndex < 0 && _hoverAlpha < 0.05f && visIdx >= 0 && visIdx < _visibleCount)
            {
                _hoverPos = visIdx;
                _hoverInitialized = true;
            }
            _hoveredIndex = idx;
            if (_enableAnimation)
            {
                StartAnimation();
            }
            else if (visIdx >= 0 && visIdx < _visibleCount)
            {
                _hoverPos = visIdx;
                _hoverAlpha = 1f;
            }
            Invalidate();
        }

        private int HitTestItem(int y)
        {
            if (_items.Count == 0 || _itemHeight <= 0) return -1;
            int visRow = (y - _padY) / _itemHeight;
            if (visRow < 0 || visRow >= _visibleCount) return -1;
            int idx = _scrollOffset + visRow;
            return idx >= 0 && idx < _items.Count ? idx : -1;
        }

        private void SelectAndClose(int idx)
        {
            ClosePopup();
            ItemSelected?.Invoke(idx);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            SetHoveredIndex(HitTestItem(e.Y));
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            SetHoveredIndex(_selectedIndex);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            int idx = HitTestItem(e.Y);
            if (idx >= 0)
                SelectAndClose(idx);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(M3Palette.Card);

            float s = _dpiScale;
            float mx = 6f * s;
            float my = 2f * s;
            float pillRadius = 10f * s;

            int selRow = _selectedIndex - _scrollOffset;
            if (selRow >= 0 && selRow < _visibleCount)
            {
                var selRect = new RectangleF(mx, _padY + selRow * _itemHeight + my, Width - mx * 2f, _itemHeight - my * 2f);
                M3DrawHelper.FillAndStrokeRoundedRect(g, selRect, pillRadius, Color.FromArgb(140, M3Palette.PrimaryTonal));
            }

            if (_hoverAlpha > 0.01f && _visibleCount > 0)
            {
                float hoverY = _padY + _hoverPos * _itemHeight + my;
                var hoverRect = new RectangleF(mx, hoverY, Width - mx * 2f, _itemHeight - my * 2f);
                int alpha = Math.Clamp((int)(_hoverAlpha * 230f), 0, 255);
                M3DrawHelper.FillAndStrokeRoundedRect(g, hoverRect, pillRadius, Color.FromArgb(alpha, M3Palette.PrimaryTonal));
            }

            float textPadX = 14f * s;
            var sf = M3Palette.GetTypographicFormat(ellipsis: true);
            for (int row = 0; row < _visibleCount; row++)
            {
                int i = _scrollOffset + row;
                if (i >= _items.Count) break;
                var itemRect = new RectangleF(textPadX, _padY + row * _itemHeight, Math.Max(0f, Width - textPadX * 2f), _itemHeight);
                bool isSelected = i == _selectedIndex;
                Color textColor = isSelected ? _accentColor : _textColor;
                Font font = isSelected ? _boldFont : _regularFont;
                using var textBrush = new SolidBrush(textColor);
                g.DrawString(_items[i], font, textBrush, itemRect, sf);
            }

            using var borderPen = new Pen(M3Palette.Border, Math.Max(1f, s));
            g.DrawRectangle(borderPen, 0.5f, 0.5f, Width - 1f, Height - 1f);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                DetachDismissHooks();
                _animTimer.Stop();
                _animTimer.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
