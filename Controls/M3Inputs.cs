using System.ComponentModel;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

namespace YTDLPGUI.Controls;

public enum M3ButtonStyle
{
    Filled,
    Tonal,
    NeutralTonal,
    Outlined
}

/// <summary>M3 Expressive 膠囊按鈕，支援四種樣式、按壓形變回饋、圖示染色與新版本翠綠脈衝圓點提示。</summary>
public class M3Button : Control
{
    private float _pulsePhase;
    private System.Windows.Forms.Timer? _pulseTimer;
    private bool _hovered;
    private bool _pressed;

    [Category("M3 Expressive"), Description("按鈕外觀風格（Filled / Tonal / NeutralTonal / Outlined）。"), DefaultValue(M3ButtonStyle.Filled)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public M3ButtonStyle ButtonStyle
    {
        get;
        set { field = value; Invalidate(); }
    } = M3ButtonStyle.Filled;

    [Category("M3 Expressive"), Description("按鈕左側圖示。"), DefaultValue(null)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Image? Icon
    {
        get;
        set { field = value; Invalidate(); }
    }

    [Category("M3 Expressive"), Description("自訂圓角半徑 (px)，設為 -1 自動使用膠囊全圓角。"), DefaultValue(-1)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int CornerRadius
    {
        get;
        set { field = Math.Max(-1, value); Invalidate(); }
    } = -1;

    [Category("M3 Expressive"), Description("按壓時是否啟用 M3 Expressive 形變回饋。"), DefaultValue(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool EnablePressMorph { get; set; } = true;

    [Category("M3 Expressive"), Description("覆寫預設按鈕背景色（Empty 代表跟隨 ButtonStyle）。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color CustomFillColor
    {
        get;
        set { field = value; Invalidate(); }
    } = Color.Empty;
    private bool ShouldSerializeCustomFillColor() => !CustomFillColor.IsEmpty;
    private void ResetCustomFillColor() => CustomFillColor = Color.Empty;

    [Category("M3 Expressive"), Description("覆寫預設按鈕文字與圖示顏色（Empty 代表跟隨 ButtonStyle）。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color CustomTextColor
    {
        get;
        set { field = value; Invalidate(); }
    } = Color.Empty;
    private bool ShouldSerializeCustomTextColor() => !CustomTextColor.IsEmpty;
    private void ResetCustomTextColor() => CustomTextColor = Color.Empty;

    [Category("M3 Expressive"), Description("啟用圓點閃爍與脈衝光環提示效果（例如有新版本可更新時）。"), DefaultValue(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool HighlightPulse
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            UpdatePulseTimer();
            Invalidate();
        }
    }

    [Category("M3 Expressive"), Description("閃爍提示圓點顏色（預設翠綠色）。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color PulseDotColor
    {
        get;
        set { field = value; Invalidate(); }
    } = Color.FromArgb(16, 185, 129);
    private bool ShouldSerializePulseDotColor() => PulseDotColor != Color.FromArgb(16, 185, 129);
    private void ResetPulseDotColor() => PulseDotColor = Color.FromArgb(16, 185, 129);

    protected override Size DefaultSize => new(110, 38);

    public M3Button()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Cursor = Cursors.Hand;
        Font = M3Palette.CreateFont(9.5F, FontStyle.Bold);
    }

    private void UpdatePulseTimer()
    {
        if (HighlightPulse && !DesignMode && IsHandleCreated)
        {
            if (_pulseTimer is null)
            {
                _pulseTimer = new System.Windows.Forms.Timer { Interval = 33 };
                _pulseTimer.Tick += (_, _) =>
                {
                    _pulsePhase = (_pulsePhase + 0.025f) % 1f;
                    Invalidate();
                };
            }
            if (!_pulseTimer.Enabled)
                _pulseTimer.Start();
        }
        else if (_pulseTimer is { Enabled: true })
        {
            _pulseTimer.Stop();
        }
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        UpdatePulseTimer();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _pulseTimer?.Stop();
            _pulseTimer?.Dispose();
            _pulseTimer = null;
        }
        base.Dispose(disposing);
    }

    public override Size GetPreferredSize(Size proposedSize)
    {
        if (DesignMode)
            return Size;

        Size textSize = string.IsNullOrEmpty(Text) ? Size.Empty : TextRenderer.MeasureText(Text, Font);
        bool showPulseDot = HighlightPulse && Enabled;
        int extraW = showPulseDot
            ? this.ScalePx(8) + (string.IsNullOrEmpty(Text) ? 0 : this.ScalePx(7))
            : (Icon is not null ? this.ScalePx(16) + (string.IsNullOrEmpty(Text) ? 0 : this.ScalePx(6)) : 0);

        int contentW = textSize.Width + extraW + this.ScalePx(28);
        int contentH = textSize.Height + this.ScalePx(12);
        return new Size(Math.Max(Width, contentW), Math.Max(Height, contentH));
    }

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hovered = true; Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hovered = false; _pressed = false; Invalidate(); }
    protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); if (e.Button == MouseButtons.Left) { _pressed = true; Invalidate(); } }
    protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); _pressed = false; Invalidate(); }
    protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Cursor = Enabled ? Cursors.Hand : Cursors.Default; Invalidate(); }
    protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }

    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        base.OnDpiChangedAfterParent(e);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        float s = this.DpiScale;
        bool morph = _pressed && EnablePressMorph;
        float inset = (morph ? 2f : 1f) * s;
        var rect = new RectangleF(inset, inset, Width - inset * 2 - 1, Height - inset * 2 - 1);
        float baseRadius = CornerRadius >= 0 ? CornerRadius * s : rect.Height / 2f;
        float radius = morph ? Math.Min(12f * s, baseRadius) : baseRadius;

        (Color bg, Color fg, Color? border) = ButtonStyle switch
        {
            M3ButtonStyle.Filled => (
                !Enabled ? Color.FromArgb(255, 168, 185) : _pressed ? M3Palette.PrimaryPressed : _hovered ? M3Palette.PrimaryHover : M3Palette.Primary,
                Color.White,
                (Color?)null),
            M3ButtonStyle.Tonal => (
                !Enabled ? M3Palette.NeutralTonal : _pressed ? M3Palette.PrimaryTonalPulse : _hovered ? M3Palette.PrimaryTonalHover : M3Palette.PrimaryTonal,
                !Enabled ? M3Palette.TextDisabled : M3Palette.Primary,
                (Color?)null),
            M3ButtonStyle.NeutralTonal => (
                !Enabled ? M3Palette.NeutralTonal : _hovered ? M3Palette.NeutralTonalHover : M3Palette.NeutralTonal,
                !Enabled ? M3Palette.TextDisabled : M3Palette.TextPrimary,
                (Color?)null),
            M3ButtonStyle.Outlined => (
                _hovered && Enabled ? M3Palette.NeutralTonal : Color.White,
                !Enabled ? M3Palette.TextDisabled : M3Palette.TextPrimary,
                (Color?)M3Palette.BorderHover),
            _ => (M3Palette.Primary, Color.White, (Color?)null)
        };

        if (!CustomFillColor.IsEmpty && Enabled)
        {
            if (CustomFillColor.A < 255)
            {
                int alpha = _pressed ? Math.Min(255, CustomFillColor.A + 52) :
                            _hovered ? Math.Min(255, CustomFillColor.A + 28) :
                            CustomFillColor.A;
                bg = Color.FromArgb(alpha, CustomFillColor.R, CustomFillColor.G, CustomFillColor.B);
            }
            else
            {
                bg = _pressed ? M3Palette.Blend(CustomFillColor, Color.Black, 0.18f) :
                     (_hovered ? M3Palette.Blend(CustomFillColor, Color.Black, 0.08f) : CustomFillColor);
            }
        }
        if (!CustomTextColor.IsEmpty && Enabled)
            fg = CustomTextColor;

        bool showPulseDot = HighlightPulse && Enabled;
        if (showPulseDot)
        {
            float tintRatio = _pressed ? 0.24f : _hovered ? 0.16f : 0.10f;
            bg = M3Palette.Blend(Color.White, PulseDotColor, tintRatio);
            border = M3Palette.Blend(Color.White, PulseDotColor, 0.40f);
            fg = M3Palette.Blend(PulseDotColor, Color.Black, 0.48f);
        }

        using var path = M3Palette.CreateRoundedRect(rect, radius);
        using (var bgBrush = new SolidBrush(bg))
        {
            g.FillPath(bgBrush, path);
        }

        if (border.HasValue)
        {
            using var pen = new Pen(border.Value, (showPulseDot ? 1.2f : 1.3f) * s);
            g.DrawPath(pen, path);
        }

        var sf = M3Palette.GetTypographicFormat();
        SizeF measured = string.IsNullOrEmpty(Text) ? SizeF.Empty : g.MeasureString(Text, Font, PointF.Empty, sf);
        float dotSize = showPulseDot ? 8f * s : 0f;
        float dotGap = showPulseDot && !string.IsNullOrEmpty(Text) ? 7f * s : 0f;
        int iconSize = !showPulseDot && Icon is not null ? this.ScalePx(16) : 0;
        int iconGap = !showPulseDot && Icon is not null && !string.IsNullOrEmpty(Text) ? this.ScalePx(7) : 0;
        float totalWidth = dotSize + dotGap + iconSize + iconGap + measured.Width;
        float startX = Math.Max(rect.X + 8f * s, rect.X + (rect.Width - totalWidth) / 2f);
        float centerY = rect.Top + rect.Height / 2f;

        if (showPulseDot)
        {
            float dotCx = startX + dotSize / 2f;

            // 外擴雷達光環
            float ease = 1f - MathF.Pow(1f - _pulsePhase, 2f);
            float ringDiameter = dotSize + ease * 11f * s;
            int ringAlpha = (int)((1f - ease) * 165f);
            if (ringAlpha > 4)
            {
                using var ringBrush = new SolidBrush(Color.FromArgb(ringAlpha, PulseDotColor));
                g.FillEllipse(ringBrush, dotCx - ringDiameter / 2f, centerY - ringDiameter / 2f, ringDiameter, ringDiameter);
            }

            // 呼吸閃爍核心圓點
            float blink = 0.55f + 0.45f * MathF.Sin(_pulsePhase * MathF.PI * 2f);
            int dotAlpha = Math.Clamp((int)(blink * 255f), 115, 255);
            using var dotBrush = new SolidBrush(Color.FromArgb(dotAlpha, PulseDotColor));
            g.FillEllipse(dotBrush, dotCx - dotSize / 2f, centerY - dotSize / 2f, dotSize, dotSize);

            startX += dotSize + dotGap;
        }
        else if (Icon is not null)
        {
            int iconY = (int)MathF.Round(centerY - iconSize / 2f);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            DrawTintedIcon(g, Icon, new Rectangle((int)MathF.Round(startX), iconY, iconSize, iconSize), fg);
            startX += iconSize + iconGap;
        }

        if (!string.IsNullOrEmpty(Text))
        {
            using var textBrush = new SolidBrush(fg);
            g.DrawString(Text, Font, textBrush, new RectangleF(startX, rect.Top, Math.Max(0f, rect.Right - startX), rect.Height), sf);
        }
    }

    private static void DrawTintedIcon(Graphics g, Image icon, Rectangle dest, Color tint)
    {
        var cm = new ColorMatrix(
        [
            [0, 0, 0, 0, 0],
            [0, 0, 0, 0, 0],
            [0, 0, 0, 0, 0],
            [0, 0, 0, 1, 0],
            [tint.R / 255f, tint.G / 255f, tint.B / 255f, 0, 1]
        ]);

        using var attrs = new ImageAttributes();
        attrs.SetColorMatrix(cm);
        g.DrawImage(icon, dest, 0, 0, icon.Width, icon.Height, GraphicsUnit.Pixel, attrs);
    }
}

public enum M3WindowButtonKind
{
    Minimize,
    Close
}

/// <summary>無框視窗自繪圓形控制鈕（縮小／關閉）。</summary>
public class M3WindowButton : Control
{
    private bool _hovered;
    private bool _pressed;

