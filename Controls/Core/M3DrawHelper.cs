using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace YTDLPGUI.Controls;

/// <summary>M3 控制項共用 GDI+ 繪圖輔助（圓角填充、流光掃描與圖示染色）。</summary>
internal static class M3DrawHelper
{
    /// <summary>繪製填滿與可選外框的圓角矩形。</summary>
    public static void FillAndStrokeRoundedRect(
        Graphics g,
        RectangleF rect,
        float radius,
        Color fillColor,
        Color? borderColor = null,
        float borderWidth = 0f)
    {
        using var path = M3Palette.CreateRoundedRect(rect, radius);
        using (var fillBrush = new SolidBrush(fillColor))
        {
            g.FillPath(fillBrush, path);
        }

        if (borderColor.HasValue && borderWidth > 0f)
        {
            using var pen = new Pen(borderColor.Value, borderWidth);
            g.DrawPath(pen, path);
        }
    }

    /// <summary>在指定裁切路徑內繪製白色漸層流光掃描效果。</summary>
    public static void DrawSheen(
        Graphics g,
        GraphicsPath? clipPath,
        RectangleF bounds,
        float centerNorm,
        float widthRatio,
        int centerAlpha,
        float angle = 0f,
        float maxWidthPx = 0f)
    {
        if (centerAlpha <= 0 || bounds.Width <= 1f || bounds.Height <= 1f)
            return;

        float sheenW = bounds.Width * widthRatio;
        if (maxWidthPx > 0f)
            sheenW = Math.Min(maxWidthPx, sheenW);
        if (sheenW <= 1f)
            return;

        float cx = bounds.X + centerNorm * bounds.Width;
        var sheenRect = new RectangleF(cx - sheenW / 2f, bounds.Y, sheenW, bounds.Height);

        GraphicsState? clipState = null;
        if (clipPath is not null)
        {
            clipState = g.Save();
            g.SetClip(clipPath, CombineMode.Intersect);
        }

        using var sheenBrush = angle == 0f
            ? new LinearGradientBrush(sheenRect, Color.Transparent, Color.Transparent, LinearGradientMode.Horizontal)
            : new LinearGradientBrush(sheenRect, Color.Transparent, Color.Transparent, angle);

        sheenBrush.InterpolationColors = new ColorBlend
        {
            Colors = [Color.FromArgb(0, Color.White), Color.FromArgb(Math.Clamp(centerAlpha, 0, 255), Color.White), Color.FromArgb(0, Color.White)],
            Positions = [0f, 0.5f, 1f]
        };
        g.FillRectangle(sheenBrush, sheenRect);

        if (clipState is not null)
            g.Restore(clipState);
    }

    /// <summary>將單色圖示依目標顏色重新染色繪製。</summary>
    public static void DrawTintedIcon(Graphics g, Image icon, Rectangle dest, Color tint)
    {
        var cm = new ColorMatrix(
        [
            [0, 0, 0, 0, 0],
            [0, 0, 0, 0, 0],
            [0, 0, 0, 0, 0],
            [0, 0, 0, 1, 0],
            [tint.R / 255f, tint.G / 255f, tint.B / 255f, 0, 1]
        ]);

        using var attrs = new ImageAttributes();
        attrs.SetColorMatrix(cm);
        g.DrawImage(icon, dest, 0, 0, icon.Width, icon.Height, GraphicsUnit.Pixel, attrs);
    }
}
