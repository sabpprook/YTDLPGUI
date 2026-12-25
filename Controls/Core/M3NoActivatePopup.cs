namespace YTDLPGUI.Controls;

/// <summary>
/// 非焦點最上層自繪彈窗基底類別（供下拉選單與 ToolTip 共用）：
/// 封裝 WS_POPUP / WS_EX_NOACTIVATE / WS_EX_LAYERED、WM_MOUSEACTIVATE 攔截、
/// Windows 11 圓角與 60fps 動畫計時器生命週期。
/// </summary>
internal abstract class M3NoActivatePopup : Control
{
    private const int WS_POPUP = unchecked((int)0x80000000);
    private const int WS_CLIPSIBLINGS = 0x04000000;
    private const int WS_EX_TOPMOST = 0x00000008;
    private const int WS_EX_TRANSPARENT = 0x00000020;
    private const int WS_EX_TOOLWINDOW = 0x00000080;
    private const int WS_EX_LAYERED = 0x00080000;
    private const int WS_EX_NOACTIVATE = 0x08000000;
    private const int WM_MOUSEACTIVATE = 0x0021;
    private const int MA_NOACTIVATE = 3;

    private readonly System.Windows.Forms.Timer _animTimer;
    private long _lastTimestamp;

    /// <summary>是否啟用滑鼠穿透（例如 ToolTip 不阻擋滑鼠事件）。</summary>
    protected virtual bool ClickThrough => false;

    /// <summary>目前彈窗是否處於顯示作用中狀態（為 false 時自動停止動畫計時器）。</summary>
    protected abstract bool IsPopupActive { get; }

    protected M3NoActivatePopup(int timerIntervalMs = 15)
    {
        SetTopLevel(true);
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.UserPaint,
            true);

        _animTimer = new System.Windows.Forms.Timer { Interval = Math.Max(10, timerIntervalMs) };
        _animTimer.Tick += OnAnimationTick;
    }

    protected override CreateParams CreateParams
    {
        get
        {
            CreateParams cp = base.CreateParams;
            cp.Style = ClickThrough ? WS_POPUP | WS_CLIPSIBLINGS : WS_POPUP;
            int exStyle = WS_EX_TOPMOST | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE | WS_EX_LAYERED;
            if (ClickThrough)
            {
                cp.ExStyle = exStyle | WS_EX_TRANSPARENT;
                cp.Parent = 0;
            }
            else
            {
                cp.ExStyle |= exStyle;
            }
            return cp;
        }
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WM_MOUSEACTIVATE)
        {
            m.Result = (nint)MA_NOACTIVATE;
            return;
        }
        base.WndProc(ref m);
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        M3Style.ApplyRoundedWindow(Handle);
    }

    protected void StartPopupAnimation()
    {
        if (IsDisposed || _animTimer.Enabled) return;
        _lastTimestamp = 0;
        _animTimer.Start();
    }

    protected void StopPopupAnimation()
    {
        if (_animTimer.Enabled)
            _animTimer.Stop();
    }

    /// <summary>推進一幀彈窗動畫，回傳 true 表示下一幀需繼續更新。</summary>
    protected abstract bool StepPopupAnimation(float dt);

    private void OnAnimationTick(object? sender, EventArgs e)
    {
        if (IsDisposed || !IsPopupActive || !IsHandleCreated)
        {
            _animTimer.Stop();
            return;
        }

        float dt = M3Anim.StepDelta(ref _lastTimestamp);
        if (!StepPopupAnimation(dt))
            _animTimer.Stop();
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
