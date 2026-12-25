using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace YTDLPGUI.Controls;

/// <summary>下載狀態統計小卡（支援數值變動脈衝底色、流光掃過與 M3 Expressive 彈簧浮起／隱藏動畫）。</summary>
[ToolboxItem(true)]
[DefaultProperty(nameof(ValueText))]
[DefaultEvent(nameof(Click))]
public class M3StatCard : M3AnimatedControl
{
    private M3RevealAnimator _reveal = M3RevealAnimator.CreateRevealed();
    private bool _hovered;
    private float _pulse;
    private float _sheenPos = 1.5f;

    [Category("M3 Expressive"), Description("上方小標題文字。"), DefaultValue("")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string Caption
    {
        get;
        set
        {
            string next = value ?? string.Empty;
            if (field == next) return;
            field = next;
            Invalidate();
        }
    } = string.Empty;

    [Category("M3 Expressive"), Description("下方顯示的數值文字。"), DefaultValue("")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string ValueText
    {
        get;
        set
        {
            string next = value ?? string.Empty;
            if (field == next) return;
            bool hadValue = !string.IsNullOrEmpty(field);
            field = next;
            if (EnableAnimation && hadValue && IsHandleCreated && Visible && !DesignMode && _reveal.IsRevealed && _reveal.Alpha > 0.25f)
                TriggerPulse();
            Invalidate();
        }
    } = string.Empty;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsRevealed => _reveal.IsRevealed;

    /// <summary>以 M3 Expressive 彈簧浮起＋微縮放淡入，或無回彈平滑下沉淡出切換小卡顯示狀態。</summary>
    public void SetRevealed(bool revealed, int delayMs = 0, bool immediate = false)
    {
        bool needsAnim = _reveal.SetRevealed(revealed, delayMs, immediate, disableAnimation: DesignMode || !EnableAnimation);
        if (!revealed && (immediate || DesignMode || !EnableAnimation))
        {
            _pulse = 0f;
            _sheenPos = 1.5f;
            StopAnimation();
            Invalidate();
            return;
        }

        if (needsAnim)
            StartAnimation();
        else
            Invalidate();
    }

    [Category("M3 Expressive"), Description("小卡圓角半徑 (px)。"), DefaultValue(14)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int CornerRadius
    {
        get;
        set { field = Math.Max(0, value); Invalidate(); }
    } = 14;

    [Category("M3 Expressive"), Description("外框線條寬度 (px)，設為 0 隱藏外框。"), DefaultValue(1f)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public float BorderWidth
    {
        get;
        set { field = Math.Max(0f, value); Invalidate(); }
    } = 1f;

    [Category("M3 Expressive"), Description("滑鼠懸停時是否顯示微高亮效果。"), DefaultValue(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool HoverEnabled
    {
        get;
        set { field = value; Invalidate(); }
    } = true;

    [Category("M3 Expressive"), Description("小卡預設底色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color SurfaceColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.PrimaryTonal;
    private bool ShouldSerializeSurfaceColor() => SurfaceColor != M3Palette.PrimaryTonal;
    private void ResetSurfaceColor() => SurfaceColor = M3Palette.PrimaryTonal;

    [Category("M3 Expressive"), Description("數值更新脈衝動畫高亮底色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color PulseColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.PrimaryTonalPulse;
    private bool ShouldSerializePulseColor() => PulseColor != M3Palette.PrimaryTonalPulse;
    private void ResetPulseColor() => PulseColor = M3Palette.PrimaryTonalPulse;

    [Category("M3 Expressive"), Description("小卡外框顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color BorderColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.PrimaryBorder;
    private bool ShouldSerializeBorderColor() => BorderColor != M3Palette.PrimaryBorder;
    private void ResetBorderColor() => BorderColor = M3Palette.PrimaryBorder;

    [Category("M3 Expressive"), Description("懸停與脈衝時的外框強調顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color AccentColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.Primary;
    private bool ShouldSerializeAccentColor() => AccentColor != M3Palette.Primary;
    private void ResetAccentColor() => AccentColor = M3Palette.Primary;

    [Category("M3 Expressive"), Description("小標題文字顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color CaptionColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.TextSecondary;
    private bool ShouldSerializeCaptionColor() => CaptionColor != M3Palette.TextSecondary;
    private void ResetCaptionColor() => CaptionColor = M3Palette.TextSecondary;

    [Category("M3 Expressive"), Description("數值文字顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color ValueColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.TextPrimary;
    private bool ShouldSerializeValueColor() => ValueColor != M3Palette.TextPrimary;
    private void ResetValueColor() => ValueColor = M3Palette.TextPrimary;

    [Category("M3 Expressive"), Description("純英數數值文字是否以等寬字型（Monospace）繪製以防數字跳動。"), DefaultValue(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool UseMonoValueFont
    {
        get;
        set { if (field == value) return; field = value; Invalidate(); }
    } = true;

    public M3StatCard() : base(supportsTransparent: false, timerIntervalMs: 16)
    {
        BackColor = M3Palette.Card;
        Size = new Size(140, 52);
    }

    protected override bool HasPendingAnimation() =>
        _reveal.HasPending() || (_reveal.IsVisibleNow && (_pulse > 0f || _sheenPos <= 1.4f));

    protected override bool StepAnimation(float dt)
    {
        bool keepRunning = _reveal.Step(
            dt,
            enterStiffness: 72f,
            enterDamping: 11.8f,
            enterAlphaSpeed: 4.2f,
            exitPosSpeed: 5.5f,
            exitAlphaSpeed: 6.0f);

        // 脈衝與掃光僅在可見時推進，完全隱藏後清零避免空轉
        if (_reveal.IsVisibleNow)
        {
            if (_pulse > 0f)
            {
                _pulse = Math.Max(0f, _pulse - 3.4f * dt);
                if (_pulse > 0f) keepRunning = true;
            }
            if (_sheenPos <= 1.4f)
            {
                _sheenPos += 4.7f * dt;
                if (_sheenPos <= 1.4f) keepRunning = true;
            }
        }
        else
        {
            _pulse = 0f;
            _sheenPos = 1.5f;
        }

        return keepRunning;
    }

    private void TriggerPulse()
    {
        _pulse = 1f;
        if (_sheenPos > 1.1f || _sheenPos < -0.35f)
            _sheenPos = -0.35f;
        StartAnimation();
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        _hovered = true;
        if (HoverEnabled && _reveal.Alpha > 0.05f) Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hovered = false;
        if (HoverEnabled && _reveal.Alpha > 0.05f) Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(BackColor);

        float alpha = DesignMode ? 1f : Math.Clamp(_reveal.Alpha, 0f, 1f);
        float springVal = DesignMode ? 1f : _reveal.SpringValue;
        if (alpha <= 0.005f)
            return;

        bool isTransforming = !DesignMode && Math.Abs(springVal - 1f) > 0.002f;
        g.TextRenderingHint = isTransforming ? TextRenderingHint.AntiAlias : TextRenderingHint.ClearTypeGridFit;

        float s = this.DpiScale;
        GraphicsState? transformState = null;
        if (isTransforming)
        {
            transformState = g.Save();
            float scale = 0.92f + 0.08f * Math.Min(springVal, 1.04f);
            float offsetY = (1f - springVal) * 11f * s;
            float cx = Width * 0.5f;
            float cy = Height * 0.5f;
            g.TranslateTransform(cx, cy + offsetY);
            g.ScaleTransform(scale, scale);
            g.TranslateTransform(-cx, -cy);
        }

        float inset = 1.5f * s;
        var rect = new RectangleF(inset, inset, Width - inset * 2 - 1f, Height - inset * 2 - 1f);

        float highlight = Math.Max(_pulse, HoverEnabled && _hovered && _reveal.IsRevealed ? 0.35f : 0f);
        Color rawFill = SurfaceColor.Blend(PulseColor, highlight * 0.65f);
        Color rawBorder = BorderColor.Blend(AccentColor, highlight * 0.55f);

        Color fill = alpha >= 0.995f ? rawFill : BackColor.Blend(rawFill, alpha);
        Color border = alpha >= 0.995f ? rawBorder : BackColor.Blend(rawBorder, alpha);
        Color captionColor = alpha >= 0.995f ? CaptionColor : fill.Blend(CaptionColor, alpha);
        Color valueColor = alpha >= 0.995f ? ValueColor : fill.Blend(ValueColor, alpha);

        using var path = M3Palette.CreateRoundedRect(rect, CornerRadius * s);
        using (var bgBrush = new SolidBrush(fill))
        {
            g.FillPath(bgBrush, path);
        }

        if (_sheenPos > -0.35f && _sheenPos < 1.35f)
            g.DrawSheen(path, rect, _sheenPos, widthRatio: 0.45f, centerAlpha: (int)Math.Round(115 * alpha));

        if (BorderWidth > 0f)
        {
            using var pen = new Pen(border, Math.Max(1f, BorderWidth * s));
            g.DrawPath(pen, path);
        }

        using var captionBrush = new SolidBrush(captionColor);
        using var valueBrush = new SolidBrush(valueColor);
        var sf = M3Palette.GetTypographicFormat(ellipsis: true);

        float padX = 12f * s;
        float padY = 5f * s;
        float halfH = Math.Max(1f, (Height - padY * 2) / 2f);
        g.DrawString(Caption, M3Fonts.GetUi(8F, FontStyle.Bold), captionBrush, new RectangleF(padX, padY, Width - padX * 2, halfH), sf);
        Font valueFont = M3Fonts.GetForText(ValueText, 10.5F, FontStyle.Bold, preferMono: UseMonoValueFont);
        g.DrawString(ValueText, valueFont, valueBrush, new RectangleF(padX, padY + halfH, Width - padX * 2, halfH), sf);

        if (transformState is not null)
            g.Restore(transformState);
    }
}
