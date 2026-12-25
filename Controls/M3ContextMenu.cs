using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace YTDLPGUI.Controls;

/// <summary>M3 Expressive 右鍵功能選單項目定義。</summary>
internal sealed record M3ContextMenuItem(
    string Text,
    Action? OnClick = null,
    string? ShortcutText = null,
    bool Enabled = true,
    bool IsDanger = false,
    bool IsSeparator = false)
{
    public static M3ContextMenuItem Separator { get; } = new(string.Empty, IsSeparator: true);
}

/// <summary>
/// M3 Expressive 非焦點右鍵功能選單：
/// 繼承 M3NoActivatePopup（不搶奪 TextBox 焦點與反白選取），
/// 具備 Win11 圓角陰影、淡入微滑動進場、跟隨式粉紅膠囊 Hover、鍵盤導覽與自動避開螢幕邊界。
/// </summary>
internal sealed class M3ContextMenu : M3NoActivatePopup, IMessageFilter
{
    private const int WM_LBUTTONDOWN = 0x0201;
    private const int WM_RBUTTONDOWN = 0x0204;
    private const int WM_MBUTTONDOWN = 0x0207;
    private const int WM_NCLBUTTONDOWN = 0x00A1;
    private const int WM_NCRBUTTONDOWN = 0x00A4;
    private const int WM_MOUSEWHEEL = 0x020A;
    private const int WM_KEYDOWN = 0x0100;

    private readonly Control _owner;

    private IReadOnlyList<M3ContextMenuItem> _items = [];
    private int[] _rowTops = [];
    private int[] _rowHeights = [];
    private int _hoveredIndex = -1;
    private float _hoverY;
    private float _hoverH;
    private float _hoverAlpha;
    private bool _hoverInitialized;

    private float _enterProgress = 1f;
    private int _targetX;
    private int _targetY;
    private int _slideStartOffset;
    private float _dpiScale = 1f;
    private int _padY = 6;

    private bool _isShowing;
    private bool _filterRegistered;
    private Form? _ownerForm;

    public bool IsShowing => _isShowing;
    protected override bool IsPopupActive => _isShowing;

    private M3ContextMenu(Control owner) : base(timerIntervalMs: 15)
    {
        _owner = owner;
        Visible = false;
        BackColor = M3Palette.Card;
        Cursor = Cursors.Hand;
    }

    /// <summary>
    /// 將 M3 Expressive 右鍵選單掛載至目標控制項：
    /// 透過隱藏 ContextMenuStrip 攔截原生右鍵選單，完全保留原生快捷鍵（Ctrl+C/V/X/A/Z）與鍵盤選單鍵。
    /// </summary>
    public static void AttachTo(Control target, Func<IReadOnlyList<M3ContextMenuItem>> itemsFactory)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(itemsFactory);

        M3ContextMenu? menu = null;
        var interceptor = new ContextMenuStrip();

        interceptor.Opening += (_, e) =>
        {
            e.Cancel = true;
            if (target.IsDisposed || !target.IsHandleCreated) return;

            IReadOnlyList<M3ContextMenuItem> items = itemsFactory();
            if (items.Count == 0) return;

            menu ??= new M3ContextMenu(target);
            Point anchor = Cursor.Position;
            Rectangle targetScreen = target.RectangleToScreen(target.ClientRectangle);
            if (!targetScreen.Contains(anchor))
                anchor = new Point(targetScreen.Left + target.ScalePx(16), targetScreen.Top + target.ScalePx(24));

            menu.ShowAt(anchor, items);
        };

