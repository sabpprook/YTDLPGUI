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
/// M3 Expressive 淺色櫻桃輕粉漸層提示元件（支援純文字與帶標題的 Rich Tooltip）：
/// 具備左側膠囊色條彈性展開、彩點光環／呼吸光暈、M3Spring 彈簧浮起進場與相鄰元件快速銜接（ReshowDelay）；
/// 底層採用獨立非焦點透明穿透彈窗（WS_EX_NOACTIVATE | WS_EX_TRANSPARENT），不會觸發主視窗 Deactivate。
/// </summary>
public sealed class M3ToolTip : Component
{
    private const long ReshowWindowMs = 600;
    private static readonly Color DefaultSurfaceEnd = Color.FromArgb(255, 244, 246); // #FFF4F6
    private static readonly Color DefaultSubText = Color.FromArgb(82, 71, 76);       // #52474C

    private sealed record Entry(string Caption, string? Title, Color? AccentColor);

    private readonly Dictionary<Control, Entry> _entries = [];
    private readonly System.Windows.Forms.Timer _showTimer;
    private Control? _pendingControl;
    private Control? _activeControl;
    private Form? _trackedForm;
    private M3ToolTipPopup? _popup;
    private long _lastActiveTick;
    private bool _disposed;

    [Category("M3 Expressive"), Description("滑鼠首次停駐後顯示提示的延遲時間 (ms)。"), DefaultValue(500)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int InitialDelay
    {
        get;
        set => field = Math.Max(50, value);
    } = 500;

    [Category("M3 Expressive"), Description("相鄰元件間連續瀏覽提示的快速銜接延遲 (ms)。"), DefaultValue(180)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int ReshowDelay
    {
        get;
        set => field = Math.Max(30, value);
    } = 180;

    [Category("M3 Expressive"), Description("提示框最大寬度 (96 DPI 邏輯像素)。"), DefaultValue(320)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int MaxWidth
    {
        get;
        set => field = Math.Max(140, value);
    } = 320;

    [Category("M3 Expressive"), Description("淺色提示框漸層起始底色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color SurfaceColor { get; set; } = Color.White;
    private bool ShouldSerializeSurfaceColor() => SurfaceColor != Color.White;
    private void ResetSurfaceColor() => SurfaceColor = Color.White;

    [Category("M3 Expressive"), Description("淺色提示框漸層結束底色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color SurfaceEndColor { get; set; } = DefaultSurfaceEnd;
    private bool ShouldSerializeSurfaceEndColor() => SurfaceEndColor != DefaultSurfaceEnd;
    private void ResetSurfaceEndColor() => SurfaceEndColor = DefaultSurfaceEnd;

    [Category("M3 Expressive"), Description("提示框外框線條顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color BorderColor { get; set; } = M3Palette.PrimaryBorder;
    private bool ShouldSerializeBorderColor() => BorderColor != M3Palette.PrimaryBorder;
    private void ResetBorderColor() => BorderColor = M3Palette.PrimaryBorder;

    [Category("M3 Expressive"), Description("左側膠囊強調色條預設顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color AccentColor { get; set; } = M3Palette.Primary;
    private bool ShouldSerializeAccentColor() => AccentColor != M3Palette.Primary;
    private void ResetAccentColor() => AccentColor = M3Palette.Primary;

    [Category("M3 Expressive"), Description("標題與一般提示文字顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color TextColor { get; set; } = M3Palette.TextPrimary;
    private bool ShouldSerializeTextColor() => TextColor != M3Palette.TextPrimary;
    private void ResetTextColor() => TextColor = M3Palette.TextPrimary;

    [Category("M3 Expressive"), Description("Rich Tooltip 內文副標文字顏色。")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color SubTextColor { get; set; } = DefaultSubText;
    private bool ShouldSerializeSubTextColor() => SubTextColor != DefaultSubText;
    private void ResetSubTextColor() => SubTextColor = DefaultSubText;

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
        if (_activeControl is not null || _popup is { IsShown: true })
            _lastActiveTick = Environment.TickCount64;

        _showTimer.Stop();
        _pendingControl = null;
        _activeControl = null;
        _popup?.HidePopup();
    }

    private void OnControlMouseEnter(object? sender, EventArgs e)
    {
        if (_disposed || sender is not Control control || control.IsDisposed || !control.Visible)
            return;

        bool isReshow = _popup is { IsDisposed: false, IsShown: true } ||
                        (_lastActiveTick != 0 && Environment.TickCount64 - _lastActiveTick <= ReshowWindowMs);

        _pendingControl = control;
        _showTimer.Stop();
        _showTimer.Interval = isReshow ? ReshowDelay : InitialDelay;
        _showTimer.Start();
    }

    private void OnControlMouseDown(object? sender, MouseEventArgs e)
    {
        _lastActiveTick = 0;
        Hide();
    }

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
        _popup.ShowFor(target, entry, SurfaceColor, SurfaceEndColor, BorderColor, AccentColor, TextColor, SubTextColor, MaxWidth);
    }

    private void OnParentFormDeactivate(object? sender, EventArgs e)
    {
        _lastActiveTick = 0;
        Hide();
    }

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
        private const byte TargetAlpha = 250;

        private readonly System.Windows.Forms.Timer _animTimer;
        private Entry? _entry;
        private Color _surfaceColor = Color.White;
        private Color _surfaceEndColor = DefaultSurfaceEnd;
        private Color _borderColor = M3Palette.PrimaryBorder;
        private Color _accentColor = M3Palette.Primary;
        private Color _textColor = M3Palette.TextPrimary;
        private Color _subTextColor = DefaultSubText;
        private float _scale = 1f;
        private byte _alpha;
        private float _alphaF;
        private M3Spring _floatSpring;
        private M3Spring _barSpring;
        private float _haloProgress;
        private float _pulsePhase;
        private bool _hasAccentPulse;
        private int _targetX;
        private int _targetY;
        private int _lastAppliedY;
        private float _startOffsetY;
        private long _lastAnimTick;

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

            _animTimer = new System.Windows.Forms.Timer { Interval = 16 };
            _animTimer.Tick += OnAnimTick;
        }

        private void OnAnimTick(object? sender, EventArgs e)
        {
            if (IsDisposed || !IsShown || !IsHandleCreated)
            {
                _animTimer.Stop();
                return;
            }

            float dt = M3Anim.StepDelta(ref _lastAnimTick);
            bool moving = _floatSpring.Step(1f, stiffness: 420f, damping: 25f, dt, posEpsilon: 0.002f, velEpsilon: 0.01f);
            bool barMoving = _barSpring.Step(1f, stiffness: 340f, damping: 22f, dt, posEpsilon: 0.002f, velEpsilon: 0.01f);
            bool fading = M3Anim.StepExp(ref _alphaF, TargetAlpha, speed: 26f, dt, epsilon: 1.5f);

            bool haloMoving = false;
            if (_hasAccentPulse)
            {
                if (_haloProgress < 1f)
                {
                    _haloProgress = MathF.Min(1f, _haloProgress + dt * 2.4f);
                    haloMoving = true;
                }
                _pulsePhase += dt * 3.8f;
                if (_pulsePhase > MathF.Tau)
                    _pulsePhase -= MathF.Tau;
            }

            int nextY = _targetY + (int)MathF.Round(_startOffsetY * (1f - _floatSpring.Value));
            if (nextY != _lastAppliedY)
            {
                _lastAppliedY = nextY;
                M3Style.MoveNoActivate(Handle, _targetX, nextY);
            }

            byte nextAlpha = (byte)Math.Clamp((int)MathF.Round(_alphaF), 0, TargetAlpha);
            if (nextAlpha != _alpha)
            {
                _alpha = nextAlpha;
                M3Style.SetWindowAlpha(Handle, _alpha);
            }

            if (barMoving || haloMoving || _hasAccentPulse)
                Invalidate();

            if (!moving && !barMoving && !fading && !_hasAccentPulse)
            {
                if (_lastAppliedY != _targetY)
                {
                    _lastAppliedY = _targetY;
                    M3Style.MoveNoActivate(Handle, _targetX, _targetY);
                }
                if (_alpha != TargetAlpha)
                {
                    _alpha = TargetAlpha;
                    M3Style.SetWindowAlpha(Handle, _alpha);
                }
                _animTimer.Stop();
            }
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
            Color surfaceEndColor,
            Color borderColor,
            Color accentColor,
            Color textColor,
            Color subTextColor,
            int maxWidthLogical)
        {
            if (IsDisposed || target.IsDisposed || !target.IsHandleCreated)
                return;

            _entry = entry;
            _surfaceColor = surfaceColor;
            _surfaceEndColor = entry.AccentColor.HasValue
                ? M3Palette.Blend(surfaceColor, entry.AccentColor.Value, 0.07f)
                : surfaceEndColor;
            _borderColor = entry.AccentColor.HasValue
                ? M3Palette.Blend(surfaceColor, entry.AccentColor.Value, 0.36f)
                : borderColor;
            _accentColor = entry.AccentColor ?? accentColor;
            _textColor = textColor;
            _subTextColor = subTextColor;
            _scale = target.DpiScale;
            BackColor = surfaceColor;

            Size popupSize = MeasurePopup(target, entry, maxWidthLogical, _scale);
            Rectangle targetRect = target.RectangleToScreen(target.ClientRectangle);
            Rectangle workArea = Screen.FromControl(target).WorkingArea;

            int gap = (int)MathF.Round(9f * _scale);
            int edgePad = (int)MathF.Round(8f * _scale);

            int x = targetRect.Left + (targetRect.Width - popupSize.Width) / 2;
            int y = targetRect.Bottom + gap;
            bool placedBelow = true;
            if (y + popupSize.Height > workArea.Bottom - edgePad)
            {
                y = targetRect.Top - popupSize.Height - gap;
                placedBelow = false;
            }

            x = Math.Clamp(x, workArea.Left + edgePad, Math.Max(workArea.Left + edgePad, workArea.Right - popupSize.Width - edgePad));
            y = Math.Clamp(y, workArea.Top + edgePad, Math.Max(workArea.Top + edgePad, workArea.Bottom - popupSize.Height - edgePad));

            if (!IsHandleCreated)
                CreateHandle();
            if (IsDisposed)
                return;

            // 彈簧浮起進場＋左側色條展開＋彩點光環／呼吸光暈初始化
            _targetX = x;
            _targetY = y;
            _startOffsetY = (placedBelow ? 8f : -8f) * _scale;
            _floatSpring.Snap(0f);
            _barSpring.Snap(0.18f);
            _hasAccentPulse = !string.IsNullOrEmpty(entry.Title) && entry.AccentColor.HasValue;
            _haloProgress = 0f;
            _pulsePhase = 0f;
            _alphaF = 0f;
            _alpha = 0;
            _lastAnimTick = 0;
            _lastAppliedY = _targetY + (int)MathF.Round(_startOffsetY);

            M3Style.SetWindowAlpha(Handle, 0);
            M3Style.ShowTopMostNoActivate(Handle, _targetX, _lastAppliedY, popupSize.Width, popupSize.Height);
            M3Style.ApplyRoundedWindow(Handle);
            IsShown = true;
            Invalidate();
            Update();

            _animTimer.Start();
        }

        public void HidePopup()
        {
            _animTimer.Stop();
            IsShown = false;
            _alpha = 0;
            _alphaF = 0f;
            if (!IsDisposed && IsHandleCreated)
                M3Style.HideNoActivate(Handle);
        }

        private static (float barLeft, float barW, float textLeft, float padRight, float padY) GetMetrics(bool isRich, float s)
        {
            float barLeft = (isRich ? 7f : 6f) * s;
            float barW = 3.5f * s;
            float textLeft = barLeft + barW + (isRich ? 10f : 9f) * s;
            float padRight = (isRich ? 16f : 14f) * s;
            float padY = (isRich ? 12f : 9f) * s;
            return (barLeft, barW, textLeft, padRight, padY);
        }

        private static Size MeasurePopup(Control target, Entry entry, int maxWidthLogical, float s)
        {
            bool isRich = !string.IsNullOrEmpty(entry.Title);
            var (_, _, textLeft, padRight, padY) = GetMetrics(isRich, s);
            float maxTextW = Math.Max(90f * s, maxWidthLogical * s - textLeft - padRight);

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
                float dotExtra = entry.AccentColor.HasValue ? 14f * s : 0f;
                SizeF titleSize = g.MeasureString(entry.Title, M3Palette.Font105Bold, new SizeF(Math.Max(48f, maxTextW - dotExtra), 200f * s), sf);
                contentW = Math.Max(contentW, titleSize.Width + dotExtra);
                contentH += titleSize.Height;

                if (!string.IsNullOrEmpty(entry.Caption))
                {
                    SizeF bodySize = g.MeasureString(entry.Caption, M3Palette.Font95Regular, new SizeF(maxTextW, 400f * s), sf);
                    contentW = Math.Max(contentW, bodySize.Width);
                    contentH += 5f * s + bodySize.Height;
                }
            }
            else
            {
                SizeF textSize = g.MeasureString(entry.Caption, M3Palette.Font95Regular, new SizeF(maxTextW, 400f * s), sf);
                contentW = textSize.Width;
                contentH = textSize.Height;
            }

            int w = (int)MathF.Ceiling(contentW + textLeft + padRight + 2f * s);
            int h = (int)MathF.Ceiling(contentH + padY * 2 + 2f * s);
            return new Size(Math.Max(w, (int)(56f * s)), Math.Max(h, (int)(32f * s)));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            float s = _scale;
            var fullRect = new RectangleF(0f, 0f, Width, Height);

            // 淺色柔白 → 極淡粉對角漸層底板
            using (var bgBrush = new LinearGradientBrush(
                new PointF(0f, 0f),
                new PointF(Width, Height),
                _surfaceColor,
                _surfaceEndColor))
            {
                g.FillRectangle(bgBrush, fullRect);
            }

            // 沿用 Windows 11 DWM 8px 圓角弧度繪製連續柔粉邊框
            float borderW = Math.Max(1f, s);
            var borderRect = new RectangleF(borderW / 2f, borderW / 2f, Math.Max(1f, Width - borderW), Math.Max(1f, Height - borderW));
            using (var borderPath = M3Palette.CreateRoundedRect(borderRect, 8f * s))
            using (var borderPen = new Pen(_borderColor, borderW))
            {
                g.DrawPath(borderPen, borderPath);
            }

            if (_entry is null) return;

            bool isRich = !string.IsNullOrEmpty(_entry.Title);
            var (barLeft, barW, textLeft, padRight, padY) = GetMetrics(isRich, s);
            float availW = Math.Max(1f, Width - textLeft - padRight);

            // 左側圓角膠囊強調色條（由中央向兩端彈性伸展）
            float barInsetY = (isRich ? 10f : 7f) * s;
            float fullBarH = Math.Max(12f * s, Height - barInsetY * 2f);
            float barScale = Math.Clamp(_barSpring.Value, 0.18f, 1.06f);
            float barH = Math.Clamp(fullBarH * barScale, barW, Math.Max(barW, Height - 6f * s));
            float barTop = (Height - barH) / 2f;
            using (var barPath = M3Palette.CreateRoundedRect(new RectangleF(barLeft, barTop, barW, barH), barW / 2f))
            using (var barBrush = new SolidBrush(_accentColor))
            {
                g.FillPath(barBrush, barPath);
            }

            using var sf = new StringFormat(StringFormat.GenericTypographic)
            {
                Alignment = StringAlignment.Near,
                LineAlignment = StringAlignment.Near,
                Trimming = StringTrimming.EllipsisWord
            };

            if (isRich)
            {
                float titleX = textLeft;
                SizeF titleSize = g.MeasureString(_entry.Title, M3Palette.Font105Bold, new SizeF(availW, Height), sf);

                if (_entry.AccentColor.HasValue)
                {
                    Color dotColor = _entry.AccentColor.Value;
                    float dotSize = 7.5f * s;
                    float dotY = padY + (titleSize.Height - dotSize) / 2f;
                    float dotCx = titleX + dotSize / 2f;
                    float dotCy = dotY + dotSize / 2f;

                    // 停留時柔和呼吸光暈
                    float breath = 0.5f + 0.5f * MathF.Sin(_pulsePhase);
                    float glowR = dotSize * (0.62f + 0.24f * breath);
                    int glowAlpha = (int)(26 + 38 * breath);
                    using (var glowBrush = new SolidBrush(Color.FromArgb(glowAlpha, dotColor)))
                    {
                        g.FillEllipse(glowBrush, dotCx - glowR, dotCy - glowR, glowR * 2f, glowR * 2f);
                    }

                    // 進場一次性擴散光環（Halo Pulse）
                    if (_haloProgress > 0f && _haloProgress < 1f)
                    {
                        float eased = 1f - MathF.Pow(1f - _haloProgress, 3f);
                        float haloR = dotSize * (0.5f + 0.95f * eased);
                        int haloAlpha = (int)(120 * (1f - _haloProgress));
                        if (haloAlpha > 1)
                        {
                            using var haloPen = new Pen(Color.FromArgb(haloAlpha, dotColor), Math.Max(1.2f, 1.5f * s));
                            g.DrawEllipse(haloPen, dotCx - haloR, dotCy - haloR, haloR * 2f, haloR * 2f);
                        }
                    }

                    using var dotBrush = new SolidBrush(dotColor);
                    g.FillEllipse(dotBrush, titleX, dotY, dotSize, dotSize);
                    titleX += dotSize + 6.5f * s;
                }

                using (var titleBrush = new SolidBrush(_textColor))
                {
                    g.DrawString(_entry.Title, M3Palette.Font105Bold, titleBrush, new RectangleF(titleX, padY, Math.Max(1f, Width - titleX - padRight), titleSize.Height + 2f), sf);
                }

                if (!string.IsNullOrEmpty(_entry.Caption))
                {
                    float bodyY = padY + titleSize.Height + 5f * s;
                    using var bodyBrush = new SolidBrush(_subTextColor);
                    g.DrawString(_entry.Caption, M3Palette.Font95Regular, bodyBrush, new RectangleF(textLeft, bodyY, availW, Math.Max(1f, Height - bodyY - padY + 2f)), sf);
                }
            }
            else
            {
                using var bodyBrush = new SolidBrush(_textColor);
                sf.LineAlignment = StringAlignment.Center;
                g.DrawString(_entry.Caption, M3Palette.Font95Regular, bodyBrush, new RectangleF(textLeft, 0f, availW, Height), sf);
            }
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
    }
}
