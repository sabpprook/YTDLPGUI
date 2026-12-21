using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace YTDLPGUI.Controls;

/// <summary>Material 3 Expressive（YouTube Red 色系）共用色票、快取字型與繪圖輔助。</summary>
public static class M3Palette
{
    public const string FontFamily = "Microsoft JhengHei UI";

    // 表面與邊框色階
    public static readonly Color Surface = Color.FromArgb(250, 248, 249);           // #FAF8F9
    public static readonly Color Card = Color.White;                                // #FFFFFF
    public static readonly Color Border = Color.FromArgb(236, 229, 232);            // #ECE5E8
    public static readonly Color BorderHover = Color.FromArgb(218, 205, 210);       // #DACDD2
    public static readonly Color InputBg = Color.FromArgb(246, 242, 244);           // #F6F2F4

    // 主色（YouTube Red #FF0033）與 Tonal 色階
    public static readonly Color Primary = Color.FromArgb(255, 0, 51);              // #FF0033
    public static readonly Color PrimaryHover = Color.FromArgb(228, 0, 46);         // #E4002E
    public static readonly Color PrimaryPressed = Color.FromArgb(196, 0, 39);       // #C40027
    public static readonly Color PrimaryTonal = Color.FromArgb(255, 238, 241);      // #FFEEF1
    public static readonly Color PrimaryTonalHover = Color.FromArgb(255, 220, 227); // #FFDCE3
    public static readonly Color PrimaryTonalPulse = Color.FromArgb(255, 204, 214); // #FFCCD6
    public static readonly Color PrimaryBorder = Color.FromArgb(255, 194, 206);     // #FFC2CE

    // 中性色與文字階層
    public static readonly Color NeutralTonal = Color.FromArgb(244, 239, 241);      // #F4EFF1
    public static readonly Color NeutralTonalHover = Color.FromArgb(234, 226, 229); // #EAE2E5
    public static readonly Color TextPrimary = Color.FromArgb(24, 20, 22);          // #181416
    public static readonly Color TextSecondary = Color.FromArgb(108, 97, 102);      // #6C6166
    public static readonly Color TextDisabled = Color.FromArgb(164, 155, 159);      // #A49B9F
    public static readonly Color TrackOff = Color.FromArgb(210, 200, 205);          // #D2C8CD

    // 共用快取字型（避免每幀重複建立 GDI+ Font）
    internal static readonly Font Font8Bold = CreateFont(8F, FontStyle.Bold);
    internal static readonly Font Font85Regular = CreateFont(8.5F);
    internal static readonly Font Font95Regular = CreateFont(9.5F);
    internal static readonly Font Font95Bold = CreateFont(9.5F, FontStyle.Bold);
    internal static readonly Font Font105Bold = CreateFont(10.5F, FontStyle.Bold);

    // 共用快取 StringFormat（UI 執行緒單執行緒繪製使用，避免 60fps 動畫每幀建立/銷毀）
    private static readonly StringFormat FormatNear = BuildTypographicFormat(StringAlignment.Near, ellipsis: false);
    private static readonly StringFormat FormatNearEllipsis = BuildTypographicFormat(StringAlignment.Near, ellipsis: true);
    private static readonly StringFormat FormatCenter = BuildTypographicFormat(StringAlignment.Center, ellipsis: false);
    private static readonly StringFormat FormatCenterEllipsis = BuildTypographicFormat(StringAlignment.Center, ellipsis: true);

    public static Font CreateFont(float size, FontStyle style = FontStyle.Regular) =>
        new(FontFamily, size, style, GraphicsUnit.Point);

    /// <summary>取得快取的光學置中 StringFormat（請勿 Dispose）。</summary>
    internal static StringFormat GetTypographicFormat(StringAlignment alignment = StringAlignment.Near, bool ellipsis = false) =>
        (alignment, ellipsis) switch
        {
            (StringAlignment.Center, true) => FormatCenterEllipsis,
            (StringAlignment.Center, false) => FormatCenter,
            (_, true) => FormatNearEllipsis,
            _ => FormatNear
        };

