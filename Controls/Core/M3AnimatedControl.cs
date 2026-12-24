using System.ComponentModel;

namespace YTDLPGUI.Controls;

/// <summary>
/// 具備雙緩衝繪製、60fps 動畫計時器生命週期管理與 High DPI 自動重繪的 M3 控制項抽象基底類別。
/// </summary>
[ToolboxItem(false)]
public abstract class M3AnimatedControl : Control
{
    private readonly System.Windows.Forms.Timer _animTimer;
    private long _lastTimestamp;

    [Category("M3 Expressive"), Description("是否啟用控制項動態與過渡動畫效果。"), DefaultValue(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool EnableAnimation
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            OnEnableAnimationChanged();
            Invalidate();
        }
    } = true;

    [Category("M3 Expressive"), Description("動畫播放速度倍率（0.2~3.0，數值越小越慢、越大越快）。"), DefaultValue(1f)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public float AnimationSpeed
    {
        get;
        set => field = Math.Clamp(value, 0.2f, 3f);
    } = 1f;

    protected bool IsAnimating => _animTimer.Enabled;

    protected M3AnimatedControl(bool supportsTransparent = true, int timerIntervalMs = 16)
    {
        var styles = ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint;
        if (supportsTransparent)
            styles |= ControlStyles.SupportsTransparentBackColor;

        SetStyle(styles, true);
        if (supportsTransparent)
            BackColor = Color.Transparent;

        _animTimer = new System.Windows.Forms.Timer { Interval = Math.Max(10, timerIntervalMs) };
        _animTimer.Tick += OnAnimationTick;
    }

    protected void StartAnimation()
    {
        if (DesignMode || IsDisposed || !IsHandleCreated || !Visible) return;
        if (_animTimer.Enabled) return;
        _lastTimestamp = 0;
        _animTimer.Start();
    }

    protected void StopAnimation()
    {
        if (_animTimer.Enabled)
            _animTimer.Stop();
    }

    /// <summary>推進一幀動畫狀態，回傳 true 表示下一幀需繼續更新。</summary>
    protected abstract bool StepAnimation(float dt);

    /// <summary>控制項恢復顯示或建立 Handle 時檢查是否仍有未完成的動畫需續播。</summary>
    protected virtual bool HasPendingAnimation() => false;

    /// <summary>當 EnableAnimation 屬性變更時供子類別決定是否停用或立即收斂動畫。</summary>
    protected virtual void OnEnableAnimationChanged()
    {
        if (!EnableAnimation)
            StopAnimation();
        else if (HasPendingAnimation())
            StartAnimation();
    }

    private void OnAnimationTick(object? sender, EventArgs e)
    {
        if (!Visible || IsDisposed)
        {
            _animTimer.Stop();
            return;
        }

        float dt = M3Anim.StepDelta(ref _lastTimestamp) * AnimationSpeed;
        if (!StepAnimation(dt))
            _animTimer.Stop();

        Invalidate();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        if (Visible && !DesignMode && HasPendingAnimation())
            StartAnimation();
    }

    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        if (!Visible)
            _animTimer.Stop();
        else if (IsHandleCreated && !DesignMode && HasPendingAnimation())
            StartAnimation();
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
}
