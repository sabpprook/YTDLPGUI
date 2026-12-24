namespace YTDLPGUI.Controls;

/// <summary>
/// 零配置的浮現／隱藏動畫狀態機：支援延遲錯開進場、M3Spring 彈簧進場、無回彈平滑退場，
/// 以及中途反轉時依當前透明度自動縮減延遲的無縫銜接。
/// </summary>
internal struct M3RevealAnimator
{
    private bool _targetRevealed;
    private float _delay;
    private M3Spring _spring;
    private float _alpha;

    public readonly bool IsRevealed => _targetRevealed;
    public readonly float Alpha => _alpha;
    public readonly float SpringValue => _spring.Value;
    public readonly bool IsVisibleNow => _targetRevealed || _alpha > 0.005f;
    public readonly bool IsDelaying => _delay > 0f;

    public static M3RevealAnimator CreateRevealed() => new()
    {
        _targetRevealed = true,
        _spring = new M3Spring { Value = 1f },
        _alpha = 1f
    };

    /// <summary>切換目標顯示狀態；回傳 true 表示需要啟動動畫計時器。</summary>
    public bool SetRevealed(bool revealed, int delayMs, bool immediate, bool disableAnimation)
    {
        _targetRevealed = revealed;

        if (immediate || disableAnimation)
        {
            _delay = 0f;
            _spring.Snap(revealed ? 1f : 0f);
            _alpha = revealed ? 1f : 0f;
            return false;
        }

        float delaySec = Math.Max(0, delayMs) / 1000f;
        // 進退場中途反轉時依目前透明度縮減延遲，避免畫面停滯
        if (revealed && _alpha > 0.05f)
            delaySec *= 1f - Math.Clamp(_alpha, 0f, 1f);
        else if (!revealed && _alpha < 0.95f)
            delaySec *= Math.Clamp(_alpha, 0f, 1f);

        _delay = delaySec;
        return HasPending();
    }

    public readonly bool HasPending()
    {
        if (_delay > 0f) return true;
        float target = _targetRevealed ? 1f : 0f;
        return Math.Abs(_spring.Value - target) > 0.002f ||
               Math.Abs(_spring.Velocity) > 0.01f ||
               Math.Abs(_alpha - target) > 0.004f;
    }

    /// <summary>推進一幀浮現／隱藏物理狀態，回傳是否仍需繼續更新。</summary>
    public bool Step(
        float dt,
        float enterStiffness,
        float enterDamping,
        float enterAlphaSpeed,
        float exitPosSpeed,
        float exitAlphaSpeed)
    {
        if (_delay > 0f)
        {
            _delay = Math.Max(0f, _delay - dt);
            return true;
        }

        if (_targetRevealed)
        {
            bool moving = _spring.Step(1f, enterStiffness, enterDamping, dt, posEpsilon: 0.002f, velEpsilon: 0.01f);
            bool fading = M3Anim.StepExp(ref _alpha, 1f, enterAlphaSpeed, dt, epsilon: 0.004f);
            return moving || fading;
        }

        _spring.Velocity = 0f;
        bool collapsing = M3Anim.StepExp(ref _spring.Value, 0f, exitPosSpeed, dt, epsilon: 0.004f);
        bool fadingOut = M3Anim.StepExp(ref _alpha, 0f, exitAlphaSpeed, dt, epsilon: 0.004f);
        return collapsing || fadingOut;
    }
}
