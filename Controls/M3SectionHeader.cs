using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace YTDLPGUI.Controls;

/// <summary>M3 區段標題（含左側強調色條與底部分隔線）。</summary>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(Label))]
[DefaultProperty(nameof(Text))]
public class M3SectionHeader : Control
{
    [Category("M3 Expressive"), Description("標題文字與左側強調條顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color AccentColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.Primary;
    private bool ShouldSerializeAccentColor() => AccentColor != M3Palette.Primary;
    private void ResetAccentColor() => AccentColor = M3Palette.Primary;

    [Category("M3 Expressive"), Description("標題文字顏色（Empty 代表跟隨 AccentColor）。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color TextColor
    {
        get;
        set { field = value; Invalidate(); }
    } = Color.Empty;
    private bool ShouldSerializeTextColor() => !TextColor.IsEmpty;
    private void ResetTextColor() => TextColor = Color.Empty;

    [Category("M3 Expressive"), Description("底部分隔線顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color DividerColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.Border;
    private bool ShouldSerializeDividerColor() => DividerColor != M3Palette.Border;
    private void ResetDividerColor() => DividerColor = M3Palette.Border;

    [Category("M3 Expressive"), Description("左側圓角強調條寬度 (px)。"), DefaultValue(4.5f)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public float AccentBarWidth
    {
        get;
        set { field = Math.Max(0f, value); Invalidate(); }
    } = 4.5f;

    [Category("M3 Expressive"), Description("是否顯示底部細分隔線。"), DefaultValue(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool ShowDivider
    {
        get;
        set { field = value; Invalidate(); }
    } = true;

    protected override Size DefaultSize => new(200, 36);

    private bool ShouldSerializeBackColor() => BackColor != Color.Transparent;
    public override void ResetBackColor() => BackColor = Color.Transparent;

    public M3SectionHeader()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Font = M3Fonts.GetUi(12.5F, FontStyle.Bold);
    }

    public override Size GetPreferredSize(Size proposedSize) =>
        DesignMode ? Size : new(Math.Max(Width, this.ScalePx(160)), Math.Max(Height, this.ScalePx(36)));

    protected override void OnTextChanged(EventArgs e)
    {
        base.OnTextChanged(e);
        Invalidate();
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
        float barW = AccentBarWidth * s;
        if (barW > 0)
        {
            using var barPath = M3Palette.CreateRoundedRect(new RectangleF(0, 6f * s, barW, Math.Max(4f * s, Height - 18f * s)), barW / 2f);
            using var barBrush = new SolidBrush(AccentColor);
            g.FillPath(barBrush, barPath);
        }

        if (ShowDivider)
        {
            using var linePen = new Pen(DividerColor, Math.Max(1f, s));
            g.DrawLine(linePen, 0, Height - 2f * s, Width, Height - 2f * s);
        }

        Color fg = TextColor.IsEmpty ? AccentColor : TextColor;
        using var textBrush = new SolidBrush(fg);
        float leftPad = barW > 0 ? barW + 9.5f * s : 0f;
        g.DrawString(Text, Font, textBrush, new RectangleF(leftPad, 0, Width - leftPad, Height - 4f * s), M3Palette.GetTypographicFormat());
    }
}