        target.ContextMenuStrip = interceptor;
        target.Disposed += (_, _) =>
        {
            menu?.ClosePopup();
            menu?.Dispose();
            menu = null;
            interceptor.Dispose();
        };
    }

    public void ShowAt(Point screenLocation, IReadOnlyList<M3ContextMenuItem> items)
    {
        if (IsDisposed || items.Count == 0 || !_owner.IsHandleCreated) return;

        _items = items;
        _dpiScale = _owner.DpiScale;
        _padY = (int)MathF.Round(6f * _dpiScale);
        _hoveredIndex = -1;
        _hoverAlpha = 0f;
        _hoverInitialized = false;

        Size menuSize = MeasureAndLayout(items, _dpiScale);
        Rectangle wa = Screen.FromPoint(screenLocation).WorkingArea;
        int edgePad = (int)MathF.Round(6f * _dpiScale);

        bool openUpward = screenLocation.Y + menuSize.Height > wa.Bottom - edgePad &&
                          screenLocation.Y - menuSize.Height >= wa.Top + edgePad;
        int rawX = screenLocation.X + menuSize.Width > wa.Right - edgePad
            ? screenLocation.X - menuSize.Width
            : screenLocation.X;
        int rawY = openUpward ? screenLocation.Y - menuSize.Height : screenLocation.Y;

        _targetX = Math.Clamp(rawX, wa.Left + edgePad, Math.Max(wa.Left + edgePad, wa.Right - menuSize.Width - edgePad));
        _targetY = Math.Clamp(rawY, wa.Top + edgePad, Math.Max(wa.Top + edgePad, wa.Bottom - menuSize.Height - edgePad));
        _slideStartOffset = (int)MathF.Round((openUpward ? 6f : -6f) * _dpiScale);

        if (!IsHandleCreated)
            CreateHandle();

        Size = menuSize;
        M3Style.ApplyRoundedWindow(Handle);

        _enterProgress = 0f;
        _isShowing = true;
        Visible = true;

        M3Style.SetWindowAlpha(Handle, 0);
        M3Style.ShowTopMostNoActivate(Handle, _targetX, _targetY + _slideStartOffset, menuSize.Width, menuSize.Height);

        AttachDismissHooks();
        StartPopupAnimation();
        Invalidate();
    }

    public void ClosePopup()
    {
        if (!_isShowing) return;
        _isShowing = false;
        StopPopupAnimation();
        DetachDismissHooks();

        if (IsHandleCreated && !IsDisposed)
        {
            M3Style.HideNoActivate(Handle);
            Visible = false;
        }
    }

    private Size MeasureAndLayout(IReadOnlyList<M3ContextMenuItem> items, float s)
    {
        int itemH = (int)MathF.Round(34f * s);
        int sepH = (int)MathF.Round(9f * s);
        int minW = (int)MathF.Round(188f * s);
        int maxW = (int)MathF.Round(300f * s);
        float padX = 16f * s;
        float shortcutGap = 24f * s;

        _rowTops = new int[items.Count];
        _rowHeights = new int[items.Count];

        int y = _padY;
        float widest = 0f;

        Font itemFont = M3Fonts.GetUi(9.5F);
        Font shortcutFont = M3Fonts.GetMono(8.5F);
        var sf = M3Palette.GetTypographicFormat();

        using var g = Graphics.FromHwnd(_owner.Handle);
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        for (int i = 0; i < items.Count; i++)
        {
            var item = items[i];
            int h = item.IsSeparator ? sepH : itemH;
            _rowTops[i] = y;
            _rowHeights[i] = h;
            y += h;

            if (item.IsSeparator) continue;

            float w = g.MeasureString(item.Text, itemFont, PointF.Empty, sf).Width + padX * 2f;
            if (!string.IsNullOrEmpty(item.ShortcutText))
                w += shortcutGap + g.MeasureString(item.ShortcutText, shortcutFont, PointF.Empty, sf).Width;
            if (w > widest)
                widest = w;
        }

        int totalW = Math.Clamp((int)MathF.Ceiling(widest + 8f * s), minW, maxW);
        int totalH = y + _padY;
        return new Size(totalW, totalH);
    }

    private void AttachDismissHooks()
    {
        if (!_filterRegistered)
        {
            Application.AddMessageFilter(this);
            _filterRegistered = true;
        }

        _ownerForm = _owner.FindForm();
        if (_ownerForm is not null)
        {
            _ownerForm.Deactivate += OnOwnerDismiss;
            _ownerForm.Move += OnOwnerDismiss;
            _ownerForm.Resize += OnOwnerDismiss;
            _ownerForm.FormClosing += OnOwnerFormClosing;
        }
    }

    private void DetachDismissHooks()
    {
        if (_filterRegistered)
        {
            Application.RemoveMessageFilter(this);
            _filterRegistered = false;
        }

        if (_ownerForm is not null)
        {
            _ownerForm.Deactivate -= OnOwnerDismiss;
            _ownerForm.Move -= OnOwnerDismiss;
            _ownerForm.Resize -= OnOwnerDismiss;
            _ownerForm.FormClosing -= OnOwnerFormClosing;
            _ownerForm = null;
        }
    }

    private void OnOwnerDismiss(object? sender, EventArgs e) => ClosePopup();
    private void OnOwnerFormClosing(object? sender, FormClosingEventArgs e) => ClosePopup();

    public bool PreFilterMessage(ref Message m)
    {
        if (!_isShowing || IsDisposed) return false;

        if (m.Msg is WM_LBUTTONDOWN or WM_RBUTTONDOWN or WM_MBUTTONDOWN or WM_NCLBUTTONDOWN or WM_NCRBUTTONDOWN or WM_MOUSEWHEEL)
        {
            if (!Bounds.Contains(Cursor.Position))
                ClosePopup();
            return false;
        }

        if (m.Msg == WM_KEYDOWN)
        {
            Keys key = (Keys)(int)m.WParam;
            if (key == Keys.Escape)
            {
                ClosePopup();
                return true;
            }
            if (key == Keys.Down)
            {
                MoveHover(step: 1);
                return true;
            }
            if (key == Keys.Up)
            {
                MoveHover(step: -1);
                return true;
            }
            if (key == Keys.Enter && IsActionable(_hoveredIndex))
            {
                InvokeAndClose(_hoveredIndex);
                return true;
            }
        }

        return false;
    }

    private void MoveHover(int step)
    {
        int count = _items.Count;
        if (count == 0) return;

        int start = _hoveredIndex < 0 ? (step > 0 ? -1 : count) : _hoveredIndex;
        for (int offset = 1; offset <= count; offset++)
        {
            int idx = (start + step * offset % count + count) % count;
            if (IsActionable(idx))
            {
                SetHoveredIndex(idx);
                return;
            }
        }
    }

    private bool IsActionable(int idx) =>
        idx >= 0 && idx < _items.Count && !_items[idx].IsSeparator && _items[idx].Enabled;

    private int HitTestItem(int y)
    {
        for (int i = 0; i < _items.Count; i++)
        {
            if (y >= _rowTops[i] && y < _rowTops[i] + _rowHeights[i])
                return IsActionable(i) ? i : -1;
        }
        return -1;
    }

    private void SetHoveredIndex(int idx)
    {
        if (idx == _hoveredIndex) return;

        if (_hoveredIndex < 0 && _hoverAlpha < 0.05f && idx >= 0)
        {
            _hoverY = _rowTops[idx];
            _hoverH = _rowHeights[idx];
            _hoverInitialized = true;
        }

        _hoveredIndex = idx;
        Cursor = idx >= 0 ? Cursors.Hand : Cursors.Default;
        StartPopupAnimation();
        Invalidate();
    }

    private void InvokeAndClose(int idx)
    {
        Action? action = _items[idx].OnClick;
        ClosePopup();
        action?.Invoke();
    }

    protected override bool StepPopupAnimation(float dt)
    {
        bool keepRunning = false;

        if (_enterProgress < 1f)
        {
            _enterProgress = Math.Min(1f, _enterProgress + dt / 0.14f);
            float ease = 1f - MathF.Pow(1f - _enterProgress, 3f);
            int curY = _targetY + (int)MathF.Round(_slideStartOffset * (1f - ease));
            byte alpha = (byte)Math.Clamp((int)MathF.Round(ease * 255f), 0, 255);
            if (IsHandleCreated)
            {
                M3Style.SetWindowAlpha(Handle, alpha);
                M3Style.MoveNoActivate(Handle, _targetX, curY);
            }
            if (_enterProgress < 1f)
                keepRunning = true;
        }

        bool hasHover = _hoveredIndex >= 0 && _hoveredIndex < _items.Count;
        keepRunning |= M3Anim.StepExp(ref _hoverAlpha, hasHover ? 1f : 0f, speed: 22f, dt);

        if (hasHover)
        {
            float targetY = _rowTops[_hoveredIndex];
            float targetH = _rowHeights[_hoveredIndex];
            if (!_hoverInitialized)
            {
                _hoverY = targetY;
                _hoverH = targetH;
                _hoverInitialized = true;
            }
            else
            {
                keepRunning |= M3Anim.StepExp(ref _hoverY, targetY, speed: 26f, dt, epsilon: 0.25f);
                keepRunning |= M3Anim.StepExp(ref _hoverH, targetH, speed: 26f, dt, epsilon: 0.25f);
            }
        }

        Invalidate();
        return keepRunning;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        SetHoveredIndex(HitTestItem(e.Y));
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        SetHoveredIndex(-1);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left) return;
        int idx = HitTestItem(e.Y);
        if (idx >= 0)
            InvokeAndClose(idx);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        g.Clear(M3Palette.Card);

        float s = _dpiScale;
        float mx = 6f * s;
        float my = 2f * s;
        float pillRadius = 10f * s;

        if (_hoverAlpha > 0.01f && _hoverH > 2f)
        {
            bool dangerHover = _hoveredIndex >= 0 && _hoveredIndex < _items.Count && _items[_hoveredIndex].IsDanger;
            Color pillBase = dangerHover ? M3Palette.PrimaryTonalHover : M3Palette.PrimaryTonal;
            int alpha = Math.Clamp((int)(_hoverAlpha * 235f), 0, 255);
            var hoverRect = new RectangleF(mx, _hoverY + my, Width - mx * 2f, _hoverH - my * 2f);
            g.FillAndStrokeRoundedRect(hoverRect, pillRadius, Color.FromArgb(alpha, pillBase));
        }

        Font itemFont = M3Fonts.GetUi(9.5F);
        Font shortcutFont = M3Fonts.GetMono(8.5F);
        var sfLeft = M3Palette.GetTypographicFormat(StringAlignment.Near, ellipsis: true);
        float textPadX = 16f * s;
        float sepInsetX = 12f * s;

        for (int i = 0; i < _items.Count; i++)
        {
            var item = _items[i];
            int rowTop = _rowTops[i];
            int rowH = _rowHeights[i];

            if (item.IsSeparator)
            {
                float lineY = rowTop + rowH / 2f;
                using var sepPen = new Pen(M3Palette.Border, Math.Max(1f, s));
                g.DrawLine(sepPen, sepInsetX, lineY, Width - sepInsetX, lineY);
                continue;
            }

            float rightLimit = Width - textPadX;
            if (!string.IsNullOrEmpty(item.ShortcutText))
            {
                SizeF scSize = g.MeasureString(item.ShortcutText, shortcutFont, PointF.Empty, sfLeft);
                float scX = Width - textPadX - scSize.Width;
                Color scColor = item.Enabled ? M3Palette.TextSecondary : M3Palette.TextDisabled;
                using var scBrush = new SolidBrush(scColor);
                g.DrawString(item.ShortcutText, shortcutFont, scBrush, new RectangleF(scX, rowTop, scSize.Width + 2f * s, rowH), sfLeft);
                rightLimit = scX - 10f * s;
            }

            Color fg = !item.Enabled
                ? M3Palette.TextDisabled
                : item.IsDanger
                    ? M3Palette.Primary
                    : M3Palette.TextPrimary;

            using var textBrush = new SolidBrush(fg);
            g.DrawString(item.Text, itemFont, textBrush, new RectangleF(textPadX, rowTop, Math.Max(1f, rightLimit - textPadX), rowH), sfLeft);
        }

        float borderW = Math.Max(1f, s);
        float borderHalf = borderW / 2f;
        using var borderPen = new Pen(M3Palette.Border, borderW);
        g.DrawRectangle(borderPen, borderHalf, borderHalf, Math.Max(1f, Width - borderW), Math.Max(1f, Height - borderW));
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            DetachDismissHooks();
        base.Dispose(disposing);
    }
}