    private static StringFormat BuildTypographicFormat(StringAlignment alignment, bool ellipsis) =>
        new(StringFormat.GenericTypographic)
        {
            Alignment = alignment,
            LineAlignment = StringAlignment.Center,
            FormatFlags = StringFormatFlags.NoWrap,
            Trimming = ellipsis ? StringTrimming.EllipsisCharacter : StringTrimming.None
        };

    /// <summary>線性混合兩個 RGB 色彩。</summary>
    public static Color Blend(Color from, Color to, float t)
    {
        t = Math.Clamp(t, 0f, 1f);
        int r = (int)(from.R + (to.R - from.R) * t);
        int g = (int)(from.G + (to.G - from.G) * t);
        int b = (int)(from.B + (to.B - from.B) * t);
        return Color.FromArgb(r, g, b);
    }

    /// <summary>建立抗鋸齒圓角矩形路徑，半徑過小時自動退回標準矩形。</summary>
    public static GraphicsPath CreateRoundedRect(RectangleF rect, float radius)
    {
        var path = new GraphicsPath();
        float r = Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2f);
        if (r <= 0.5f)
        {
            path.AddRectangle(rect);
            return path;
        }

        float d = r * 2f;
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}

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

    /// <summary>推進一步彈簧物理模擬，回傳是否仍需繼續更新。</summary>
    public bool Step(float target, float stiffness, float damping, float dt, float posEpsilon = 0.0015f, float velEpsilon = 0.005f)
    {
        float accel = stiffness * (target - Value) - damping * Velocity;
        Velocity += accel * dt;
        Value += Velocity * dt;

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

/// <summary>Win32 DWM 圓角、非焦點彈窗定位、無框拖曳與 High DPI 輔助方法。</summary>
public static partial class M3Style
{
    private const int WM_NCLBUTTONDOWN = 0xA1;
    private const int HTCAPTION = 0x2;
    private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
    private const int DWMWCP_ROUND = 2;
    private const uint SWP_NOSIZE = 0x0001;
    private const uint SWP_NOZORDER = 0x0004;
    private const uint SWP_NOACTIVATE = 0x0010;
    private const uint SWP_SHOWWINDOW = 0x0040;
    private const int SW_HIDE = 0;
    private const uint LWA_ALPHA = 0x02;

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool ReleaseCapture();

    [LibraryImport("user32.dll", EntryPoint = "SendMessageW")]
    private static partial nint SendMessage(nint hWnd, int msg, nint wParam, nint lParam);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool SetWindowPos(nint hWnd, nint hWndInsertAfter, int x, int y, int cx, int cy, uint uFlags);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool ShowWindow(nint hWnd, int nCmdShow);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool SetLayeredWindowAttributes(nint hwnd, uint crKey, byte bAlpha, uint dwFlags);

    [LibraryImport("dwmapi.dll")]
    private static partial int DwmSetWindowAttribute(nint hwnd, int attr, ref int attrValue, int attrSize);

    /// <summary>以最上層顯示但不搶奪焦點（供 ToolTip 與下拉選單使用）。</summary>
    internal static void ShowTopMostNoActivate(nint hWnd, int x, int y, int width, int height) =>
        SetWindowPos(hWnd, new nint(-1), x, y, width, height, SWP_NOACTIVATE | SWP_SHOWWINDOW);

    /// <summary>僅更新已顯示彈窗的座標（不動大小與 Z 軸，降低滑動動畫期間的 DWM 合成開銷）。</summary>
    internal static void MoveNoActivate(nint hWnd, int x, int y) =>
        SetWindowPos(hWnd, 0, x, y, 0, 0, SWP_NOACTIVATE | SWP_NOSIZE | SWP_NOZORDER);

    /// <summary>隱藏彈窗而不改變作用中視窗。</summary>
    internal static void HideNoActivate(nint hWnd) =>
        ShowWindow(hWnd, SW_HIDE);

    /// <summary>設定 WS_EX_LAYERED 視窗整體不透明度（0–255）。</summary>
    internal static void SetWindowAlpha(nint hWnd, byte alpha) =>
        SetLayeredWindowAttributes(hWnd, 0, alpha, LWA_ALPHA);

    /// <summary>套用 Windows 11 原生圓角視窗與陰影。</summary>
    public static void ApplyRoundedWindow(Form form)
    {
        if (form is null || !form.IsHandleCreated) return;
        ApplyRoundedWindow(form.Handle);
    }

    internal static void ApplyRoundedWindow(nint hWnd)
    {
        if (hWnd == 0) return;
        try
        {
            int preference = DWMWCP_ROUND;
            DwmSetWindowAttribute(hWnd, DWMWA_WINDOW_CORNER_PREFERENCE, ref preference, sizeof(int));
        }
        catch
        {
            // 舊版 Windows 不支援 DWM 圓角屬性時安靜略過
        }
    }

    /// <summary>為指定的控制項啟用滑鼠左鍵拖曳移動視窗。</summary>
    public static void EnableWindowDrag(Form form, params ReadOnlySpan<Control> controls)
    {
        foreach (Control ctrl in controls)
        {
            ctrl.MouseDown += (_, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    ReleaseCapture();
                    SendMessage(form.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
                }
            };
        }
    }

    /// <summary>繪製標題列底部的 M3 細分隔線。</summary>
    public static void DrawBottomDivider(Graphics g, Control control)
    {
        float thickness = Math.Max(1f, MathF.Round(control.DpiScale));
        using var pen = new Pen(M3Palette.Border, thickness);
        float y = control.Height - thickness / 2f;
        g.DrawLine(pen, 0, y, control.Width, y);
    }

    /// <summary>確保視窗尺寸不超出目前螢幕的工作區（含工作列安全邊界），並可選置中。</summary>
    public static void FitToWorkingArea(Form form, bool recenter = false)
    {
        if (form is null || form.IsDisposed) return;

        Rectangle area = Screen.FromControl(form).WorkingArea;
        int margin = form.ScalePx(16);
        int maxW = Math.Max(320, area.Width - margin);
        int maxH = Math.Max(240, area.Height - margin);

        if (form.MinimumSize.Width > maxW || form.MinimumSize.Height > maxH)
        {
            form.MinimumSize = new Size(
                Math.Min(form.MinimumSize.Width, maxW),
                Math.Min(form.MinimumSize.Height, maxH));
        }

        if (form.Width > maxW || form.Height > maxH)
        {
            form.Size = new Size(Math.Min(form.Width, maxW), Math.Min(form.Height, maxH));
        }

        if (recenter)
        {
            form.Location = new Point(
                area.Left + (area.Width - form.Width) / 2,
                area.Top + (area.Height - form.Height) / 2);
        }
        else
        {
            ClampToWorkingArea(form);
        }
    }

    /// <summary>將視窗位置夾緊於所屬螢幕的工作區內，避免高 DPI 或靠邊時超出可視範圍。</summary>
    public static void ClampToWorkingArea(Form form)
    {
        if (form is null || form.IsDisposed) return;

        Rectangle area = Screen.FromControl(form).WorkingArea;
        int x = Math.Clamp(form.Left, area.Left, Math.Max(area.Left, area.Right - form.Width));
        int y = Math.Clamp(form.Top, area.Top, Math.Max(area.Top, area.Bottom - form.Height));
        if (x != form.Left || y != form.Top)
            form.Location = new Point(x, y);
    }

    extension(Control control)
    {
        /// <summary>目前控制項相對於 96 DPI 的縮放倍率（1.0 / 1.25 / 1.5 / 2.0 ...）。</summary>
        public float DpiScale => control.DeviceDpi / 96f;

        /// <summary>將 96 DPI 邏輯浮點像素依目前 DeviceDpi 等比縮放。</summary>
        public float ScaleF(float logicalPx) => logicalPx * (control.DeviceDpi / 96f);

        /// <summary>將 96 DPI 邏輯整數像素依目前 DeviceDpi 等比縮放。</summary>
        public int ScalePx(int logicalPx) => (int)MathF.Round(logicalPx * (control.DeviceDpi / 96f));

        /// <summary>安全於 UI 執行緒執行動作，若控制項已釋放或未建立 Handle 則略過。</summary>
        public void RunOnUiThread(Action action)
        {
            if (control.IsDisposed || !control.IsHandleCreated) return;

            if (control.InvokeRequired)
                control.BeginInvoke(() => { if (!control.IsDisposed) action(); });
            else
                action();
        }
    }
}
