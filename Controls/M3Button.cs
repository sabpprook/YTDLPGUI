using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace YTDLPGUI.Controls;

public enum M3ButtonStyle
{
    Filled,
    Tonal,
    NeutralTonal,
    Outlined
}

public enum M3VectorIcon
{
    None,
    Update,
    Console
}

/// <summary>M3 Expressive 膠囊按鈕，支援四種樣式、按壓形變回饋、圖示染色與新版本翠綠脈衝圓點提示。</summary>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(Button))]
[DefaultProperty(nameof(Text))]
[DefaultEvent(nameof(Click))]
public class M3Button : M3AnimatedControl
{
    private static readonly Color DefaultPulseDotColor = Color.FromArgb(16, 185, 129);

    private float _pulsePhase;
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

    [Category("M3 Expressive"), Description("內建向量圖示種類（優先於一般點陣 Icon，不需外部圖片資源）。"), DefaultValue(M3VectorIcon.None)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public M3VectorIcon VectorIcon
    {
        get;
        set { if (field == value) return; field = value; Invalidate(); }
    } = M3VectorIcon.None;

    [Category("M3 Expressive"), Description("右上角狀態提示小圓點顏色（Empty 代表不顯示）。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color BadgeColor
    {
        get;
        set { if (field == value) return; field = value; Invalidate(); }
    } = Color.Empty;
    private bool ShouldSerializeBadgeColor() => !BadgeColor.IsEmpty;
    private void ResetBadgeColor() => BadgeColor = Color.Empty;

    [Category("M3 Expressive"), Description("按鈕圖示尺寸 (96 DPI 邏輯像素)。"), DefaultValue(16)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int IconSize
    {
        get;
        set { field = Math.Clamp(value, 8, 48); Invalidate(); }
    } = 16;

    [Category("M3 Expressive"), Description("圖示與文字之間的水平間距 (96 DPI 邏輯像素)。"), DefaultValue(7)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int IconSpacing
    {
        get;
        set { field = Math.Max(0, value); Invalidate(); }
    } = 7;

    [Category("M3 Expressive"), Description("自訂圓角半徑 (px)，設為 -1 自動使用膠囊全圓角。"), DefaultValue(-1)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int CornerRadius
    {
        get;
        set { field = Math.Max(-1, value); Invalidate(); }
    } = -1;

    [Category("M3 Expressive"), Description("外框線條寬度 (px)，僅適用於 Outlined 或脈衝高亮狀態。"), DefaultValue(1.3f)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public float BorderWidth
    {
        get;
        set { field = Math.Max(0f, value); Invalidate(); }
    } = 1.3f;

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

    [Category("M3 Expressive"), Description("覆寫滑鼠懸停時的背景色（Empty 代表自動計算）。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color HoverFillColor
    {
        get;
        set { field = value; Invalidate(); }
    } = Color.Empty;
    private bool ShouldSerializeHoverFillColor() => !HoverFillColor.IsEmpty;
    private void ResetHoverFillColor() => HoverFillColor = Color.Empty;

    [Category("M3 Expressive"), Description("覆寫滑鼠按下時的背景色（Empty 代表自動計算）。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color PressedFillColor
    {
        get;
        set { field = value; Invalidate(); }
    } = Color.Empty;
    private bool ShouldSerializePressedFillColor() => !PressedFillColor.IsEmpty;
    private void ResetPressedFillColor() => PressedFillColor = Color.Empty;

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
            if (field && EnableAnimation)
                StartAnimation();
            else
                StopAnimation();
            Invalidate();
        }
    }

    [Category("M3 Expressive"), Description("閃爍提示圓點顏色（預設翠綠色）。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color PulseDotColor
    {
        get;
        set { field = value; Invalidate(); }
    } = DefaultPulseDotColor;
    private bool ShouldSerializePulseDotColor() => PulseDotColor != DefaultPulseDotColor;
    private void ResetPulseDotColor() => PulseDotColor = DefaultPulseDotColor;

    protected override Size DefaultSize => new(110, 38);
    protected override Cursor DefaultCursor => Cursors.Hand;

    public M3Button() : base(supportsTransparent: true)
    {
        Font = M3Fonts.GetUi(9.5F, FontStyle.Bold);
    }

    protected override bool HasPendingAnimation() => EnableAnimation && HighlightPulse;

    protected override bool StepAnimation(float dt)
    {
        if (!HighlightPulse || !EnableAnimation)
            return false;

        _pulsePhase = (_pulsePhase + 0.76f * dt) % 1f;
        return true;
    }

    public override Size GetPreferredSize(Size proposedSize)
    {
        if (DesignMode)
            return Size;

        Size textSize = string.IsNullOrEmpty(Text) ? Size.Empty : TextRenderer.MeasureText(Text, Font);
        bool showPulseDot = HighlightPulse && Enabled;
        bool hasIcon = !showPulseDot && (VectorIcon != M3VectorIcon.None || Icon is not null);
        int extraW = showPulseDot
            ? this.ScalePx(8) + (string.IsNullOrEmpty(Text) ? 0 : this.ScalePx(7))
            : (hasIcon ? this.ScalePx(IconSize) + (string.IsNullOrEmpty(Text) ? 0 : this.ScalePx(IconSpacing)) : 0);

        int contentW = string.IsNullOrEmpty(Text) && hasIcon
            ? Math.Max(this.ScalePx(36), extraW + this.ScalePx(16))
            : textSize.Width + extraW + this.ScalePx(28);
        int contentH = textSize.Height + this.ScalePx(12);
        return new Size(Math.Max(Width, contentW), Math.Max(Height, contentH));
    }

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hovered = true; Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hovered = false; _pressed = false; Invalidate(); }
    protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); if (e.Button == MouseButtons.Left) { _pressed = true; Invalidate(); } }
    protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); _pressed = false; Invalidate(); }
    protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Cursor = Enabled ? Cursors.Hand : Cursors.Default; Invalidate(); }
    protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }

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
                bg = _pressed ? CustomFillColor.Blend(Color.Black, 0.18f) :
                     (_hovered ? CustomFillColor.Blend(Color.Black, 0.08f) : CustomFillColor);
            }
        }

        if (Enabled && _pressed && !PressedFillColor.IsEmpty)
            bg = PressedFillColor;
        else if (Enabled && _hovered && !HoverFillColor.IsEmpty)
            bg = HoverFillColor;

        if (!CustomTextColor.IsEmpty && Enabled)
            fg = CustomTextColor;

        bool showPulseDot = HighlightPulse && Enabled;
        if (showPulseDot)
        {
            float tintRatio = _pressed ? 0.24f : _hovered ? 0.16f : 0.10f;
            bg = Color.White.Blend(PulseDotColor, tintRatio);
            border = Color.White.Blend(PulseDotColor, 0.40f);
            fg = PulseDotColor.Blend(Color.Black, 0.48f);
        }

        float strokeW = border.HasValue && BorderWidth > 0f ? (showPulseDot ? Math.Min(BorderWidth, 1.2f) : BorderWidth) * s : 0f;
        g.FillAndStrokeRoundedRect(rect, radius, bg, border, strokeW);

        var sf = M3Palette.GetTypographicFormat();
        SizeF measured = string.IsNullOrEmpty(Text) ? SizeF.Empty : g.MeasureString(Text, Font, PointF.Empty, sf);
        float dotSize = showPulseDot ? 8f * s : 0f;
        float dotGap = showPulseDot && !string.IsNullOrEmpty(Text) ? 7f * s : 0f;
        bool hasVisualIcon = !showPulseDot && (VectorIcon != M3VectorIcon.None || Icon is not null);
        int iconSize = hasVisualIcon ? this.ScalePx(IconSize) : 0;
        int iconGap = hasVisualIcon && !string.IsNullOrEmpty(Text) ? this.ScalePx(IconSpacing) : 0;
        float totalWidth = dotSize + dotGap + iconSize + iconGap + measured.Width;
        float startX = string.IsNullOrEmpty(Text)
            ? rect.X + (rect.Width - totalWidth) / 2f
            : Math.Max(rect.X + 8f * s, rect.X + (rect.Width - totalWidth) / 2f);
        float centerY = rect.Top + rect.Height / 2f;

        if (showPulseDot)
        {
            float dotCx = startX + dotSize / 2f;

            if (EnableAnimation && !DesignMode)
            {
                // 外擴雷達光環
                float ease = 1f - MathF.Pow(1f - _pulsePhase, 2f);
                float ringDiameter = dotSize + ease * 11f * s;
                int ringAlpha = (int)((1f - ease) * 165f);
                if (ringAlpha > 4)
                {
                    using var ringBrush = new SolidBrush(Color.FromArgb(ringAlpha, PulseDotColor));
                    g.FillEllipse(ringBrush, dotCx - ringDiameter / 2f, centerY - ringDiameter / 2f, ringDiameter, ringDiameter);
                }
            }

            // 呼吸閃爍核心圓點
            int dotAlpha = EnableAnimation && !DesignMode
                ? Math.Clamp((int)((0.55f + 0.45f * MathF.Sin(_pulsePhase * MathF.PI * 2f)) * 255f), 115, 255)
                : 255;
            using var dotBrush = new SolidBrush(Color.FromArgb(dotAlpha, PulseDotColor));
            g.FillEllipse(dotBrush, dotCx - dotSize / 2f, centerY - dotSize / 2f, dotSize, dotSize);

            startX += dotSize + dotGap;
        }
        else if (VectorIcon != M3VectorIcon.None)
        {
            DrawVectorIcon(g, VectorIcon, startX + iconSize / 2f, centerY, iconSize, fg, s);
            startX += iconSize + iconGap;
        }
        else if (Icon is not null)
        {
            int iconY = (int)MathF.Round(centerY - iconSize / 2f);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawTintedIcon(Icon, new Rectangle((int)MathF.Round(startX), iconY, iconSize, iconSize), fg);
            startX += iconSize + iconGap;
        }

        if (!string.IsNullOrEmpty(Text))
        {
            using var textBrush = new SolidBrush(fg);
            g.DrawString(Text, Font, textBrush, new RectangleF(startX, rect.Top, Math.Max(0f, rect.Right - startX), rect.Height), sf);
        }

        if (!BadgeColor.IsEmpty && Enabled && !showPulseDot)
        {
            float badgeDia = 7.5f * s;
            float ringPad = 1.6f * s;
            float bx = rect.Right - badgeDia * 0.72f;
            float by = rect.Top + badgeDia * 0.72f;
            using (var ringBrush = new SolidBrush(M3Palette.Card))
            {
                g.FillEllipse(ringBrush, bx - badgeDia / 2f - ringPad, by - badgeDia / 2f - ringPad, badgeDia + ringPad * 2f, badgeDia + ringPad * 2f);
            }
            using var badgeBrush = new SolidBrush(BadgeColor);
            g.FillEllipse(badgeBrush, bx - badgeDia / 2f, by - badgeDia / 2f, badgeDia, badgeDia);
        }
    }

    private static void DrawVectorIcon(Graphics g, M3VectorIcon kind, float cx, float cy, float size, Color color, float s)
    {
        using var pen = new Pen(color, 1.75f * s)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        };

        switch (kind)
        {
            case M3VectorIcon.Update:
            {
                // 模擬 Windows Update 雙向循環更新弧線與箭頭
                float r = size * 0.41f;
                var arcRect = new RectangleF(cx - r, cy - r, r * 2f, r * 2f);
                g.DrawArc(pen, arcRect, 208f, 136f);
                g.DrawArc(pen, arcRect, 28f, 136f);

                DrawArcArrowHead(g, pen, cx, cy, r, endDeg: 344f, wingLen: 3.1f * s);
                DrawArcArrowHead(g, pen, cx, cy, r, endDeg: 164f, wingLen: 3.1f * s);
                break;
            }
            case M3VectorIcon.Console:
            {
                // 終端機提示字元 >_
                float w = size * 0.38f;
                float h = size * 0.25f;
                g.DrawLines(pen,
                [
                    new PointF(cx - w, cy - h),
                    new PointF(cx - w * 0.12f, cy),
                    new PointF(cx - w, cy + h)
                ]);
                g.DrawLine(pen, cx + w * 0.12f, cy + h, cx + w, cy + h);
                break;
            }
        }
    }

    private static void DrawArcArrowHead(Graphics g, Pen pen, float cx, float cy, float r, float endDeg, float wingLen)
    {
        float rad = endDeg * (MathF.PI / 180f);
        float tx = cx + r * MathF.Cos(rad);
        float ty = cy + r * MathF.Sin(rad);

        // 順時針切線方向為 rad + 90°，箭頭雙翼向後張開 ±38°
        float tangent = rad + MathF.PI / 2f;
        float wing1 = tangent - MathF.PI + 0.62f;
        float wing2 = tangent - MathF.PI - 0.85f;
        g.DrawLine(pen, tx, ty, tx + wingLen * MathF.Cos(wing1), ty + wingLen * MathF.Sin(wing1));
        g.DrawLine(pen, tx, ty, tx + wingLen * MathF.Cos(wing2), ty + wingLen * MathF.Sin(wing2));
    }
}