    [Category("M3 Expressive"), Description("視窗控制按鈕類型（Minimize 縮小 / Close 關閉）。"), DefaultValue(M3WindowButtonKind.Close)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public M3WindowButtonKind Kind
    {
        get;
        set { field = value; Invalidate(); }
    } = M3WindowButtonKind.Close;

    [Category("M3 Expressive"), Description("一般狀態按鈕背景色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color NormalBackColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.NeutralTonal;
    private bool ShouldSerializeNormalBackColor() => NormalBackColor != M3Palette.NeutralTonal;
    private void ResetNormalBackColor() => NormalBackColor = M3Palette.NeutralTonal;

    [Category("M3 Expressive"), Description("向量圖示顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color IconColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.TextPrimary;
    private bool ShouldSerializeIconColor() => IconColor != M3Palette.TextPrimary;
    private void ResetIconColor() => IconColor = M3Palette.TextPrimary;

    protected override Size DefaultSize => new(36, 36);

    public M3WindowButton()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Cursor = Cursors.Hand;
    }

    public override Size GetPreferredSize(Size proposedSize)
    {
        if (DesignMode) return Size;
        int min = this.ScalePx(28);
        return new Size(Math.Max(Width, min), Math.Max(Height, min));
    }

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hovered = true; Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hovered = false; _pressed = false; Invalidate(); }
    protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); if (e.Button == MouseButtons.Left) { _pressed = true; Invalidate(); } }
    protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); _pressed = false; Invalidate(); }

    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        base.OnDpiChangedAfterParent(e);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        float s = this.DpiScale;
        float inset = 2f * s;
        var rect = new RectangleF(inset, inset, Width - inset * 2 - 1, Height - inset * 2 - 1);
        Color bg = Kind == M3WindowButtonKind.Close
            ? (_pressed ? M3Palette.PrimaryPressed : _hovered ? M3Palette.Primary : NormalBackColor)
            : (_pressed ? M3Palette.BorderHover : _hovered ? M3Palette.NeutralTonalHover : NormalBackColor);

