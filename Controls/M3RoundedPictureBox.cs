using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace YTDLPGUI.Controls;

/// <summary>圓角裁切縮圖預覽框（採 Center-Crop 滿版填滿並繪製細外框）。</summary>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(PictureBox))]
[DefaultProperty(nameof(Image))]
public class M3RoundedPictureBox : PictureBox
{
    [Category("M3 Expressive"), Description("縮圖圓角半徑 (px)。"), DefaultValue(16)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int CornerRadius
    {
        get;
        set { field = Math.Max(0, value); Invalidate(); }
    } = 16;

    [Category("M3 Expressive"), Description("尚未載入縮圖時的佔位提示文字。"), DefaultValue("預覽縮圖")]
    [Localizable(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string PlaceholderText
    {
        get;
        set { field = value ?? string.Empty; Invalidate(); }
    } = "預覽縮圖";

    [Category("M3 Expressive"), Description("無圖片時的預設底色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color PlaceholderColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.NeutralTonal;
    private bool ShouldSerializePlaceholderColor() => PlaceholderColor != M3Palette.NeutralTonal;
    private void ResetPlaceholderColor() => PlaceholderColor = M3Palette.NeutralTonal;

    [Category("M3 Expressive"), Description("佔位提示文字顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color PlaceholderTextColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.TextSecondary;
    private bool ShouldSerializePlaceholderTextColor() => PlaceholderTextColor != M3Palette.TextSecondary;
    private void ResetPlaceholderTextColor() => PlaceholderTextColor = M3Palette.TextSecondary;

    [Category("M3 Expressive"), Description("外框線條顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color BorderColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.Border;
    private bool ShouldSerializeBorderColor() => BorderColor != M3Palette.Border;
    private void ResetBorderColor() => BorderColor = M3Palette.Border;

    [Category("M3 Expressive"), Description("外框線條寬度 (px)，設為 0 隱藏外框。"), DefaultValue(1.2f)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public float BorderWidth
    {
        get;
        set { field = Math.Max(0f, value); Invalidate(); }
    } = 1.2f;

    private bool ShouldSerializeBackColor() => BackColor != M3Palette.Card;
    public override void ResetBackColor() => BackColor = M3Palette.Card;

    public M3RoundedPictureBox()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        BackColor = M3Palette.Card;
        Font = M3Fonts.GetUi(9.5F);
        SizeMode = PictureBoxSizeMode.Zoom;
    }

    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        base.OnDpiChangedAfterParent(e);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs pe)
    {
        var g = pe.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        g.Clear(BackColor);

        float s = this.DpiScale;
        float inset = 1f * s;
        var rect = new RectangleF(inset, inset, Width - inset * 2 - 1f, Height - inset * 2 - 1f);
        using var path = M3Palette.CreateRoundedRect(rect, CornerRadius * s);

        var clipState = g.Save();
        g.SetClip(path);
        using (var bgBrush = new SolidBrush(PlaceholderColor))
        {
            g.FillRectangle(bgBrush, rect);
        }

        if (Image is not null)
        {
            float imgRatio = (float)Image.Width / Image.Height;
            float boxRatio = rect.Width / rect.Height;
            RectangleF dest = imgRatio > boxRatio
                ? new RectangleF(rect.X + (rect.Width - rect.Height * imgRatio) / 2f, rect.Y, rect.Height * imgRatio, rect.Height)
                : new RectangleF(rect.X, rect.Y + (rect.Height - rect.Width / imgRatio) / 2f, rect.Width, rect.Width / imgRatio);
            g.DrawImage(Image, dest);
        }
        else if (!string.IsNullOrEmpty(PlaceholderText))
        {
            using var brush = new SolidBrush(PlaceholderTextColor);
            g.DrawString(PlaceholderText, Font, brush, rect, M3Palette.GetTypographicFormat(StringAlignment.Center));
        }

        g.Restore(clipState);
        if (BorderWidth > 0f)
        {
            using var pen = new Pen(BorderColor, BorderWidth * s);
            g.DrawPath(pen, path);
        }
    }
}
