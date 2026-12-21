using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace YTDLPGUI.Controls;

/// <summary>M3 圓形符號徽章控制項（如資訊提示圖示）。</summary>
public class M3IconBadge : Control
{
    [Category("M3 Expressive"), Description("徽章中央顯示的符號文字（如 i、!、?）。"), DefaultValue("i")]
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

    protected override Size DefaultSize => new(32, 32);

    public M3IconBadge()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Font = M3Palette.CreateFont(11F, FontStyle.Bold);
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

        float inset = 1f * this.DpiScale;
        var rect = new RectangleF(inset, inset, Width - inset * 2 - 1f, Height - inset * 2 - 1f);
        using (var bgBrush = new SolidBrush(BadgeBackColor))
        {
            g.FillEllipse(bgBrush, rect);
        }

        if (!string.IsNullOrEmpty(Glyph))
        {
            using var brush = new SolidBrush(GlyphColor);
            g.DrawString(Glyph, Font, brush, rect, M3Palette.GetTypographicFormat(StringAlignment.Center));
        }
    }
}

/// <summary>M3 Expressive 圓角表面卡片容器，支援可選取模式與右上角勾選徽章。</summary>
public class M3Card : Panel
{
    private bool _hovered;

    [Category("M3 Expressive"), Description("卡片圓角半徑 (px)。"), DefaultValue(20)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int CornerRadius
    {
        get;
        set { field = Math.Max(0, value); Invalidate(); }
    } = 20;

    [Category("M3 Expressive"), Description("卡片背景顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color CardBackColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.Card;
    private bool ShouldSerializeCardBackColor() => CardBackColor != M3Palette.Card;
    private void ResetCardBackColor() => CardBackColor = M3Palette.Card;

    [Category("M3 Expressive"), Description("卡片外框顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color BorderColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.Border;
    private bool ShouldSerializeBorderColor() => BorderColor != M3Palette.Border;
    private void ResetBorderColor() => BorderColor = M3Palette.Border;

    [Category("M3 Expressive"), Description("選取狀態的背景顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color SelectedBackColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.PrimaryTonal;
    private bool ShouldSerializeSelectedBackColor() => SelectedBackColor != M3Palette.PrimaryTonal;
    private void ResetSelectedBackColor() => SelectedBackColor = M3Palette.PrimaryTonal;

    [Category("M3 Expressive"), Description("選取狀態的外框與勾選徽章顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color SelectedBorderColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.Primary;
    private bool ShouldSerializeSelectedBorderColor() => SelectedBorderColor != M3Palette.Primary;
    private void ResetSelectedBorderColor() => SelectedBorderColor = M3Palette.Primary;

    [Category("M3 Expressive"), Description("外框線條寬度 (px)，設為 0 隱藏外框。"), DefaultValue(1f)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public float BorderWidth
    {
        get;
        set { field = Math.Max(0f, value); Invalidate(); }
    } = 1f;

    [Category("M3 Expressive"), Description("是否支援選取互動與右上角勾選徽章。"), DefaultValue(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool IsSelectable
    {
        get;
        set { field = value; Cursor = value ? Cursors.Hand : Cursors.Default; Invalidate(); }
    }

    [Category("M3 Expressive"), Description("是否處於選取狀態。"), DefaultValue(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool Selected
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            Invalidate();
        }
    }

    public M3Card()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        if (IsSelectable) { _hovered = true; Invalidate(); }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (IsSelectable) { _hovered = false; Invalidate(); }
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

        float s = this.DpiScale;
        float inset = (Selected ? 1.5f : 0.75f) * s;
        var rect = new RectangleF(inset, inset, Width - inset * 2 - 1, Height - inset * 2 - 1);

        Color fill = Selected ? SelectedBackColor : CardBackColor;
        Color border = Selected ? SelectedBorderColor : (_hovered ? M3Palette.BorderHover : BorderColor);
        float width = (Selected ? 2f : BorderWidth) * s;

        using var path = M3Palette.CreateRoundedRect(rect, CornerRadius * s);
        using var fillBrush = new SolidBrush(fill);
        g.FillPath(fillBrush, path);

        if (width > 0)
        {
            using var pen = new Pen(border, width);
            g.DrawPath(pen, path);
        }

        if (IsSelectable && Selected)
        {
            float badgeSize = 20f * s;
            float badgeMargin = 10f * s;
            var badgeRect = new RectangleF(rect.Right - badgeSize - badgeMargin, rect.Top + badgeMargin, badgeSize, badgeSize);
            using var badgeBrush = new SolidBrush(SelectedBorderColor);
            g.FillEllipse(badgeBrush, badgeRect);

            using var checkPen = new Pen(Color.White, 2f * s)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };
            float cx = badgeRect.X + badgeSize / 2f;
            float cy = badgeRect.Y + badgeSize / 2f;
            g.DrawLines(checkPen, [new PointF(cx - 4f * s, cy), new PointF(cx - 1f * s, cy + 3f * s), new PointF(cx + 4.5f * s, cy - 3f * s)]);
        }
    }
}

/// <summary>M3 區段標題（含左側強調色條與底部分隔線）。</summary>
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

    public M3SectionHeader()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Font = M3Palette.CreateFont(12.5F, FontStyle.Bold);
        Size = new Size(200, 36);
    }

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

        using var textBrush = new SolidBrush(AccentColor);
        float leftPad = barW > 0 ? barW + 9.5f * s : 0f;
        g.DrawString(Text, Font, textBrush, new RectangleF(leftPad, 0, Width - leftPad, Height - 4f * s), M3Palette.GetTypographicFormat());
    }
}

/// <summary>附帶主標與副標的可選取 M3 卡片（供 Default / Custom 模式切換使用）。</summary>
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
        float availW = Width - padX * 2 - 22f * s;
        float innerH = Math.Max(1f, Height - padY * 2);
        g.DrawString(Title, M3Palette.Font105Bold, titleBrush, new RectangleF(padX, padY, availW, innerH * 0.55f), sf);
        g.DrawString(Subtitle, M3Palette.Font85Regular, subBrush, new RectangleF(padX, padY + innerH * 0.52f, Width - padX * 2, innerH * 0.48f), sf);
    }
}

/// <summary>下載狀態統計小卡（支援數值變動脈衝底色與流光掃過動畫）。</summary>
public class M3StatCard : Control
{
    private readonly System.Windows.Forms.Timer _animTimer;
    private bool _hovered;
    private float _pulse;
    private float _sheenPos = -0.4f;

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
            if (EnableAnimation && hadValue && IsHandleCreated && !DesignMode)
                TriggerPulse();
            Invalidate();
        }
    } = string.Empty;

    [Category("M3 Expressive"), Description("小卡圓角半徑 (px)。"), DefaultValue(14)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int CornerRadius
    {
        get;
        set { field = Math.Max(0, value); Invalidate(); }
    } = 14;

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

    [Category("M3 Expressive"), Description("數值更新時是否播放脈衝與掃光動畫。"), DefaultValue(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool EnableAnimation { get; set; } = true;

    public M3StatCard()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        BackColor = M3Palette.Card;
        Size = new Size(140, 52);

        _animTimer = new System.Windows.Forms.Timer { Interval = 16 };
        _animTimer.Tick += (_, _) =>
        {
            _pulse = Math.Max(0f, _pulse - 0.055f);
            _sheenPos += 0.075f;
            if (_pulse <= 0f && _sheenPos > 1.4f)
                _animTimer.Stop();
            Invalidate();
        };
    }

    private void TriggerPulse()
    {
        _pulse = 1f;
        if (_sheenPos > 1.1f || _sheenPos < -0.35f)
            _sheenPos = -0.35f;
        if (!_animTimer.Enabled)
            _animTimer.Start();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _animTimer.Stop();
            _animTimer.Dispose();
        }
        base.Dispose(disposing);
    }

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hovered = true; Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hovered = false; Invalidate(); }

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
        g.Clear(BackColor);

        float s = this.DpiScale;
        float inset = 1f * s;
        var rect = new RectangleF(inset, inset, Width - inset * 2 - 1f, Height - inset * 2 - 1f);

        float highlight = Math.Max(_pulse, _hovered ? 0.35f : 0f);
        Color fill = M3Palette.Blend(SurfaceColor, PulseColor, highlight * 0.65f);
        Color border = M3Palette.Blend(BorderColor, M3Palette.Primary, highlight * 0.55f);

        using var path = M3Palette.CreateRoundedRect(rect, CornerRadius * s);
        using (var bgBrush = new SolidBrush(fill))
        {
            g.FillPath(bgBrush, path);
        }

        if (_sheenPos > -0.35f && _sheenPos < 1.35f)
        {
            var clipState = g.Save();
            g.SetClip(path);
            float sheenWidth = rect.Width * 0.45f;
            float cx = rect.X + _sheenPos * rect.Width;
            var sheenRect = new RectangleF(cx - sheenWidth / 2f, rect.Y, sheenWidth, rect.Height);
            if (sheenRect.Width > 1f && sheenRect.Height > 1f)
            {
                using var sheenBrush = new LinearGradientBrush(
                    sheenRect,
                    Color.FromArgb(0, Color.White),
                    Color.FromArgb(0, Color.White),
                    LinearGradientMode.Horizontal);
                sheenBrush.InterpolationColors = new ColorBlend
                {
                    Colors = [Color.FromArgb(0, Color.White), Color.FromArgb(115, Color.White), Color.FromArgb(0, Color.White)],
                    Positions = [0f, 0.5f, 1f]
                };
                g.FillRectangle(sheenBrush, sheenRect);
            }
            g.Restore(clipState);
        }

        using (var pen = new Pen(border, Math.Max(1f, s)))
        {
            g.DrawPath(pen, path);
        }

        using var captionBrush = new SolidBrush(CaptionColor);
        using var valueBrush = new SolidBrush(ValueColor);
        var sf = M3Palette.GetTypographicFormat(ellipsis: true);

        float padX = 12f * s;
        float padY = 5f * s;
        float halfH = Math.Max(1f, (Height - padY * 2) / 2f);
        g.DrawString(Caption, M3Palette.Font8Bold, captionBrush, new RectangleF(padX, padY, Width - padX * 2, halfH), sf);
        g.DrawString(ValueText, M3Palette.Font105Bold, valueBrush, new RectangleF(padX, padY + halfH, Width - padX * 2, halfH), sf);
    }
}

/// <summary>圓角裁切縮圖預覽框（採 Center-Crop 滿版填滿並繪製細外框）。</summary>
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

    [Category("M3 Expressive"), Description("外框線條顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color BorderColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.Border;
    private bool ShouldSerializeBorderColor() => BorderColor != M3Palette.Border;
    private void ResetBorderColor() => BorderColor = M3Palette.Border;

    [Category("M3 Expressive"), Description("外框線條寬度 (px)。"), DefaultValue(1.2f)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public float BorderWidth
    {
        get;
        set { field = Math.Max(0f, value); Invalidate(); }
    } = 1.2f;

    public M3RoundedPictureBox()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        BackColor = M3Palette.Card;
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
            using var brush = new SolidBrush(M3Palette.TextSecondary);
            g.DrawString(PlaceholderText, M3Palette.Font95Regular, brush, rect, M3Palette.GetTypographicFormat(StringAlignment.Center));
        }

        g.Restore(clipState);
        if (BorderWidth > 0)
        {
            using var pen = new Pen(BorderColor, BorderWidth * s);
            g.DrawPath(pen, path);
        }
    }
}
