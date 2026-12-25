using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace YTDLPGUI.Controls;

/// <summary>
/// M3 Expressive 分段膠囊分頁切換器：
/// 支援彈簧物理回彈、液態拉伸、掃描反白文字、平滑 Hover 膠囊、按壓微縮與雙層點擊漣漪。
/// </summary>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(TabControl))]
[DefaultProperty(nameof(Items))]
[DefaultEvent(nameof(SelectedIndexChanged))]
public class M3SegmentedTabs : M3AnimatedControl
{
    private static readonly string[] DefaultItems = ["VIDEO", "AUDIO", "OPTION"];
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

    [Category("Action"), Description("選中的分頁索引變更時觸發。")]
    public event EventHandler? SelectedIndexChanged;

    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [AllowNull]
    public override string Text
    {
        get => base.Text;
        set => base.Text = value ?? string.Empty;
    }

    [Category("M3 Expressive"), Description("分頁標籤文字陣列。")]
    [Localizable(true)]
    [RefreshProperties(RefreshProperties.All)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string[] Items
    {
        get;
        set
        {
            field = value ?? [];
            if (field.Length == 0)
            {
                SelectedIndex = 0;
            }
            else if (SelectedIndex >= field.Length)
            {
                SelectedIndex = field.Length - 1;
            }
            Invalidate();
        }
    } = [.. DefaultItems];
    private bool ShouldSerializeItems() => !Items.AsSpan().SequenceEqual(DefaultItems);
    private void ResetItems() => Items = [.. DefaultItems];

    [Category("M3 Expressive"), Description("目前選中的分頁索引。"), DefaultValue(0)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int SelectedIndex
    {
        get;
        set
        {
            if (value < 0 || value >= Items.Length || value == field) return;
            field = value;
            if (IsHandleCreated && !DesignMode && EnableAnimation)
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

    [Category("M3 Expressive"), Description("外框與滑塊圓角半徑 (px)，設為 -1 自動使用膠囊全圓角。"), DefaultValue(-1)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int CornerRadius
    {
        get;
        set { field = Math.Max(-1, value); Invalidate(); }
    } = -1;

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

    [Category("M3 Expressive"), Description("未選中分頁的文字顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color TextColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.TextSecondary;
    private bool ShouldSerializeTextColor() => TextColor != M3Palette.TextSecondary;
    private void ResetTextColor() => TextColor = M3Palette.TextSecondary;

    [Category("M3 Expressive"), Description("滑鼠懸停分頁的文字顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color HoverTextColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.TextPrimary;
    private bool ShouldSerializeHoverTextColor() => HoverTextColor != M3Palette.TextPrimary;
    private void ResetHoverTextColor() => HoverTextColor = M3Palette.TextPrimary;

    [Category("M3 Expressive"), Description("選中分頁的文字顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color SelectedTextColor
    {
        get;
        set { field = value; Invalidate(); }
    } = Color.White;
    private bool ShouldSerializeSelectedTextColor() => SelectedTextColor != Color.White;
    private void ResetSelectedTextColor() => SelectedTextColor = Color.White;

    protected override Size DefaultSize => new(330, 42);
    protected override Size DefaultMinimumSize => new(260, 38);
    protected override Cursor DefaultCursor => Cursors.Hand;

    public M3SegmentedTabs() : base(supportsTransparent: true)
    {
        Font = M3Fonts.GetMono(9.5F, FontStyle.Regular);
    }

    protected override void OnEnableAnimationChanged()
    {
        if (!EnableAnimation)
        {
            _pillSpring.Snap(SelectedIndex);
            _hoverAlpha = _hoveredIndex >= 0 && _hoveredIndex != SelectedIndex ? 1f : 0f;
            _pressAmount = 0f;
            _rippleActive = false;
            _sheenPos = 2f;
        }
        base.OnEnableAnimationChanged();
    }

    protected override bool HasPendingAnimation() =>
        EnableAnimation &&
        (Math.Abs(_pillSpring.Value - SelectedIndex) > 0.002f ||
         Math.Abs(_pillSpring.Velocity) > 0.01f ||
         _rippleActive ||
         _sheenPos < 1.35f);

    protected override bool StepAnimation(float dt)
    {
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

        return keepRunning;
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        if (!DesignMode)
            MinimumSize = new Size(this.ScalePx(260), this.ScalePx(38));
    }

    protected override void RescaleConstantsForDpi(int deviceDpiOld, int deviceDpiNew)
    {
        base.RescaleConstantsForDpi(deviceDpiOld, deviceDpiNew);
        MinimumSize = new Size(this.ScalePx(260), this.ScalePx(38));
    }

    public override Size GetPreferredSize(Size proposedSize) =>
        DesignMode ? Size : new(Math.Max(Width, this.ScalePx(260)), Math.Max(Height, this.ScalePx(38)));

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
            if (EnableAnimation)
            {
                StartAnimation();
            }
            else
            {
                _hoverPos = idx;
                _hoverAlpha = idx != SelectedIndex ? 1f : 0f;
            }
            Invalidate();
        }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hoveredIndex = -1;
        _isPressed = false;
        if (EnableAnimation)
        {
            StartAnimation();
        }
        else
        {
            _hoverAlpha = 0f;
            _pressAmount = 0f;
        }
        Invalidate();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left || Items.Length == 0 || Width <= 0) return;

        _isPressed = true;
        if (EnableAnimation)
        {
            _rippleOrigin = new PointF(e.X, e.Y);
            _rippleProgress = 0f;
            _rippleActive = true;
            StartAnimation();
        }

        int clicked = Math.Clamp((int)(e.X / (Width / (float)Items.Length)), 0, Items.Length - 1);
        SelectedIndex = clicked;
        Invalidate();
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (_isPressed)
        {
            _isPressed = false;
            if (EnableAnimation) StartAnimation();
            else Invalidate();
        }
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

        float outerRadius = CornerRadius >= 0 ? Math.Min(CornerRadius * s, outer.Height / 2f) : outer.Height / 2f;
        using var outerPath = M3Palette.CreateRoundedRect(outer, outerRadius);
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
        float innerRadius = CornerRadius >= 0 ? Math.Max(0f, outerRadius - pad) : basePillHeight / 2f;

        var clipState = g.Save();
        g.SetClip(outerPath);

        // 平滑跟隨 Hover 膠囊
        if (_hoverAlpha > 0.01f && !DesignMode)
        {
            float hoverX = innerLeft + _hoverPos * segWidth;
            var hoverRect = new RectangleF(hoverX, basePillTop, segWidth, basePillHeight);
            int alpha = Math.Clamp((int)(_hoverAlpha * 34f), 0, 255);
            using var hoverPath = M3Palette.CreateRoundedRect(hoverRect, innerRadius);
            using var hoverBrush = new SolidBrush(Color.FromArgb(alpha, IndicatorColor));
            g.FillPath(hoverBrush, hoverPath);
        }

        // 軌道層淡紅點擊漣漪
        if (_rippleActive && !DesignMode)
            g.DrawRipple(_rippleOrigin, _rippleProgress, MathF.Max(segWidth * 0.95f, outer.Height * 1.4f), IndicatorColor, maxAlpha: 42f);

        // Layer 1：滑塊外側文字
        var sf = M3Palette.GetTypographicFormat(StringAlignment.Center);
        for (int i = 0; i < Items.Length; i++)
        {
            var itemRect = new RectangleF(innerLeft + i * segWidth, basePillTop, segWidth, basePillHeight);
            float hoverWeight = (_hoveredIndex == i && !DesignMode) ? Math.Max(0.5f, _hoverAlpha) : 0f;
            Color textColor = TextColor.Blend(HoverTextColor, hoverWeight);
            using var brush = new SolidBrush(textColor);
            g.DrawString(Items[i], Font, brush, itemRect, sf);
        }

        // 液態拉伸＋按壓微縮紅膠囊幾何
        bool animateNow = EnableAnimation && !DesignMode;
        float pos = animateNow ? _pillSpring.Value : SelectedIndex;
        float speedNorm = animateNow ? Math.Clamp(Math.Abs(_pillSpring.Velocity) / 10f, 0f, 1f) : 0f;
        float stretchX = segWidth * 0.14f * speedNorm;
        float squishY = 1.8f * s * speedNorm;
        float pressInsetX = 1.6f * s * (animateNow ? _pressAmount : 0f);
        float pressInsetY = 1.1f * s * (animateNow ? _pressAmount : 0f);

        float centerX = innerLeft + (pos + 0.5f) * segWidth;
        float pillW = Math.Max(8f, segWidth + stretchX - pressInsetX * 2f);
        float pillH = Math.Max(4f, basePillHeight - squishY * 2f - pressInsetY * 2f);
        float pillLeft = Math.Clamp(centerX - pillW / 2f, innerLeft, innerRight - pillW);
        float pillTop = basePillTop + (basePillHeight - pillH) / 2f;

        var pillRect = new RectangleF(pillLeft, pillTop, pillW, pillH);
        Color activeFill = IndicatorColor.Blend(M3Palette.PrimaryPressed, animateNow ? _pressAmount * 0.45f : 0f);
        float pillRadius = CornerRadius >= 0 ? Math.Min(innerRadius, pillH / 2f) : pillH / 2f;

        using var pillPath = M3Palette.CreateRoundedRect(pillRect, pillRadius);
        using (var pillBrush = new SolidBrush(activeFill))
        {
            g.FillPath(pillBrush, pillPath);
        }

        // Layer 2：裁切於膠囊內的流光、白色漣漪與掃描反白文字
        g.SetClip(pillPath, CombineMode.Intersect);

        if (_sheenPos > -0.35f && _sheenPos < 1.35f && animateNow)
            g.DrawSheen(clipPath: null, pillRect, _sheenPos, widthRatio: 0.55f, centerAlpha: 72, angle: 25f);

        if (_rippleActive && animateNow)
            g.DrawRipple(_rippleOrigin, _rippleProgress, MathF.Max(pillRect.Width * 0.95f, pillRect.Height * 1.5f), Color.White, maxAlpha: 90f);

        using (var selectedBrush = new SolidBrush(SelectedTextColor))
        {
            for (int i = 0; i < Items.Length; i++)
            {
                var itemRect = new RectangleF(innerLeft + i * segWidth, basePillTop, segWidth, basePillHeight);
                g.DrawString(Items[i], Font, selectedBrush, itemRect, sf);
            }
        }

        g.Restore(clipState);

        using var borderPen = new Pen(BorderColor, Math.Max(1f, s));
        g.DrawPath(borderPen, outerPath);
    }
}
