using System.ComponentModel;

namespace YTDLPGUI.Controls;

/// <summary>
/// 具備雙緩衝繪製、共用單一 60fps 動畫時鐘與 High DPI 自動重繪的 M3 控制項抽象基底類別。
/// 所有活躍中的動畫控制項共享同一個 UI Timer，待機時 0 計時器消耗。
/// </summary>
[ToolboxItem(false)]
public abstract class M3AnimatedControl : Control
{
    private static System.Windows.Forms.Timer? _sharedTimer;
    private static readonly List<M3AnimatedControl> _activeControls = [];

    private readonly bool _supportsTransparent;
    private bool _isAnimating;
    private long _lastTimestamp;

    /// <summary>控制項預設底色（供 Visual Studio 屬性編輯器判斷是否需序列化 BackColor）。</summary>
    protected virtual Color DefaultM3BackColor => _supportsTransparent ? Color.Transparent : M3Palette.Card;

    private bool ShouldSerializeBackColor() => BackColor != DefaultM3BackColor;
    public override void ResetBackColor() => BackColor = DefaultM3BackColor;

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

    protected M3AnimatedControl(bool supportsTransparent = true)
    {
        _supportsTransparent = supportsTransparent;
        var styles = ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint;
        if (supportsTransparent)
            styles |= ControlStyles.SupportsTransparentBackColor;

        SetStyle(styles, true);
        if (supportsTransparent)
            BackColor = Color.Transparent;
    }

    protected void StartAnimation()
    {
        if (DesignMode || IsDisposed || !IsHandleCreated || !Visible) return;
        if (_isAnimating) return;

        _isAnimating = true;
        _lastTimestamp = 0;
        _activeControls.Add(this);

        if (_sharedTimer is null)
        {
            _sharedTimer = new System.Windows.Forms.Timer { Interval = 15 };
            _sharedTimer.Tick += OnSharedAnimationTick;
        }

        if (!_sharedTimer.Enabled)
            _sharedTimer.Start();
    }

    protected void StopAnimation()
    {
        if (!_isAnimating) return;
        _isAnimating = false;
        _activeControls.Remove(this);
        if (_activeControls.Count == 0)
            _sharedTimer?.Stop();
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

    private float AdvanceDelta() => M3Anim.StepDelta(ref _lastTimestamp) * AnimationSpeed;

    private static void OnSharedAnimationTick(object? sender, EventArgs e)
    {
        for (int i = _activeControls.Count - 1; i >= 0; i--)
        {
            if (i >= _activeControls.Count)
                continue;

            M3AnimatedControl ctrl = _activeControls[i];
            if (!ctrl.Visible || ctrl.IsDisposed || !ctrl.IsHandleCreated)
            {
                ctrl._isAnimating = false;
                _activeControls.RemoveAt(i);
                continue;
            }

            float dt = ctrl.AdvanceDelta();
            if (!ctrl.StepAnimation(dt))
            {
                ctrl._isAnimating = false;
                int idx = _activeControls.LastIndexOf(ctrl);
                if (idx >= 0)
                    _activeControls.RemoveAt(idx);
            }

            if (!ctrl.IsDisposed)
                ctrl.Invalidate();
        }

        if (_activeControls.Count == 0)
            _sharedTimer?.Stop();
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
            StopAnimation();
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
            StopAnimation();
        base.Dispose(disposing);
    }
}
