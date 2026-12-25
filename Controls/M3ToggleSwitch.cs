using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing.Drawing2D;

namespace YTDLPGUI.Controls;

/// <summary>
/// M3 Expressive 切換開關：支援彈簧物理回彈、液態拉伸、按壓橫向擴張與 Hover 柔和光暈。
/// </summary>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(CheckBox))]
[DefaultProperty(nameof(Checked))]
[DefaultEvent(nameof(CheckedChanged))]
public class M3ToggleSwitch : M3AnimatedControl
{
    private M3Spring _thumbSpring;
    private bool _hovered;
    private float _hoverAmount;
    private bool _pressed;
    private float _pressAmount;

    [Category("Action"), Description("開關切換狀態變更時觸發。")]
    public event EventHandler? CheckedChanged;

    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [AllowNull]
    public override string Text
    {
        get => base.Text;
        set => base.Text = value ?? string.Empty;
    }

    [Category("M3 Expressive"), Description("開關開啟／關閉狀態。"), DefaultValue(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool Checked
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            if (IsHandleCreated && !DesignMode && EnableAnimation)
                StartAnimation();
            else
                _thumbSpring.Snap(field ? 1f : 0f);
            CheckedChanged?.Invoke(this, EventArgs.Empty);
            Invalidate();
        }
    }

    [Category("M3 Expressive"), Description("軌道與圓鈕圓角半徑 (px)，設為 -1 自動使用膠囊全圓角。"), DefaultValue(-1)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int CornerRadius
    {
        get;
        set { field = Math.Max(-1, value); Invalidate(); }
    } = -1;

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
    protected override Cursor DefaultCursor => Cursors.Hand;

    public M3ToggleSwitch() : base(supportsTransparent: true)
    {
    }

    protected override void OnEnableAnimationChanged()
    {
        if (!EnableAnimation)
        {
            _thumbSpring.Snap(Checked ? 1f : 0f);
            _hoverAmount = _hovered && Enabled ? 1f : 0f;
            _pressAmount = 0f;
        }
        base.OnEnableAnimationChanged();
    }

    protected override bool HasPendingAnimation() =>
        EnableAnimation &&
        (Math.Abs(_thumbSpring.Value - (Checked ? 1f : 0f)) > 0.002f ||
         Math.Abs(_thumbSpring.Velocity) > 0.01f);

    protected override bool StepAnimation(float dt)
    {
        bool keepRunning = _thumbSpring.Step(Checked ? 1f : 0f, stiffness: 380f, damping: 26f, dt);
        keepRunning |= M3Anim.StepExp(ref _hoverAmount, _hovered && Enabled ? 1f : 0f, speed: 18f, dt);
        keepRunning |= M3Anim.StepExp(ref _pressAmount, _pressed && Enabled ? 1f : 0f, speed: 26f, dt);
        return keepRunning;
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        if (!DesignMode)
            MinimumSize = new Size(this.ScalePx(48), this.ScalePx(28));
    }

    protected override void RescaleConstantsForDpi(int deviceDpiOld, int deviceDpiNew)
    {
        base.RescaleConstantsForDpi(deviceDpiOld, deviceDpiNew);
        MinimumSize = new Size(this.ScalePx(48), this.ScalePx(28));
    }

    public override Size GetPreferredSize(Size proposedSize) =>
        DesignMode ? Size : new(Math.Max(Width, this.ScalePx(48)), Math.Max(Height, this.ScalePx(28)));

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
        _pressed = false;
        if (EnableAnimation) StartAnimation();
        else { _hoverAmount = 0f; _pressAmount = 0f; Invalidate(); }
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (!Enabled || e.Button != MouseButtons.Left) return;
        _pressed = true;
        if (EnableAnimation) StartAnimation();
        else Invalidate();
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (_pressed)
        {
            _pressed = false;
            if (EnableAnimation) StartAnimation();
            else Invalidate();
        }
    }

    protected override void OnClick(EventArgs e)
    {
        base.OnClick(e);
        if (!Enabled) return;
        Checked = !Checked;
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

        bool animateNow = EnableAnimation && !DesignMode;
        float pos = animateNow ? _thumbSpring.Value : (Checked ? 1f : 0f);
        float clampedPos = Math.Clamp(pos, 0f, 1f);
        float hover = DesignMode ? 0f : _hoverAmount;
        float press = animateNow ? _pressAmount : 0f;

        Color baseTrack = OffColor.Blend(OnColor, clampedPos);
        if (Enabled && hover > 0.01f)
            baseTrack = baseTrack.Blend(clampedPos > 0.5f ? M3Palette.PrimaryHover : M3Palette.BorderHover, hover * 0.25f);
        Color trackColor = Enabled ? baseTrack : Color.FromArgb(110, baseTrack);

        float trackRadius = CornerRadius >= 0 ? Math.Min(CornerRadius * s, trackRect.Height / 2f) : trackRect.Height / 2f;
        using var trackPath = M3Palette.CreateRoundedRect(trackRect, trackRadius);
        using (var trackBrush = new SolidBrush(trackColor))
        {
            g.FillPath(trackBrush, trackPath);
        }

        // 液態拉伸＋按壓橫向擴張圓鈕幾何
        float speedNorm = animateNow ? Math.Clamp(Math.Abs(_thumbSpring.Velocity) / 11f, 0f, 1f) : 0f;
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
        float thumbRadius = CornerRadius >= 0 ? Math.Min(Math.Max(2f * s, trackRadius - pad * 0.5f), thumbH / 2f) : thumbH / 2f;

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
            using var haloPath = M3Palette.CreateRoundedRect(haloRect, Math.Min(thumbRadius + haloExpand * 0.5f, haloRect.Height / 2f));
            using var haloBrush = new SolidBrush(Color.FromArgb(haloAlpha, haloBase));
            g.FillPath(haloBrush, haloPath);
            g.Restore(clipState);
        }

        // 圓鈕下方極淡立體柔影
        if (Enabled)
        {
            var shadowRect = new RectangleF(thumbRect.X, thumbRect.Y + 1.0f * s, thumbRect.Width, thumbRect.Height);
            g.FillAndStrokeRoundedRect(shadowRect, thumbRadius, Color.FromArgb(30, 0, 0, 0));
        }

        g.FillAndStrokeRoundedRect(thumbRect, thumbRadius, Enabled ? ThumbColor : Color.FromArgb(215, ThumbColor));
    }
}
