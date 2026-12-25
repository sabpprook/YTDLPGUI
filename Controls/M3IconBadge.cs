using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace YTDLPGUI.Controls;

/// <summary>M3 圓形符號徽章控制項（如資訊提示圖示）。</summary>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(PictureBox))]
[DefaultProperty(nameof(Glyph))]
[DefaultEvent(nameof(Click))]
public class M3IconBadge : Control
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

    [Category("M3 Expressive"), Description("徽章中央顯示的符號文字（如 i、!、?）。"), DefaultValue("i")]
    [Localizable(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string Glyph
    {
        get;
        set { field = value ?? string.Empty; Invalidate(); }
    } = "i";

    [Category("M3 Expressive"), Description("圓形徽章底色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color BadgeBackColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.PrimaryTonal;
    private bool ShouldSerializeBadgeBackColor() => BadgeBackColor != M3Palette.PrimaryTonal;
    private void ResetBadgeBackColor() => BadgeBackColor = M3Palette.PrimaryTonal;

    [Category("M3 Expressive"), Description("中央符號文字顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color GlyphColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.Primary;
    private bool ShouldSerializeGlyphColor() => GlyphColor != M3Palette.Primary;
    private void ResetGlyphColor() => GlyphColor = M3Palette.Primary;

    [Category("M3 Expressive"), Description("外框線條顏色（Empty 代表不繪製外框）。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color BorderColor
    {
        get;
        set { field = value; Invalidate(); }
    } = Color.Empty;
    private bool ShouldSerializeBorderColor() => !BorderColor.IsEmpty;
    private void ResetBorderColor() => BorderColor = Color.Empty;

    [Category("M3 Expressive"), Description("外框線條寬度 (px)，設為 0 隱藏外框。"), DefaultValue(0f)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public float BorderWidth
    {
        get;
        set { field = Math.Max(0f, value); Invalidate(); }
    } = 0f;

    protected override Size DefaultSize => new(32, 32);

    private bool ShouldSerializeBackColor() => BackColor != Color.Transparent;
    public override void ResetBackColor() => BackColor = Color.Transparent;

    public M3IconBadge()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Font = M3Fonts.GetUi(11F, FontStyle.Bold);
    }

    public override Size GetPreferredSize(Size proposedSize)
    {
        if (DesignMode) return Size;
        int min = this.ScalePx(24);
        return new Size(Math.Max(Width, min), Math.Max(Height, min));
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
        float inset = Math.Max(1f, BorderWidth * 0.5f) * s;
        var rect = new RectangleF(inset, inset, Width - inset * 2 - 1f, Height - inset * 2 - 1f);
        using (var bgBrush = new SolidBrush(BadgeBackColor))
        {
            g.FillEllipse(bgBrush, rect);
        }

        if (!BorderColor.IsEmpty && BorderWidth > 0f)
        {
            using var pen = new Pen(BorderColor, BorderWidth * s);
            g.DrawEllipse(pen, rect);
        }

        if (!string.IsNullOrEmpty(Glyph))
        {
            using var brush = new SolidBrush(GlyphColor);
            g.DrawString(Glyph, Font, brush, rect, M3Palette.GetTypographicFormat(StringAlignment.Center));
        }
    }
}
