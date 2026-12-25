using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing.Drawing2D;

namespace YTDLPGUI.Controls;

/// <summary>M3 Expressive 圓角表面卡片容器，支援可選取模式與右上角勾選徽章。</summary>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(Panel))]
[DefaultProperty(nameof(CornerRadius))]
[DefaultEvent(nameof(Click))]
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

    [Category("M3 Expressive"), Description("滑鼠懸停時的外框顏色（需啟用 IsSelectable）。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color HoverBorderColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.BorderHover;
    private bool ShouldSerializeHoverBorderColor() => HoverBorderColor != M3Palette.BorderHover;
    private void ResetHoverBorderColor() => HoverBorderColor = M3Palette.BorderHover;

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

    [Category("M3 Expressive"), Description("選取狀態的外框線條寬度 (px)。"), DefaultValue(2f)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public float SelectedBorderWidth
    {
        get;
        set { field = Math.Max(0f, value); Invalidate(); }
    } = 2f;

    [Category("M3 Expressive"), Description("是否支援選取互動與右上角勾選徽章。"), DefaultValue(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool IsSelectable
    {
        get;
        set { field = value; Cursor = value ? Cursors.Hand : Cursors.Default; Invalidate(); }
    }

    [Category("M3 Expressive"), Description("選取時是否在右上角顯示圓形勾選徽章。"), DefaultValue(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool ShowCheckBadge
    {
        get;
        set { field = value; Invalidate(); }
    } = true;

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

    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [AllowNull]
    public override string Text
    {
        get => base.Text;
        set => base.Text = value ?? string.Empty;
    }

    private bool ShouldSerializeBackColor() => BackColor != Color.Transparent;
    public override void ResetBackColor() => BackColor = Color.Transparent;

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
        Color border = Selected ? SelectedBorderColor : (_hovered ? HoverBorderColor : BorderColor);
        float width = (Selected ? SelectedBorderWidth : BorderWidth) * s;

        g.FillAndStrokeRoundedRect(rect, CornerRadius * s, fill, border, width);

        if (IsSelectable && Selected && ShowCheckBadge)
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