        Color fg = Kind == M3WindowButtonKind.Close && (_hovered || _pressed)
            ? Color.White
            : IconColor;

        using (var path = M3Palette.CreateRoundedRect(rect, rect.Height / 2f))
        using (var brush = new SolidBrush(bg))
        {
            g.FillPath(brush, path);
        }

        float cx = rect.X + rect.Width / 2f;
        float cy = rect.Y + rect.Height / 2f;
        using var pen = new Pen(fg, 1.8f * s)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round
        };

        if (Kind == M3WindowButtonKind.Minimize)
        {
            g.DrawLine(pen, cx - 5.5f * s, cy, cx + 5.5f * s, cy);
        }
        else
        {
            float arm = 4.8f * s;
            g.DrawLine(pen, cx - arm, cy - arm, cx + arm, cy + arm);
            g.DrawLine(pen, cx + arm, cy - arm, cx - arm, cy + arm);
        }
    }
}

/// <summary>
/// M3 Expressive 分段膠囊分頁切換器：
/// 支援彈簧物理回彈、液態拉伸、掃描反白文字、平滑 Hover 膠囊、按壓微縮與雙層點擊漣漪。
/// </summary>
public class M3SegmentedTabs : Control
{
    private readonly System.Windows.Forms.Timer _animTimer;
    private long _lastTimestamp;

    private M3Spring _pillSpring;
    private int _hoveredIndex = -1;
    private float _hoverPos;
    private float _hoverAlpha;
    private bool _hoverPosInitialized;
    private bool _isPressed;
    private float _pressAmount;
    private PointF _rippleOrigin;
    private float _rippleProgress = 1f;
    private bool _rippleActive;
    private float _sheenPos = 2f;

    public event EventHandler? SelectedIndexChanged;

