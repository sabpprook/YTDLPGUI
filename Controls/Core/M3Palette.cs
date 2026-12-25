using System.Drawing.Drawing2D;

namespace YTDLPGUI.Controls;

/// <summary>Material 3 Expressive（YouTube Red 色系）共用色票、快取字型與繪圖輔助。</summary>
public static class M3Palette
{
    public const string FontFamily = "Microsoft JhengHei UI";

    // 表面與邊框色階
    public static readonly Color Surface = Color.FromArgb(250, 248, 249);           // #FAF8F9
    public static readonly Color Card = Color.White;                                // #FFFFFF
    public static readonly Color Border = Color.FromArgb(236, 229, 232);            // #ECE5E8
    public static readonly Color BorderHover = Color.FromArgb(218, 205, 210);       // #DACDD2
    public static readonly Color InputBg = Color.FromArgb(246, 242, 244);           // #F6F2F4

    // 主色（YouTube Red #FF0033）與 Tonal 色階
    public static readonly Color Primary = Color.FromArgb(255, 0, 51);              // #FF0033
    public static readonly Color PrimaryHover = Color.FromArgb(228, 0, 46);         // #E4002E
    public static readonly Color PrimaryPressed = Color.FromArgb(196, 0, 39);       // #C40027
    public static readonly Color PrimaryTonal = Color.FromArgb(255, 238, 241);      // #FFEEF1
    public static readonly Color PrimaryTonalHover = Color.FromArgb(255, 220, 227); // #FFDCE3
    public static readonly Color PrimaryTonalPulse = Color.FromArgb(255, 204, 214); // #FFCCD6
    public static readonly Color PrimaryBorder = Color.FromArgb(255, 194, 206);     // #FFC2CE

    // FFmpeg 轉檔／正規化強調色（琥珀橘 Amber）與 Tonal 色階
    public static readonly Color Amber = Color.FromArgb(234, 88, 12);               // #EA580C
    public static readonly Color AmberTonal = Color.FromArgb(255, 244, 232);        // #FFF4E8
    public static readonly Color AmberTonalPulse = Color.FromArgb(255, 226, 196);   // #FFE2C4
    public static readonly Color AmberBorder = Color.FromArgb(253, 186, 116);       // #FDBA74

    // 中性色與文字階層
    public static readonly Color NeutralTonal = Color.FromArgb(244, 239, 241);      // #F4EFF1
    public static readonly Color NeutralTonalHover = Color.FromArgb(234, 226, 229); // #EAE2E5
    public static readonly Color TextPrimary = Color.FromArgb(24, 20, 22);          // #181416
    public static readonly Color TextSecondary = Color.FromArgb(108, 97, 102);      // #6C6166
    public static readonly Color TextDisabled = Color.FromArgb(164, 155, 159);      // #A49B9F
    public static readonly Color TrackOff = Color.FromArgb(210, 200, 205);          // #D2C8CD

    // 共用快取字型（避免每控制項或每幀重複建立 GDI+ Font 句柄）
    internal static readonly Font Font8Bold = CreateFont(8F, FontStyle.Bold);
    internal static readonly Font Font85Regular = CreateFont(8.5F);
    internal static readonly Font Font875Bold = CreateFont(8.75F, FontStyle.Bold);
    internal static readonly Font Font95Regular = CreateFont(9.5F);
    internal static readonly Font Font95Bold = CreateFont(9.5F, FontStyle.Bold);
    internal static readonly Font Font975Regular = CreateFont(9.75F);
    internal static readonly Font Font105Bold = CreateFont(10.5F, FontStyle.Bold);
    internal static readonly Font Font11Bold = CreateFont(11F, FontStyle.Bold);
    internal static readonly Font Font115Bold = CreateFont(11.5F, FontStyle.Bold);
    internal static readonly Font Font125Bold = CreateFont(12.5F, FontStyle.Bold);

    // 共用快取 StringFormat（UI 執行緒單執行緒繪製使用，避免 60fps 動畫每幀建立/銷毀）
    private static readonly StringFormat FormatNear = BuildTypographicFormat(StringAlignment.Near, ellipsis: false);
    private static readonly StringFormat FormatNearEllipsis = BuildTypographicFormat(StringAlignment.Near, ellipsis: true);
    private static readonly StringFormat FormatCenter = BuildTypographicFormat(StringAlignment.Center, ellipsis: false);
    private static readonly StringFormat FormatCenterEllipsis = BuildTypographicFormat(StringAlignment.Center, ellipsis: true);
    private static readonly StringFormat FormatWordWrapNear = BuildWordWrapFormat(StringAlignment.Near);
    private static readonly StringFormat FormatWordWrapCenter = BuildWordWrapFormat(StringAlignment.Center);

    public static Font CreateFont(float size, FontStyle style = FontStyle.Regular) =>
        new(FontFamily, size, style, GraphicsUnit.Point);

    /// <summary>取得快取的光學置中 StringFormat（請勿 Dispose）。</summary>
    internal static StringFormat GetTypographicFormat(StringAlignment alignment = StringAlignment.Near, bool ellipsis = false) =>
        (alignment, ellipsis) switch
        {
            (StringAlignment.Center, true) => FormatCenterEllipsis,
            (StringAlignment.Center, false) => FormatCenter,
            (_, true) => FormatNearEllipsis,
            _ => FormatNear
        };

    /// <summary>取得快取的多行自動換行 StringFormat（供 ToolTip 等多行文字量測與繪製共用，請勿 Dispose）。</summary>
    internal static StringFormat GetWordWrapFormat(StringAlignment lineAlignment = StringAlignment.Near) =>
        lineAlignment == StringAlignment.Center ? FormatWordWrapCenter : FormatWordWrapNear;

    private static StringFormat BuildTypographicFormat(StringAlignment alignment, bool ellipsis) =>
        new(StringFormat.GenericTypographic)
        {
            Alignment = alignment,
            LineAlignment = StringAlignment.Center,
            FormatFlags = StringFormatFlags.NoWrap,
            Trimming = ellipsis ? StringTrimming.EllipsisCharacter : StringTrimming.None
        };

    private static StringFormat BuildWordWrapFormat(StringAlignment lineAlignment) =>
        new(StringFormat.GenericTypographic)
        {
            Alignment = StringAlignment.Near,
            LineAlignment = lineAlignment,
            Trimming = StringTrimming.EllipsisWord
        };

    extension(Color from)
    {
        /// <summary>線性混合兩個 RGB 色彩。</summary>
        public Color Blend(Color to, float t)
        {
            t = Math.Clamp(t, 0f, 1f);
            int r = (int)(from.R + (to.R - from.R) * t);
            int g = (int)(from.G + (to.G - from.G) * t);
            int b = (int)(from.B + (to.B - from.B) * t);
            return Color.FromArgb(r, g, b);
        }
    }

    /// <summary>建立抗鋸齒圓角矩形路徑，半徑過小時自動退回標準矩形。</summary>
    public static GraphicsPath CreateRoundedRect(RectangleF rect, float radius)
    {
        var path = new GraphicsPath();
        float r = Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2f);
        if (r <= 0.5f)
        {
            path.AddRectangle(rect);
            return path;
        }

        float d = r * 2f;
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}
