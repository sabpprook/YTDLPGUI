using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing.Drawing2D;

namespace YTDLPGUI.Controls;

public enum M3WindowButtonKind
{
    Minimize,
    Close
}

/// <summary>無框視窗自繪圓形控制鈕（縮小／關閉）。</summary>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(Button))]
[DefaultProperty(nameof(Kind))]
[DefaultEvent(nameof(Click))]
public class M3WindowButton : Control
{
    private bool _hovered;
    private bool _pressed;

    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [AllowNull]
    public override string Text
    {
        get => base.Text;
        set => base.Text = value ?? string.Empty;
    }

    [Category("M3 Expressive"), Description("視窗控制按鈕類型（Minimize 縮小 / Close 關閉）。"), DefaultValue(M3WindowButtonKind.Close)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public M3WindowButtonKind Kind
    {
        get;
        set { field = value; Invalidate(); }
    } = M3WindowButtonKind.Close;

    [Category("M3 Expressive"), Description("一般狀態按鈕背景色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color NormalBackColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.NeutralTonal;
    private bool ShouldSerializeNormalBackColor() => NormalBackColor != M3Palette.NeutralTonal;
    private void ResetNormalBackColor() => NormalBackColor = M3Palette.NeutralTonal;

    [Category("M3 Expressive"), Description("滑鼠懸停時的按鈕背景色（Empty 代表跟隨 Kind 預設色）。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color HoverBackColor
    {
        get;
        set { field = value; Invalidate(); }
    } = Color.Empty;
    private bool ShouldSerializeHoverBackColor() => !HoverBackColor.IsEmpty;
    private void ResetHoverBackColor() => HoverBackColor = Color.Empty;

    [Category("M3 Expressive"), Description("向量圖示顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color IconColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.TextPrimary;
    private bool ShouldSerializeIconColor() => IconColor != M3Palette.TextPrimary;
    private void ResetIconColor() => IconColor = M3Palette.TextPrimary;

    [Category("M3 Expressive"), Description("滑鼠懸停時的向量圖示顏色（Empty 代表跟隨 Kind 預設色）。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color HoverIconColor
    {
        get;
        set { field = value; Invalidate(); }
    } = Color.Empty;
    private bool ShouldSerializeHoverIconColor() => !HoverIconColor.IsEmpty;
    private void ResetHoverIconColor() => HoverIconColor = Color.Empty;

    protected override Size DefaultSize => new(36, 36);
    protected override Cursor DefaultCursor => Cursors.Hand;

    private bool ShouldSerializeBackColor() => BackColor != Color.Transparent;
    public override void ResetBackColor() => BackColor = Color.Transparent;

    public M3WindowButton()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
    }

    public override Size GetPreferredSize(Size proposedSize)
    {
        if (DesignMode) return Size;
        int min = this.ScalePx(28);
        return new Size(Math.Max(Width, min), Math.Max(Height, min));
    }

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hovered = true; Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hovered = false; _pressed = false; Invalidate(); }
    protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); if (e.Button == MouseButtons.Left) { _pressed = true; Invalidate(); } }
    protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); _pressed = false; Invalidate(); }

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
        float inset = 2f * s;
        var rect = new RectangleF(inset, inset, Width - inset * 2 - 1, Height - inset * 2 - 1);

        Color hoverBg = !HoverBackColor.IsEmpty
            ? HoverBackColor
            : (Kind == M3WindowButtonKind.Close ? M3Palette.Primary : M3Palette.NeutralTonalHover);

        Color bg = _pressed
            ? (Kind == M3WindowButtonKind.Close ? M3Palette.PrimaryPressed : M3Palette.BorderHover)
            : _hovered
                ? hoverBg
                : NormalBackColor;

        Color fg = (_hovered || _pressed)
            ? (!HoverIconColor.IsEmpty ? HoverIconColor : (Kind == M3WindowButtonKind.Close ? Color.White : IconColor))
            : IconColor;

        g.FillAndStrokeRoundedRect(rect, rect.Height / 2f, bg);

        float cx = rect.X + rect.Width / 2f;
        float cy = rect.Y + rect.Height / 2f;
        using var pen = new Pen(fg, 1.8f * s)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round
        };

        if (Kind == M3WindowButtonKind.Minimize)
        {
            g.DrawLine(pen, cx - 5.5f * s, cy, cx + 5.5f * s, cy);
        }
        else
        {
            float arm = 4.8f * s;
            g.DrawLine(pen, cx - arm, cy - arm, cx + arm, cy + arm);
            g.DrawLine(pen, cx + arm, cy - arm, cx - arm, cy + arm);
        }
    }
}
