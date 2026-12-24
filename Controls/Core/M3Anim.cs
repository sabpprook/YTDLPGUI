using System.Diagnostics;

namespace YTDLPGUI.Controls;

/// <summary>零配置的阻尼彈簧物理狀態，供 M3 控制項共用一致的彈性過衝手感。</summary>
internal struct M3Spring
{
    public float Value;
    public float Velocity;

    public void Snap(float value)
    {
        Value = value;
        Velocity = 0f;
    }

    /// <summary>推進一步彈簧物理模擬，回傳是否仍需繼續更新（大步長時自動細分避免高倍率發散）。</summary>
    public bool Step(float target, float stiffness, float damping, float dt, float posEpsilon = 0.0015f, float velEpsilon = 0.005f)
    {
        int subSteps = dt > 0.025f ? (int)MathF.Ceiling(dt / 0.02f) : 1;
        float stepDt = dt / subSteps;
        for (int i = 0; i < subSteps; i++)
        {
            float accel = stiffness * (target - Value) - damping * Velocity;
            Velocity += accel * stepDt;
            Value += Velocity * stepDt;
        }

        if (Math.Abs(target - Value) > posEpsilon || Math.Abs(Velocity) > velEpsilon)
            return true;

        Value = target;
        Velocity = 0f;
        return false;
    }
}

/// <summary>零配置動畫計時與指數補間輔助（改用 Stopwatch.GetTimestamp 省去每控制項配置 Stopwatch）。</summary>
internal static class M3Anim
{
    private static readonly double InvFrequency = 1.0 / Stopwatch.Frequency;

    /// <summary>計算自上次刻度以來的時間差（秒），並限制於安全區間避免視窗切換或模態對話框造成物理發散。</summary>
    public static float StepDelta(ref long lastTimestamp)
    {
        long now = Stopwatch.GetTimestamp();
        float dt = lastTimestamp == 0
            ? 0.016f
            : (float)((now - lastTimestamp) * InvFrequency);
        lastTimestamp = now;
        return Math.Clamp(dt, 0.004f, 0.033f);
    }

    /// <summary>幀率無關的指數平滑補間，回傳是否仍未收斂。</summary>
    public static bool StepExp(ref float current, float target, float speed, float dt, float epsilon = 0.005f)
    {
        current += (target - current) * (1f - MathF.Exp(-speed * dt));
        if (Math.Abs(target - current) > epsilon)
            return true;

        current = target;
        return false;
    }
}
