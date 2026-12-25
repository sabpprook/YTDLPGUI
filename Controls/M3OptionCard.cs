using System.ComponentModel;
using System.Drawing.Text;

namespace YTDLPGUI.Controls;

/// <summary>附帶主標與副標的可選取 M3 卡片（供 Default / Custom 模式切換使用）。</summary>
[ToolboxItem(true)]
[DefaultProperty(nameof(Title))]
[DefaultEvent(nameof(Click))]
public class M3OptionCard : M3Card
{
    [Category("M3 Expressive"), Description("選項卡主標題文字。"), DefaultValue("")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string Title
    {
        get;
        set { field = value ?? string.Empty; Invalidate(); }
    } = string.Empty;

    [Category("M3 Expressive"), Description("選項卡副標題說明文字。"), DefaultValue("")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string Subtitle
    {
        get;
        set { field = value ?? string.Empty; Invalidate(); }
    } = string.Empty;

    [Category("M3 Expressive"), Description("主標題文字顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color TitleColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.TextPrimary;
    private bool ShouldSerializeTitleColor() => TitleColor != M3Palette.TextPrimary;
    private void ResetTitleColor() => TitleColor = M3Palette.TextPrimary;

    [Category("M3 Expressive"), Description("副標題文字顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color SubtitleColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.TextSecondary;
    private bool ShouldSerializeSubtitleColor() => SubtitleColor != M3Palette.TextSecondary;
    private void ResetSubtitleColor() => SubtitleColor = M3Palette.TextSecondary;

    public M3OptionCard()
    {
        IsSelectable = true;
        CornerRadius = 16;
        Size = new Size(160, 68);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        using var titleBrush = new SolidBrush(TitleColor);
        using var subBrush = new SolidBrush(SubtitleColor);
        var sf = M3Palette.GetTypographicFormat(ellipsis: true);

        float s = this.DpiScale;
        float padX = 14f * s;
        float padY = 8f * s;
        float availW = Width - padX * 2 - (ShowCheckBadge ? 22f * s : 0f);
        float innerH = Math.Max(1f, Height - padY * 2);
        g.DrawString(Title, M3Fonts.GetUi(10.5F, FontStyle.Bold), titleBrush, new RectangleF(padX, padY, availW, innerH * 0.55f), sf);
        g.DrawString(Subtitle, M3Fonts.GetUi(8.5F), subBrush, new RectangleF(padX, padY + innerH * 0.52f, Width - padX * 2, innerH * 0.48f), sf);
    }
}
