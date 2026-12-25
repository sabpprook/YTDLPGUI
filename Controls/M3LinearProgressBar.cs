using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing.Drawing2D;

namespace YTDLPGUI.Controls;

/// <summary>M3 圓角線性進度條，支援平滑插值推進、下載中流光掃描與垂直膠囊厚度膨脹浮現／收合動畫。</summary>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(ProgressBar))]
[DefaultProperty(nameof(Value))]
public class M3LinearProgressBar : M3AnimatedControl
{
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [AllowNull]
    public override string Text
    {
        get => base.Text;
        set => base.Text = value ?? string.Empty;
    }
    private M3RevealAnimator _reveal = M3RevealAnimator.CreateRevealed();
    private float _displayValue;
    private float _shimmerPhase;

    [Category("M3 Expressive"), Description("進度百分比 (0~100)。"), DefaultValue(0)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int Value
    {
        get;
        set
        {
            int clamped = Math.Clamp(value, 0, 100);
            if (field == clamped) return;
            field = clamped;
            if (field == 0 || DesignMode || !EnableAnimation || !_reveal.IsVisibleNow)
                _displayValue = field;
            if (EnableAnimation && (_reveal.IsVisibleNow || _reveal.IsDelaying))
                StartAnimation();
            Invalidate();
        }
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsRevealed => _reveal.IsRevealed;

    /// <summary>以垂直厚度膨脹與淡入／淡出動畫切換進度條顯示狀態（保留版面佔位不觸發容器重排）。</summary>
    public void SetRevealed(bool revealed, int delayMs = 0, bool immediate = false)
    {
        bool needsAnim = _reveal.SetRevealed(revealed, delayMs, immediate, disableAnimation: DesignMode || !EnableAnimation);
        if (!revealed && (immediate || DesignMode || !EnableAnimation))
        {
            StopAnimation();
            Invalidate();
            return;
        }

        if (needsAnim || (revealed && NeedsContinuousAnim()))
            StartAnimation();
        else
            Invalidate();
    }

    [Category("M3 Expressive"), Description("進度條底軌顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color TrackColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.PrimaryTonal;
    private bool ShouldSerializeTrackColor() => TrackColor != M3Palette.PrimaryTonal;
    private void ResetTrackColor() => TrackColor = M3Palette.PrimaryTonal;

    [Category("M3 Expressive"), Description("進度條填充顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color FillColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.Primary;
    private bool ShouldSerializeFillColor() => FillColor != M3Palette.Primary;
    private void ResetFillColor() => FillColor = M3Palette.Primary;

    [Category("M3 Expressive"), Description("自訂圓角半徑 (px)，設為 -1 自動使用膠囊全圓角。"), DefaultValue(-1)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int CornerRadius
    {
        get;
        set { field = Math.Max(-1, value); Invalidate(); }
    } = -1;

    [Category("M3 Expressive"), Description("下載進行中是否顯示流光動畫。"), DefaultValue(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool EnableShimmer
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            if (field && EnableAnimation && _reveal.IsRevealed && NeedsContinuousAnim())
                StartAnimation();
            Invalidate();
        }
    } = true;

    protected override Size DefaultSize => new(200, 10);

    public M3LinearProgressBar() : base(supportsTransparent: false)
    {
        BackColor = M3Palette.Card;
    }

    private bool NeedsContinuousAnim() =>
        EnableAnimation && ((EnableShimmer && Value is > 0 and < 100) || Math.Abs(Value - _displayValue) >= 0.2f);

    protected override bool HasPendingAnimation() =>
        _reveal.HasPending() || (_reveal.IsRevealed && NeedsContinuousAnim());

    protected override bool StepAnimation(float dt)
    {
        bool keepRunning = _reveal.Step(
            dt,
            enterStiffness: 75f,
            enterDamping: 14.5f,
            enterAlphaSpeed: 4.5f,
            exitPosSpeed: 6.5f,
            exitAlphaSpeed: 6.0f);

        // 僅在可見時推進進度條填充與流光；完全隱藏後停止計時器以省電
        if (_reveal.IsVisibleNow)
        {
            float stepScale = dt / 0.016f;
            float diff = Value - _displayValue;
            if (Math.Abs(diff) < 0.2f)
            {
                _displayValue = Value;
            }
            else
            {
                _displayValue += diff * (1f - MathF.Pow(1f - 0.22f, stepScale));
                keepRunning = true;
            }

            if (EnableShimmer && Value is > 0 and < 100)
            {
                _shimmerPhase = (_shimmerPhase + 0.035f * stepScale) % 1.6f;
                keepRunning = true;
            }
        }

        return keepRunning;
    }

    public override Size GetPreferredSize(Size proposedSize) =>
        DesignMode ? Size : new(Width, Math.Max(Height, this.ScalePx(8)));

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(BackColor);

        float alpha = DesignMode ? 1f : Math.Clamp(_reveal.Alpha, 0f, 1f);
        float scaleY = DesignMode ? 1f : Math.Clamp(_reveal.SpringValue, 0f, 1f);
        if (alpha <= 0.005f || scaleY <= 0.005f)
            return;

        float fullH = Math.Max(1f, Height - 1f);
        float curH = Math.Max(1f, fullH * scaleY);
        float topY = (fullH - curH) * 0.5f;
        var trackRect = new RectangleF(0f, topY, Math.Max(1f, Width - 1f), curH);
        float radius = CornerRadius >= 0 ? Math.Min(CornerRadius * this.DpiScale, curH / 2f) : curH / 2f;

        Color trackColor = alpha >= 0.995f ? TrackColor : BackColor.Blend(TrackColor, alpha);
        Color fillColor = alpha >= 0.995f ? FillColor : BackColor.Blend(FillColor, alpha);

        g.FillAndStrokeRoundedRect(trackRect, radius, trackColor);

        if (_displayValue > 0.2f)
        {
            float fillWidth = Math.Max(curH, trackRect.Width * (_displayValue / 100f));
            var fillRect = new RectangleF(0f, topY, Math.Min(fillWidth, trackRect.Width), curH);
            using var fillPath = M3Palette.CreateRoundedRect(fillRect, radius);
            using (var fillBrush = new SolidBrush(fillColor))
            {
                g.FillPath(fillBrush, fillPath);
            }

            if (EnableShimmer && Value is > 0 and < 100 && fillRect.Width > this.ScaleF(30f))
            {
                float centerNorm = _shimmerPhase - 0.3f + (Math.Min(this.ScaleF(90f), fillRect.Width * 0.5f) / fillRect.Width) * 0.5f;
                g.DrawSheen(
                    fillPath,
                    fillRect,
                    centerNorm,
                    widthRatio: 0.5f,
                    centerAlpha: (int)Math.Round(95 * alpha),
                    maxWidthPx: this.ScaleF(90f));
            }
        }
    }
}