    [Category("M3 Expressive"), Description("分頁標籤文字陣列。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string[] Items
    {
        get;
        set { field = value ?? []; Invalidate(); }
    } = ["VIDEO", "AUDIO", "OPTION"];

    [Category("M3 Expressive"), Description("目前選中的分頁索引。"), DefaultValue(0)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int SelectedIndex
    {
        get;
        set
        {
            if (value < 0 || value >= Items.Length || value == field) return;
            field = value;
            if (IsHandleCreated && !DesignMode)
            {
                _sheenPos = -0.35f;
                StartAnimation();
            }
            else
            {
                _pillSpring.Snap(field);
                _sheenPos = 2f;
            }
            SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
            Invalidate();
        }
    }

    [Category("M3 Expressive"), Description("外層軌道底色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color TrackColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.NeutralTonal;
    private bool ShouldSerializeTrackColor() => TrackColor != M3Palette.NeutralTonal;
    private void ResetTrackColor() => TrackColor = M3Palette.NeutralTonal;

    [Category("M3 Expressive"), Description("選中膠囊滑塊顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color IndicatorColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.Primary;
    private bool ShouldSerializeIndicatorColor() => IndicatorColor != M3Palette.Primary;
    private void ResetIndicatorColor() => IndicatorColor = M3Palette.Primary;

    [Category("M3 Expressive"), Description("外框線條顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color BorderColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.Border;
    private bool ShouldSerializeBorderColor() => BorderColor != M3Palette.Border;
    private void ResetBorderColor() => BorderColor = M3Palette.Border;

    protected override Size DefaultSize => new(330, 42);
    protected override Size DefaultMinimumSize => new(260, 38);

    public M3SegmentedTabs()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Font = new Font("Cascadia Mono SemiBold", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        Cursor = Cursors.Hand;

        _animTimer = new System.Windows.Forms.Timer { Interval = 15 };
        _animTimer.Tick += OnAnimationTick;
    }

    private void StartAnimation()
    {
        if (DesignMode || IsDisposed) return;
        if (!_animTimer.Enabled)
        {
            _lastTimestamp = Stopwatch.GetTimestamp();
            _animTimer.Start();
        }
    }

    private void OnAnimationTick(object? sender, EventArgs e)
    {
        float dt = M3Anim.StepDelta(ref _lastTimestamp);
        bool keepRunning = _pillSpring.Step(SelectedIndex, stiffness: 340f, damping: 25f, dt);

        // 平滑跟隨 Hover 膠囊
        float targetHoverAlpha = _hoveredIndex >= 0 && _hoveredIndex != SelectedIndex ? 1f : 0f;
        keepRunning |= M3Anim.StepExp(ref _hoverAlpha, targetHoverAlpha, speed: 18f, dt);

        if (_hoveredIndex >= 0)
        {
            if (!_hoverPosInitialized)
            {
                _hoverPos = _hoveredIndex;
                _hoverPosInitialized = true;
            }
            else
            {
                keepRunning |= M3Anim.StepExp(ref _hoverPos, _hoveredIndex, speed: 22f, dt, epsilon: 0.003f);
            }
        }

        // 按壓微縮形變
        keepRunning |= M3Anim.StepExp(ref _pressAmount, _isPressed ? 1f : 0f, speed: 26f, dt);

        // 點擊漣漪
        if (_rippleActive)
        {
            _rippleProgress += dt / 0.42f;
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

        // 抵達流光
        if (_sheenPos < 1.35f)
        {
            _sheenPos += dt * 2.4f;
            if (_sheenPos < 1.35f)
                keepRunning = true;
        }

        if (!keepRunning)
            _animTimer.Stop();

        Invalidate();
    }

    protected override void RescaleConstantsForDpi(int deviceDpiOld, int deviceDpiNew)
    {
        base.RescaleConstantsForDpi(deviceDpiOld, deviceDpiNew);
        MinimumSize = new Size(this.ScalePx(260), this.ScalePx(38));
    }

    public override Size GetPreferredSize(Size proposedSize) =>
        DesignMode ? Size : new(Math.Max(Width, MinimumSize.Width), Math.Max(Height, MinimumSize.Height));

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _animTimer.Stop();
            _animTimer.Dispose();
        }
        base.Dispose(disposing);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (Items.Length == 0 || Width <= 0) return;
        int idx = Math.Clamp((int)(e.X / (Width / (float)Items.Length)), 0, Items.Length - 1);
        if (idx != _hoveredIndex)
        {
            if (_hoveredIndex < 0 && _hoverAlpha < 0.05f)
            {
                _hoverPos = idx;
                _hoverPosInitialized = true;
            }
            _hoveredIndex = idx;
            StartAnimation();
            Invalidate();
        }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hoveredIndex = -1;
        _isPressed = false;
        StartAnimation();
        Invalidate();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left || Items.Length == 0 || Width <= 0) return;

        _isPressed = true;
        _rippleOrigin = new PointF(e.X, e.Y);
        _rippleProgress = 0f;
        _rippleActive = true;

        int clicked = Math.Clamp((int)(e.X / (Width / (float)Items.Length)), 0, Items.Length - 1);
        StartAnimation();
        SelectedIndex = clicked;
        Invalidate();
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (_isPressed)
        {
            _isPressed = false;
            StartAnimation();
        }
    }

    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        base.OnDpiChangedAfterParent(e);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        float s = this.DpiScale;
        float inset = 1f * s;
        var outer = new RectangleF(inset, inset, Width - inset * 2 - 1f, Height - inset * 2 - 1f);
        if (outer.Width <= 2f || outer.Height <= 2f) return;

        using var outerPath = M3Palette.CreateRoundedRect(outer, outer.Height / 2f);
        using (var trackBrush = new SolidBrush(TrackColor))
        {
            g.FillPath(trackBrush, outerPath);
        }

        if (Items.Length == 0)
        {
            using var emptyBorderPen = new Pen(BorderColor, Math.Max(1f, s));
            g.DrawPath(emptyBorderPen, outerPath);
            return;
        }

        float pad = 4f * s;
        float innerLeft = outer.Left + pad;
        float innerRight = outer.Right - pad;
        float innerWidth = Math.Max(1f, innerRight - innerLeft);
        float segWidth = innerWidth / Items.Length;
        float basePillTop = outer.Top + pad;
        float basePillHeight = Math.Max(1f, outer.Height - pad * 2);

        var clipState = g.Save();
        g.SetClip(outerPath);

        // 平滑跟隨 Hover 膠囊
        if (_hoverAlpha > 0.01f && !DesignMode)
        {
            float hoverX = innerLeft + _hoverPos * segWidth;
            var hoverRect = new RectangleF(hoverX, basePillTop, segWidth, basePillHeight);
            int alpha = Math.Clamp((int)(_hoverAlpha * 34f), 0, 255);
            using var hoverPath = M3Palette.CreateRoundedRect(hoverRect, hoverRect.Height / 2f);
            using var hoverBrush = new SolidBrush(Color.FromArgb(alpha, IndicatorColor));
            g.FillPath(hoverBrush, hoverPath);
        }

        // 軌道層淡紅點擊漣漪
        if (_rippleActive && !DesignMode)
        {
            float easeR = 1f - MathF.Pow(1f - _rippleProgress, 2.2f);
            float maxRadius = MathF.Max(segWidth * 0.95f, outer.Height * 1.4f);
            float r = maxRadius * easeR;
            int trackRippleAlpha = Math.Clamp((int)(MathF.Pow(1f - _rippleProgress, 1.8f) * 42f), 0, 255);
            if (trackRippleAlpha > 0 && r > 0.5f)
            {
                using var rippleBrush = new SolidBrush(Color.FromArgb(trackRippleAlpha, IndicatorColor));
                g.FillEllipse(rippleBrush, _rippleOrigin.X - r, _rippleOrigin.Y - r, r * 2f, r * 2f);
            }
        }

        // Layer 1：滑塊外側文字
        var sf = M3Palette.GetTypographicFormat(StringAlignment.Center);
        for (int i = 0; i < Items.Length; i++)
        {
            var itemRect = new RectangleF(innerLeft + i * segWidth, basePillTop, segWidth, basePillHeight);
            float hoverWeight = (_hoveredIndex == i && !DesignMode) ? Math.Max(0.5f, _hoverAlpha) : 0f;
            Color textColor = M3Palette.Blend(M3Palette.TextSecondary, M3Palette.TextPrimary, hoverWeight);
            using var brush = new SolidBrush(textColor);
            g.DrawString(Items[i], Font, brush, itemRect, sf);
        }

        // 液態拉伸＋按壓微縮紅膠囊幾何
        float pos = DesignMode ? SelectedIndex : _pillSpring.Value;
        float speedNorm = DesignMode ? 0f : Math.Clamp(Math.Abs(_pillSpring.Velocity) / 10f, 0f, 1f);
        float stretchX = segWidth * 0.14f * speedNorm;
        float squishY = 1.8f * s * speedNorm;
        float pressInsetX = 1.6f * s * (DesignMode ? 0f : _pressAmount);
        float pressInsetY = 1.1f * s * (DesignMode ? 0f : _pressAmount);

        float centerX = innerLeft + (pos + 0.5f) * segWidth;
        float pillW = Math.Max(8f, segWidth + stretchX - pressInsetX * 2f);
        float pillH = Math.Max(4f, basePillHeight - squishY * 2f - pressInsetY * 2f);
        float pillLeft = Math.Clamp(centerX - pillW / 2f, innerLeft, innerRight - pillW);
        float pillTop = basePillTop + (basePillHeight - pillH) / 2f;

        var pillRect = new RectangleF(pillLeft, pillTop, pillW, pillH);
        Color activeFill = M3Palette.Blend(IndicatorColor, M3Palette.PrimaryPressed, DesignMode ? 0f : _pressAmount * 0.45f);

        using var pillPath = M3Palette.CreateRoundedRect(pillRect, pillRect.Height / 2f);
        using (var pillBrush = new SolidBrush(activeFill))
        {
            g.FillPath(pillBrush, pillPath);
        }

        // Layer 2：裁切於膠囊內的流光、白色漣漪與掃描反白文字
        g.SetClip(pillPath, CombineMode.Intersect);

        if (_sheenPos > -0.35f && _sheenPos < 1.35f && !DesignMode)
        {
            float sheenW = Math.Max(4f, pillRect.Width * 0.55f);
            float sx = pillRect.X + _sheenPos * pillRect.Width;
            var sheenRect = new RectangleF(sx - sheenW / 2f, pillRect.Y, sheenW, pillRect.Height);
            if (sheenRect.Width > 1f && sheenRect.Height > 1f)
            {
                using var sheenBrush = new LinearGradientBrush(
                    sheenRect,
                    Color.FromArgb(0, Color.White),
                    Color.FromArgb(0, Color.White),
                    25f);
                sheenBrush.InterpolationColors = new ColorBlend
                {
                    Colors = [Color.FromArgb(0, Color.White), Color.FromArgb(72, Color.White), Color.FromArgb(0, Color.White)],
                    Positions = [0f, 0.5f, 1f]
                };
                g.FillRectangle(sheenBrush, sheenRect);
            }
        }

        if (_rippleActive && !DesignMode)
        {
            float easeR = 1f - MathF.Pow(1f - _rippleProgress, 2.2f);
            float maxRadius = MathF.Max(pillRect.Width * 0.95f, pillRect.Height * 1.5f);
            float r = maxRadius * easeR;
            int pillRippleAlpha = Math.Clamp((int)(MathF.Pow(1f - _rippleProgress, 1.8f) * 90f), 0, 255);
            if (pillRippleAlpha > 0 && r > 0.5f)
            {
                using var rippleBrush = new SolidBrush(Color.FromArgb(pillRippleAlpha, Color.White));
                g.FillEllipse(rippleBrush, _rippleOrigin.X - r, _rippleOrigin.Y - r, r * 2f, r * 2f);
            }
        }

        using (var whiteBrush = new SolidBrush(Color.White))
        {
            for (int i = 0; i < Items.Length; i++)
            {
                var itemRect = new RectangleF(innerLeft + i * segWidth, basePillTop, segWidth, basePillHeight);
                g.DrawString(Items[i], Font, whiteBrush, itemRect, sf);
            }
        }

        g.Restore(clipState);

        using var borderPen = new Pen(BorderColor, Math.Max(1f, s));
        g.DrawPath(borderPen, outerPath);
    }
}

/// <summary>
/// M3 Expressive 切換開關：支援彈簧物理回彈、液態拉伸、按壓橫向擴張與 Hover 柔和光暈。
/// </summary>
public class M3ToggleSwitch : Control
{
    private readonly System.Windows.Forms.Timer _animTimer;
    private long _lastTimestamp;

    private M3Spring _thumbSpring;
    private bool _hovered;
    private float _hoverAmount;
    private bool _pressed;
    private float _pressAmount;

    public event EventHandler? CheckedChanged;

    [Category("M3 Expressive"), Description("開關開啟／關閉狀態。"), DefaultValue(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool Checked
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            if (IsHandleCreated && !DesignMode)
                StartAnimation();
            else
                _thumbSpring.Snap(field ? 1f : 0f);
            CheckedChanged?.Invoke(this, EventArgs.Empty);
            Invalidate();
        }
    }

    [Category("M3 Expressive"), Description("開啟狀態的軌道顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color OnColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.Primary;
    private bool ShouldSerializeOnColor() => OnColor != M3Palette.Primary;
    private void ResetOnColor() => OnColor = M3Palette.Primary;

    [Category("M3 Expressive"), Description("關閉狀態的軌道顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color OffColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.TrackOff;
    private bool ShouldSerializeOffColor() => OffColor != M3Palette.TrackOff;
    private void ResetOffColor() => OffColor = M3Palette.TrackOff;

    [Category("M3 Expressive"), Description("滑動圓鈕顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color ThumbColor
    {
        get;
        set { field = value; Invalidate(); }
    } = Color.White;
    private bool ShouldSerializeThumbColor() => ThumbColor != Color.White;
    private void ResetThumbColor() => ThumbColor = Color.White;

    protected override Size DefaultSize => new(48, 28);
    protected override Size DefaultMinimumSize => new(48, 28);

    public M3ToggleSwitch()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Cursor = Cursors.Hand;

        _animTimer = new System.Windows.Forms.Timer { Interval = 15 };
        _animTimer.Tick += OnAnimationTick;
    }

    private void StartAnimation()
    {
        if (DesignMode || IsDisposed) return;
        if (!_animTimer.Enabled)
        {
            _lastTimestamp = Stopwatch.GetTimestamp();
            _animTimer.Start();
        }
    }

    private void OnAnimationTick(object? sender, EventArgs e)
    {
        float dt = M3Anim.StepDelta(ref _lastTimestamp);
        bool keepRunning = _thumbSpring.Step(Checked ? 1f : 0f, stiffness: 380f, damping: 26f, dt);
        keepRunning |= M3Anim.StepExp(ref _hoverAmount, _hovered && Enabled ? 1f : 0f, speed: 18f, dt);
        keepRunning |= M3Anim.StepExp(ref _pressAmount, _pressed && Enabled ? 1f : 0f, speed: 26f, dt);

        if (!keepRunning)
            _animTimer.Stop();

        Invalidate();
    }

    protected override void RescaleConstantsForDpi(int deviceDpiOld, int deviceDpiNew)
    {
        base.RescaleConstantsForDpi(deviceDpiOld, deviceDpiNew);
        MinimumSize = new Size(this.ScalePx(48), this.ScalePx(28));
    }

    public override Size GetPreferredSize(Size proposedSize) =>
        DesignMode ? Size : new(Math.Max(Width, this.ScalePx(48)), Math.Max(Height, this.ScalePx(28)));

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _animTimer.Stop();
            _animTimer.Dispose();
        }
        base.Dispose(disposing);
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        if (!Enabled) return;
        _hovered = true;
        StartAnimation();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hovered = false;
        _pressed = false;
        StartAnimation();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (!Enabled || e.Button != MouseButtons.Left) return;
        _pressed = true;
        StartAnimation();
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (_pressed)
        {
            _pressed = false;
            StartAnimation();
        }
    }

    protected override void OnClick(EventArgs e)
    {
        base.OnClick(e);
        if (!Enabled) return;
        Checked = !Checked;
    }

    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        base.OnDpiChangedAfterParent(e);
        Invalidate();
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        Cursor = Enabled ? Cursors.Hand : Cursors.Default;
        if (!Enabled)
        {
            _hovered = false;
            _pressed = false;
            _hoverAmount = 0f;
            _pressAmount = 0f;
        }
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        float s = this.DpiScale;
        float inset = 1f * s;
        var trackRect = new RectangleF(inset, inset, Width - inset * 2f - 1f, Height - inset * 2f - 1f);
        if (trackRect.Width <= 2f || trackRect.Height <= 2f) return;

        float pos = DesignMode ? (Checked ? 1f : 0f) : _thumbSpring.Value;
        float clampedPos = Math.Clamp(pos, 0f, 1f);
        float hover = DesignMode ? 0f : _hoverAmount;
        float press = DesignMode ? 0f : _pressAmount;

        Color baseTrack = M3Palette.Blend(OffColor, OnColor, clampedPos);
        if (Enabled && hover > 0.01f)
            baseTrack = M3Palette.Blend(baseTrack, clampedPos > 0.5f ? M3Palette.PrimaryHover : M3Palette.BorderHover, hover * 0.25f);
        Color trackColor = Enabled ? baseTrack : Color.FromArgb(110, baseTrack);

        using var trackPath = M3Palette.CreateRoundedRect(trackRect, trackRect.Height / 2f);
        using (var trackBrush = new SolidBrush(trackColor))
        {
            g.FillPath(trackBrush, trackPath);
        }

        // 液態拉伸＋按壓橫向擴張圓鈕幾何
        float speedNorm = DesignMode ? 0f : Math.Clamp(Math.Abs(_thumbSpring.Velocity) / 11f, 0f, 1f);
        float pad = 4f * s;
        float baseH = Math.Max(4f, (trackRect.Height - pad * 2f) + (2.0f * s * clampedPos));
        float thumbH = Math.Clamp(baseH - 1.0f * s * speedNorm + 0.8f * s * press, 4f, trackRect.Height - 4f * s);
        float stretchW = (4.2f * s * speedNorm) + (4.8f * s * press);
        float thumbW = Math.Min(trackRect.Width - pad * 2f, thumbH + stretchW);

        float minX = trackRect.Left + pad;
        float maxX = Math.Max(minX, trackRect.Right - thumbW - pad);
        float thumbX = Math.Clamp(minX + (maxX - minX) * pos, trackRect.Left + 2.5f * s, trackRect.Right - thumbW - 2.5f * s);
        float thumbY = trackRect.Top + (trackRect.Height - thumbH) / 2f;
        var thumbRect = new RectangleF(thumbX, thumbY, thumbW, thumbH);

        // Hover 柔和外環光暈
        if (Enabled && hover > 0.01f)
        {
            var clipState = g.Save();
            g.SetClip(trackPath);
            float haloExpand = 3.5f * s * hover;
            var haloRect = new RectangleF(
                thumbRect.X - haloExpand,
                thumbRect.Y - haloExpand,
                thumbRect.Width + haloExpand * 2f,
                thumbRect.Height + haloExpand * 2f);
            Color haloBase = clampedPos > 0.5f ? Color.White : OnColor;
            int haloAlpha = Math.Clamp((int)(hover * (clampedPos > 0.5f ? 52f : 38f)), 0, 255);
            using var haloPath = M3Palette.CreateRoundedRect(haloRect, haloRect.Height / 2f);
            using var haloBrush = new SolidBrush(Color.FromArgb(haloAlpha, haloBase));
            g.FillPath(haloBrush, haloPath);
            g.Restore(clipState);
        }

        // 圓鈕下方極淡立體柔影
        if (Enabled)
        {
            var shadowRect = new RectangleF(thumbRect.X, thumbRect.Y + 1.0f * s, thumbRect.Width, thumbRect.Height);
            using var shadowPath = M3Palette.CreateRoundedRect(shadowRect, shadowRect.Height / 2f);
            using var shadowBrush = new SolidBrush(Color.FromArgb(30, 0, 0, 0));
            g.FillPath(shadowBrush, shadowPath);
        }

        using var thumbPath = M3Palette.CreateRoundedRect(thumbRect, thumbRect.Height / 2f);
        using var thumbBrush = new SolidBrush(Enabled ? ThumbColor : Color.FromArgb(215, ThumbColor));
        g.FillPath(thumbBrush, thumbPath);
    }
}

/// <summary>
/// M3 Expressive 下拉選單：
/// 支援 180° 平滑旋轉箭頭、選項切換微捲動、點擊漣漪，以及自繪非焦點圓角彈出清單。
/// </summary>
public class M3ComboBox : Control
{
    private readonly List<string> _items = [];
    private readonly System.Windows.Forms.Timer _animTimer;
    private long _lastTimestamp;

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

            if (IsHandleCreated && !DesignMode && oldIndex >= 0 && !string.IsNullOrEmpty(oldText) && oldText != Text)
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

    [Category("M3 Expressive"), Description("輸入框背景底色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color FillColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.InputBg;
    private bool ShouldSerializeFillColor() => FillColor != M3Palette.InputBg;
    private void ResetFillColor() => FillColor = M3Palette.InputBg;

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

    public M3ComboBox()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Font = M3Palette.CreateFont(9.5F, FontStyle.Bold);
        Cursor = Cursors.Hand;

        _animTimer = new System.Windows.Forms.Timer { Interval = 15 };
        _animTimer.Tick += OnAnimationTick;
    }

    private void StartAnimation()
    {
        if (DesignMode || IsDisposed) return;
        if (!_animTimer.Enabled)
        {
            _lastTimestamp = Stopwatch.GetTimestamp();
            _animTimer.Start();
        }
    }

    private void OnAnimationTick(object? sender, EventArgs e)
    {
        float dt = M3Anim.StepDelta(ref _lastTimestamp);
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

        if (!keepRunning)
            _animTimer.Stop();

        Invalidate();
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
            _animTimer.Stop();
            _animTimer.Dispose();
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
        Invalidate();
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        if (!Enabled) return;
        _hovered = true;
        StartAnimation();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hovered = false;
        StartAnimation();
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

        _rippleOrigin = new PointF(e.X, e.Y);
        _rippleProgress = 0f;
        _rippleActive = true;
        StartAnimation();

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
        base.OnDpiChangedAfterParent(e);
        _popup?.ClosePopup();
        DisposeMenuFonts();
        Invalidate();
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
                StartAnimation();
                Invalidate();
            };
        }

        var (regularFont, boldFont) = GetMenuFonts();
        _isOpen = true;
        StartAnimation();
        Invalidate();

        _popup.ShowFor(
            _items,
            SelectedIndex,
            regularFont,
            boldFont,
            ActiveBorderColor,
            this.ScalePx(DropDownItemHeight),
            this.DpiScale);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        float s = this.DpiScale;
        float open = DesignMode ? (_isOpen ? 1f : 0f) : Math.Clamp(_openSpring.Value, 0f, 1f);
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

        if (_rippleActive && !DesignMode)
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

        // 選項文字（含切換微捲動淡入淡出）
        Color fg = Enabled ? M3Palette.TextPrimary : M3Palette.TextDisabled;
        var sf = M3Palette.GetTypographicFormat(ellipsis: true);
        float leftPad = rect.X + 13f * s;
        var textArea = new RectangleF(leftPad, rect.Top + 1f * s, Math.Max(0f, rect.Right - leftPad - 28f * s), Math.Max(1f, rect.Height - 2f * s));

        if (_swapProgress < 1f && !string.IsNullOrEmpty(_prevText) && !DesignMode)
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
                g.DrawString(Text, Font, newBrush, newRect, sf);
            }

            g.Restore(textClip);
        }
        else
        {
            using var textBrush = new SolidBrush(fg);
            g.DrawString(Text, Font, textBrush, textArea, sf);
        }

        // 右側 180° 平滑旋轉箭頭
        float cx = rect.Right - 16f * s;
        float cy = rect.Top + rect.Height / 2f;
        Color chevronColor = Enabled
            ? M3Palette.Blend(M3Palette.TextSecondary, ActiveBorderColor, open)
            : M3Palette.TextDisabled;

        var arrowState = g.Save();
        g.TranslateTransform(cx, cy);
        g.RotateTransform((DesignMode ? (_isOpen ? 1f : 0f) : _openSpring.Value) * 180f);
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
    /// 採用 WS_POPUP + WS_EX_NOACTIVATE 避免搶奪主視窗／模態視窗焦點，並透過 IMessageFilter 處理外部點擊與鍵盤操作。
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
        private Font _regularFont = SystemFonts.DefaultFont;
        private Font _boldFont = SystemFonts.DefaultFont;
        private Color _accentColor = M3Palette.Primary;
        private int _itemHeight = 38;
        private int _padY = 6;
        private float _dpiScale = 1f;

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
            int itemHeight,
            float dpiScale)
        {
            if (IsDisposed || items.Count == 0 || !_owner.IsHandleCreated) return;

            _items = items;
            _selectedIndex = selectedIndex;
            _hoveredIndex = selectedIndex;
            _hoverPos = Math.Max(0, selectedIndex);
            _hoverAlpha = selectedIndex >= 0 ? 1f : 0f;
            _hoverInitialized = selectedIndex >= 0;
            _regularFont = regularFont;
            _boldFont = boldFont;
            _accentColor = accentColor;
            _itemHeight = itemHeight;
            _dpiScale = dpiScale;
            _padY = (int)MathF.Round(6f * dpiScale);

            int menuW = _owner.Width;
            int menuH = items.Count * _itemHeight + _padY * 2;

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

            _enterProgress = 0f;
            _isShowing = true;
            Visible = true;

            M3Style.SetWindowAlpha(Handle, 0);
            M3Style.ShowTopMostNoActivate(Handle, _targetX, _targetY + _slideStartOffset, menuW, menuH);

            AttachDismissHooks();
            StartAnimation();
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

        public bool PreFilterMessage(ref Message m)
        {
            if (!_isShowing || IsDisposed) return false;

            if (m.Msg is WM_LBUTTONDOWN or WM_RBUTTONDOWN or WM_MBUTTONDOWN or WM_NCLBUTTONDOWN or WM_NCRBUTTONDOWN or WM_MOUSEWHEEL)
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
                    SetHoveredIndex(_hoveredIndex < 0 ? 0 : (_hoveredIndex + 1) % _items.Count);
                    return true;
                }
                if (key == Keys.Up && _items.Count > 0)
                {
                    SetHoveredIndex(_hoveredIndex <= 0 ? _items.Count - 1 : _hoveredIndex - 1);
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
            if (IsDisposed) return;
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

            keepRunning |= M3Anim.StepExp(ref _hoverAlpha, _hoveredIndex >= 0 ? 1f : 0f, speed: 20f, dt);

            if (_hoveredIndex >= 0)
            {
                if (!_hoverInitialized)
                {
                    _hoverPos = _hoveredIndex;
                    _hoverInitialized = true;
                }
                else
                {
                    keepRunning |= M3Anim.StepExp(ref _hoverPos, _hoveredIndex, speed: 24f, dt, epsilon: 0.003f);
                }
            }

            if (!keepRunning)
                _animTimer.Stop();

            Invalidate();
        }

        private void SetHoveredIndex(int idx)
        {
            if (idx == _hoveredIndex) return;
            if (_hoveredIndex < 0 && _hoverAlpha < 0.05f && idx >= 0)
            {
                _hoverPos = idx;
                _hoverInitialized = true;
            }
            _hoveredIndex = idx;
            StartAnimation();
            Invalidate();
        }

        private int HitTestItem(int y)
        {
            if (_items.Count == 0 || _itemHeight <= 0) return -1;
            int idx = (y - _padY) / _itemHeight;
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

            if (_selectedIndex >= 0 && _selectedIndex < _items.Count)
            {
                var selRect = new RectangleF(mx, _padY + _selectedIndex * _itemHeight + my, Width - mx * 2f, _itemHeight - my * 2f);
                using var selPath = M3Palette.CreateRoundedRect(selRect, pillRadius);
                using var selBrush = new SolidBrush(Color.FromArgb(140, M3Palette.PrimaryTonal));
                g.FillPath(selBrush, selPath);
            }

            if (_hoverAlpha > 0.01f && _items.Count > 0)
            {
                float hoverY = _padY + _hoverPos * _itemHeight + my;
                var hoverRect = new RectangleF(mx, hoverY, Width - mx * 2f, _itemHeight - my * 2f);
                int alpha = Math.Clamp((int)(_hoverAlpha * 230f), 0, 255);
                using var hoverPath = M3Palette.CreateRoundedRect(hoverRect, pillRadius);
                using var hoverBrush = new SolidBrush(Color.FromArgb(alpha, M3Palette.PrimaryTonal));
                g.FillPath(hoverBrush, hoverPath);
            }

            float textPadX = 14f * s;
            var sf = M3Palette.GetTypographicFormat(ellipsis: true);
            for (int i = 0; i < _items.Count; i++)
            {
                var itemRect = new RectangleF(textPadX, _padY + i * _itemHeight, Math.Max(0f, Width - textPadX * 2f), _itemHeight);
                bool isSelected = i == _selectedIndex;
                Color textColor = isSelected ? _accentColor : M3Palette.TextPrimary;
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
