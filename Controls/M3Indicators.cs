using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace YTDLPGUI.Controls;

/// <summary>M3 圓角線性進度條，支援平滑插值推進與下載中流光掃描動畫。</summary>
public class M3LinearProgressBar : Control
{
    private readonly System.Windows.Forms.Timer _animTimer;
    private float _displayValue;
    private float _shimmerPhase;

    [Category("M3 Expressive"), Description("進度百分比 (0~100)。"), DefaultValue(0)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int Value
    {
        get;
        set
        {
            int clamped = Math.Clamp(value, 0, 100);
            if (field == clamped) return;
            field = clamped;
            if (field == 0 || DesignMode)
                _displayValue = field;
            if (IsHandleCreated && Visible && !DesignMode && !_animTimer.Enabled)
                _animTimer.Start();
            Invalidate();
        }
    }

    [Category("M3 Expressive"), Description("進度條底軌顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color TrackColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.PrimaryTonal;
    private bool ShouldSerializeTrackColor() => TrackColor != M3Palette.PrimaryTonal;
    private void ResetTrackColor() => TrackColor = M3Palette.PrimaryTonal;

    [Category("M3 Expressive"), Description("進度條填充顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color FillColor
    {
        get;
        set { field = value; Invalidate(); }
    } = M3Palette.Primary;
    private bool ShouldSerializeFillColor() => FillColor != M3Palette.Primary;
    private void ResetFillColor() => FillColor = M3Palette.Primary;

    [Category("M3 Expressive"), Description("下載進行中是否顯示流光動畫。"), DefaultValue(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool EnableShimmer
    {
        get;
        set { field = value; Invalidate(); }
    } = true;

    protected override Size DefaultSize => new(200, 10);

    public M3LinearProgressBar()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        BackColor = M3Palette.Card;

        _animTimer = new System.Windows.Forms.Timer { Interval = 16 };
        _animTimer.Tick += (_, _) =>
        {
            if (!Visible || IsDisposed)
            {
                _animTimer.Stop();
                return;
            }

            float diff = Value - _displayValue;
            if (Math.Abs(diff) < 0.2f)
                _displayValue = Value;
            else
                _displayValue += diff * 0.22f;

            if (EnableShimmer && Value is > 0 and < 100)
                _shimmerPhase = (_shimmerPhase + 0.035f) % 1.6f;
            else if (Math.Abs(Value - _displayValue) < 0.1f)
                _animTimer.Stop();

            Invalidate();
        };
    }

    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        if (!Visible)
            _animTimer.Stop();
        else if (IsHandleCreated && !DesignMode && ((EnableShimmer && Value is > 0 and < 100) || Math.Abs(Value - _displayValue) >= 0.2f))
            _animTimer.Start();
    }

    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        base.OnDpiChangedAfterParent(e);
        Invalidate();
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

    public override Size GetPreferredSize(Size proposedSize) =>
        DesignMode ? Size : new(Width, Math.Max(Height, this.ScalePx(8)));

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(BackColor);

        var trackRect = new RectangleF(0, 0, Width - 1, Height - 1);
        float radius = trackRect.Height / 2f;

        using (var trackPath = M3Palette.CreateRoundedRect(trackRect, radius))
        using (var trackBrush = new SolidBrush(TrackColor))
        {
            g.FillPath(trackBrush, trackPath);
        }

        if (_displayValue > 0.2f)
        {
            float fillWidth = Math.Max(trackRect.Height, trackRect.Width * (_displayValue / 100f));
            var fillRect = new RectangleF(0, 0, Math.Min(fillWidth, trackRect.Width), trackRect.Height);
            using var fillPath = M3Palette.CreateRoundedRect(fillRect, radius);
            using var fillBrush = new SolidBrush(FillColor);
            g.FillPath(fillBrush, fillPath);

            if (EnableShimmer && Value is > 0 and < 100 && fillRect.Width > this.ScaleF(30f))
            {
                var clipState = g.Save();
                g.SetClip(fillPath);
                float sheenW = Math.Min(this.ScaleF(90f), fillRect.Width * 0.5f);
                float sx = (_shimmerPhase - 0.3f) * fillRect.Width;
                var sheenRect = new RectangleF(sx, 0, sheenW, fillRect.Height);
                if (sheenRect.Width > 1f && sheenRect.Height > 1f)
                {
                    using var sheenBrush = new LinearGradientBrush(sheenRect, Color.Transparent, Color.Transparent, LinearGradientMode.Horizontal);
                    sheenBrush.InterpolationColors = new ColorBlend
                    {
                        Colors = [Color.FromArgb(0, Color.White), Color.FromArgb(95, Color.White), Color.FromArgb(0, Color.White)],
                        Positions = [0f, 0.5f, 1f]
                    };
                    g.FillRectangle(sheenBrush, sheenRect);
                }
                g.Restore(clipState);
            }
        }
    }
}

/// <summary>
/// M3 Expressive 深色反轉表面提示元件（支援純文字與帶標題的 Rich Tooltip）：
/// 底層採用獨立非焦點透明穿透彈窗（WS_EX_NOACTIVATE | WS_EX_TRANSPARENT），不會觸發主視窗 Deactivate。
/// </summary>
public sealed class M3ToolTip : Component
{
    private sealed record Entry(string Caption, string? Title, Color? AccentColor);

    private readonly Dictionary<Control, Entry> _entries = [];
    private readonly System.Windows.Forms.Timer _showTimer;
    private Control? _pendingControl;
    private Control? _activeControl;
    private Form? _trackedForm;
    private M3ToolTipPopup? _popup;
    private bool _disposed;

    [Category("M3 Expressive"), Description("滑鼠停駐後顯示提示的延遲時間 (ms)。"), DefaultValue(750)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int InitialDelay
    {
        get;
        set
        {
            field = Math.Max(50, value);
            _showTimer.Interval = field;
        }
    } = 750;

    [Category("M3 Expressive"), Description("提示框最大寬度 (96 DPI 邏輯像素)。"), DefaultValue(280)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int MaxWidth
    {
        get;
        set => field = Math.Max(120, value);
    } = 280;

    [Category("M3 Expressive"), Description("M3 Inverse Surface 提示框底色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color SurfaceColor { get; set; } = Color.FromArgb(38, 33, 35);
    private bool ShouldSerializeSurfaceColor() => SurfaceColor != Color.FromArgb(38, 33, 35);
    private void ResetSurfaceColor() => SurfaceColor = Color.FromArgb(38, 33, 35);

    [Category("M3 Expressive"), Description("提示框外框微光線條顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color BorderColor { get; set; } = Color.FromArgb(69, 61, 64);
    private bool ShouldSerializeBorderColor() => BorderColor != Color.FromArgb(69, 61, 64);
    private void ResetBorderColor() => BorderColor = Color.FromArgb(69, 61, 64);

    [Category("M3 Expressive"), Description("標題與一般提示文字顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color TextColor { get; set; } = Color.FromArgb(250, 248, 249);
    private bool ShouldSerializeTextColor() => TextColor != Color.FromArgb(250, 248, 249);
    private void ResetTextColor() => TextColor = Color.FromArgb(250, 248, 249);

    [Category("M3 Expressive"), Description("Rich Tooltip 內文副標文字顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color SubTextColor { get; set; } = Color.FromArgb(212, 204, 208);
    private bool ShouldSerializeSubTextColor() => SubTextColor != Color.FromArgb(212, 204, 208);
    private void ResetSubTextColor() => SubTextColor = Color.FromArgb(212, 204, 208);

    public M3ToolTip()
    {
        _showTimer = new System.Windows.Forms.Timer { Interval = InitialDelay };
        _showTimer.Tick += OnShowTimerTick;
    }

    public void SetToolTip(Control control, string? caption) =>
        SetToolTip(control, caption, title: null, accentColor: null);

    public void SetToolTip(Control control, string? caption, string? title, Color? accentColor = null)
    {
        ArgumentNullException.ThrowIfNull(control);

        if (string.IsNullOrWhiteSpace(caption) && string.IsNullOrWhiteSpace(title))
        {
            RemoveToolTip(control);
            return;
        }

        bool isNew = !_entries.ContainsKey(control);
        _entries[control] = new Entry(caption ?? string.Empty, string.IsNullOrWhiteSpace(title) ? null : title, accentColor);

        if (isNew)
        {
            control.MouseEnter += OnControlMouseEnter;
            control.MouseLeave += OnControlHideTrigger;
            control.MouseDown += OnControlMouseDown;
            control.VisibleChanged += OnControlHideTrigger;
            control.Disposed += OnControlDisposed;
        }

        if (_activeControl == control && _popup is { IsDisposed: false, IsShown: true })
            ShowForControl(control);
    }

    public void RemoveToolTip(Control control)
    {
        if (!_entries.Remove(control))
            return;

        UnhookControl(control);
        if (_pendingControl == control)
        {
            _showTimer.Stop();
            _pendingControl = null;
        }
        if (_activeControl == control)
            Hide();
    }

    public void Hide()
    {
        _showTimer.Stop();
        _pendingControl = null;
        _activeControl = null;
        _popup?.HidePopup();
    }

    private void OnControlMouseEnter(object? sender, EventArgs e)
    {
        if (_disposed || sender is not Control control || control.IsDisposed || !control.Visible)
            return;

        _pendingControl = control;
        _showTimer.Stop();
        _showTimer.Start();
    }

    private void OnControlMouseDown(object? sender, MouseEventArgs e) => Hide();

    private void OnControlHideTrigger(object? sender, EventArgs e)
    {
        if (sender is Control control && (_pendingControl == control || _activeControl == control))
            Hide();
    }

    private void OnControlDisposed(object? sender, EventArgs e)
    {
        if (sender is Control control)
            RemoveToolTip(control);
    }

    private void OnShowTimerTick(object? sender, EventArgs e)
    {
        _showTimer.Stop();
        if (_disposed) return;

        var target = _pendingControl;
        if (target is null || target.IsDisposed || !target.Visible || !target.IsHandleCreated)
            return;

        if (!target.RectangleToScreen(target.ClientRectangle).Contains(Cursor.Position))
            return;

        ShowForControl(target);
    }

    private void ShowForControl(Control target)
    {
        if (_disposed || target.IsDisposed || !target.Visible || !target.IsHandleCreated)
            return;
        if (!_entries.TryGetValue(target, out Entry? entry))
            return;

        Form? parentForm = target.FindForm();
        if (parentForm is not null && !parentForm.IsDisposed && _trackedForm != parentForm)
        {
            if (_trackedForm is not null)
                _trackedForm.Deactivate -= OnParentFormDeactivate;
            _trackedForm = parentForm;
            _trackedForm.Deactivate += OnParentFormDeactivate;
        }

        if (_popup is null || _popup.IsDisposed)
            _popup = new M3ToolTipPopup();

        _activeControl = target;
        _popup.ShowFor(target, entry, SurfaceColor, BorderColor, TextColor, SubTextColor, MaxWidth);
    }

    private void OnParentFormDeactivate(object? sender, EventArgs e) => Hide();

    private void UnhookControl(Control control)
    {
        control.MouseEnter -= OnControlMouseEnter;
        control.MouseLeave -= OnControlHideTrigger;
        control.MouseDown -= OnControlMouseDown;
        control.VisibleChanged -= OnControlHideTrigger;
        control.Disposed -= OnControlDisposed;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && !_disposed)
        {
            _disposed = true;
            _pendingControl = null;
            _activeControl = null;
            _showTimer.Stop();
            _showTimer.Dispose();

            if (_trackedForm is not null)
            {
                _trackedForm.Deactivate -= OnParentFormDeactivate;
                _trackedForm = null;
            }

            foreach (Control ctrl in _entries.Keys.ToArray())
                UnhookControl(ctrl);
            _entries.Clear();

            _popup?.Dispose();
            _popup = null;
        }
        base.Dispose(disposing);
    }

    private sealed class M3ToolTipPopup : Control
    {
        private const int WS_POPUP = unchecked((int)0x80000000);
        private const int WS_CLIPSIBLINGS = 0x04000000;
        private const int WS_EX_NOACTIVATE = 0x08000000;
        private const int WS_EX_TOOLWINDOW = 0x00000080;
        private const int WS_EX_TOPMOST = 0x00000008;
        private const int WS_EX_TRANSPARENT = 0x00000020;
        private const int WS_EX_LAYERED = 0x00080000;
        private const int WM_MOUSEACTIVATE = 0x0021;
        private const int MA_NOACTIVATE = 3;
        private const byte TargetAlpha = 245;

        private readonly System.Windows.Forms.Timer _fadeTimer;
        private Entry? _entry;
        private Color _surfaceColor = Color.FromArgb(38, 33, 35);
        private Color _borderColor = Color.FromArgb(69, 61, 64);
        private Color _textColor = Color.FromArgb(250, 248, 249);
        private Color _subTextColor = Color.FromArgb(212, 204, 208);
        private float _scale = 1f;
        private byte _alpha;

        public bool IsShown { get; private set; }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.Style = WS_POPUP | WS_CLIPSIBLINGS;
                cp.ExStyle = WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW | WS_EX_TOPMOST | WS_EX_TRANSPARENT | WS_EX_LAYERED;
                cp.Parent = 0;
                return cp;
            }
        }

        public M3ToolTipPopup()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            SetTopLevel(true);

            _fadeTimer = new System.Windows.Forms.Timer { Interval = 16 };
            _fadeTimer.Tick += (_, _) =>
            {
                if (IsDisposed || !IsShown || !IsHandleCreated)
                {
                    _fadeTimer.Stop();
                    return;
                }

                int next = _alpha + 42;
                if (next >= TargetAlpha)
                {
                    _alpha = TargetAlpha;
                    M3Style.SetWindowAlpha(Handle, _alpha);
                    _fadeTimer.Stop();
                }
                else
                {
                    _alpha = (byte)next;
                    M3Style.SetWindowAlpha(Handle, _alpha);
                }
            };
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_MOUSEACTIVATE)
            {
                m.Result = new nint(MA_NOACTIVATE);
                return;
            }
            base.WndProc(ref m);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            M3Style.ApplyRoundedWindow(Handle);
        }

        public void ShowFor(
            Control target,
            Entry entry,
            Color surfaceColor,
            Color borderColor,
            Color textColor,
            Color subTextColor,
            int maxWidthLogical)
        {
            if (IsDisposed || target.IsDisposed || !target.IsHandleCreated)
                return;

            _entry = entry;
            _surfaceColor = surfaceColor;
            _borderColor = borderColor;
            _textColor = textColor;
            _subTextColor = subTextColor;
            _scale = target.DpiScale;
            BackColor = surfaceColor;

            Size popupSize = MeasurePopup(target, entry, maxWidthLogical, _scale);
            Rectangle targetRect = target.RectangleToScreen(target.ClientRectangle);
            Rectangle workArea = Screen.FromControl(target).WorkingArea;

            int gap = (int)MathF.Round(8f * _scale);
            int edgePad = (int)MathF.Round(8f * _scale);

            int x = targetRect.Left + (targetRect.Width - popupSize.Width) / 2;
            int y = targetRect.Bottom + gap;
            if (y + popupSize.Height > workArea.Bottom - edgePad)
                y = targetRect.Top - popupSize.Height - gap;

            x = Math.Clamp(x, workArea.Left + edgePad, Math.Max(workArea.Left + edgePad, workArea.Right - popupSize.Width - edgePad));
            y = Math.Clamp(y, workArea.Top + edgePad, Math.Max(workArea.Top + edgePad, workArea.Bottom - popupSize.Height - edgePad));

            if (!IsHandleCreated)
                CreateHandle();
            if (IsDisposed)
                return;

            bool wasShown = IsShown;
            if (!wasShown)
            {
                _alpha = 0;
                M3Style.SetWindowAlpha(Handle, _alpha);
            }

            M3Style.ShowTopMostNoActivate(Handle, x, y, popupSize.Width, popupSize.Height);
            M3Style.ApplyRoundedWindow(Handle);
            IsShown = true;
            Invalidate();
            Update();

            if (!wasShown || _alpha < TargetAlpha)
                _fadeTimer.Start();
        }

        public void HidePopup()
        {
            _fadeTimer.Stop();
            IsShown = false;
            _alpha = 0;
            if (!IsDisposed && IsHandleCreated)
                M3Style.HideNoActivate(Handle);
        }

        private static Size MeasurePopup(Control target, Entry entry, int maxWidthLogical, float s)
        {
            bool isRich = !string.IsNullOrEmpty(entry.Title);
            float padX = (isRich ? 14f : 12f) * s;
            float padY = (isRich ? 10f : 7f) * s;
            float maxTextW = Math.Max(80f * s, maxWidthLogical * s - padX * 2);

            using var g = Graphics.FromHwnd(target.Handle);
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            using var sf = new StringFormat(StringFormat.GenericTypographic)
            {
                Alignment = StringAlignment.Near,
                LineAlignment = StringAlignment.Near,
                Trimming = StringTrimming.EllipsisWord
            };

            float contentW = 0f;
            float contentH = 0f;

            if (isRich)
            {
                float dotExtra = entry.AccentColor.HasValue ? 13f * s : 0f;
                SizeF titleSize = g.MeasureString(entry.Title, M3Palette.Font95Bold, new SizeF(Math.Max(40f, maxTextW - dotExtra), 200f * s), sf);
                contentW = Math.Max(contentW, titleSize.Width + dotExtra);
                contentH += titleSize.Height;

                if (!string.IsNullOrEmpty(entry.Caption))
                {
                    SizeF bodySize = g.MeasureString(entry.Caption, M3Palette.Font85Regular, new SizeF(maxTextW, 400f * s), sf);
                    contentW = Math.Max(contentW, bodySize.Width);
                    contentH += 4f * s + bodySize.Height;
                }
            }
            else
            {
                SizeF textSize = g.MeasureString(entry.Caption, M3Palette.Font85Regular, new SizeF(maxTextW, 400f * s), sf);
                contentW = textSize.Width;
                contentH = textSize.Height;
            }

            int w = (int)MathF.Ceiling(contentW + padX * 2 + 2f * s);
            int h = (int)MathF.Ceiling(contentH + padY * 2 + 2f * s);
            return new Size(Math.Max(w, (int)(48f * s)), Math.Max(h, (int)(26f * s)));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(_surfaceColor);

            float s = _scale;
            using (var borderPen = new Pen(_borderColor, Math.Max(1f, s)))
            {
                g.DrawRectangle(borderPen, 0.5f, 0.5f, Width - 1f, Height - 1f);
            }

            if (_entry is null) return;

            bool isRich = !string.IsNullOrEmpty(_entry.Title);
            float padX = (isRich ? 14f : 12f) * s;
            float padY = (isRich ? 10f : 7f) * s;
            float availW = Math.Max(1f, Width - padX * 2);

            using var sf = new StringFormat(StringFormat.GenericTypographic)
            {
                Alignment = StringAlignment.Near,
                LineAlignment = StringAlignment.Near,
                Trimming = StringTrimming.EllipsisWord
            };

            if (isRich)
            {
                float titleX = padX;
                SizeF titleSize = g.MeasureString(_entry.Title, M3Palette.Font95Bold, new SizeF(availW, Height), sf);

                if (_entry.AccentColor.HasValue)
                {
                    float dotSize = 7f * s;
                    float dotY = padY + (titleSize.Height - dotSize) / 2f;
                    using var dotBrush = new SolidBrush(_entry.AccentColor.Value);
                    g.FillEllipse(dotBrush, padX, dotY, dotSize, dotSize);
                    titleX += dotSize + 6f * s;
                }

                using (var titleBrush = new SolidBrush(_textColor))
                {
                    g.DrawString(_entry.Title, M3Palette.Font95Bold, titleBrush, new RectangleF(titleX, padY, Math.Max(1f, Width - titleX - padX), titleSize.Height + 2f), sf);
                }

                if (!string.IsNullOrEmpty(_entry.Caption))
                {
                    float bodyY = padY + titleSize.Height + 4f * s;
                    using var bodyBrush = new SolidBrush(_subTextColor);
                    g.DrawString(_entry.Caption, M3Palette.Font85Regular, bodyBrush, new RectangleF(padX, bodyY, availW, Math.Max(1f, Height - bodyY - padY + 2f)), sf);
                }
            }
            else
            {
                using var bodyBrush = new SolidBrush(_textColor);
                sf.LineAlignment = StringAlignment.Center;
                g.DrawString(_entry.Caption, M3Palette.Font85Regular, bodyBrush, new RectangleF(padX, 0, availW, Height), sf);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _fadeTimer.Stop();
                _fadeTimer.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
