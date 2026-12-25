using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace YTDLPGUI.Controls;

/// <summary>M3 控制項共用 GDI+ 繪圖擴充（圓角填充、流光掃描、點擊漣漪與圖示染色）。</summary>
internal static class M3DrawHelper
{
    extension(Graphics g)
    {
        /// <summary>繪製填滿與可選外框的圓角矩形。</summary>
        public void FillAndStrokeRoundedRect(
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
        public void DrawSheen(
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

        /// <summary>繪製點擊擴散圓形漣漪效果。</summary>
        public void DrawRipple(
            PointF origin,
            float progress,
            float maxRadius,
            Color color,
            float maxAlpha)
        {
            if (progress is < 0f or >= 1f || maxRadius <= 0.5f || maxAlpha <= 0f)
                return;

            float easeR = 1f - MathF.Pow(1f - progress, 2.2f);
            float r = maxRadius * easeR;
            int alpha = Math.Clamp((int)(MathF.Pow(1f - progress, 1.8f) * maxAlpha), 0, 255);
            if (alpha <= 0 || r <= 0.5f)
                return;

            using var rippleBrush = new SolidBrush(Color.FromArgb(alpha, color));
            g.FillEllipse(rippleBrush, origin.X - r, origin.Y - r, r * 2f, r * 2f);
        }

        /// <summary>將單色圖示依目標顏色重新染色繪製。</summary>
        public void DrawTintedIcon(Image icon, Rectangle dest, Color tint)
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
}
