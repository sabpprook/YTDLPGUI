using System.Runtime.InteropServices;

namespace YTDLPGUI.Controls;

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

    /// <summary>繪製標題列底部的 M3 細分隔線。</summary>
    public static void DrawBottomDivider(Graphics g, Control control)
    {
        float thickness = Math.Max(1f, MathF.Round(control.DpiScale));
        using var pen = new Pen(M3Palette.Border, thickness);
        float y = control.Height - thickness / 2f;
        g.DrawLine(pen, 0, y, control.Width, y);
    }

    extension(Form form)
    {
        /// <summary>套用 Windows 11 原生圓角視窗與陰影。</summary>
        public void ApplyRoundedWindow()
        {
            if (form is null || !form.IsHandleCreated) return;
            ApplyRoundedWindow(form.Handle);
        }

        /// <summary>為指定的控制項啟用滑鼠左鍵拖曳移動視窗。</summary>
        public void EnableWindowDrag(params ReadOnlySpan<Control> controls)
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

        /// <summary>為無框視窗統一掛載 Windows 11 圓角、High DPI 自適應與可選標題列底部分隔線。</summary>
        public void ApplyFramelessChrome(Control? headerPanel = null, bool fitOnShown = false)
        {
            ArgumentNullException.ThrowIfNull(form);

            if (form.IsHandleCreated)
                form.ApplyRoundedWindow();
            form.HandleCreated += (_, _) => form.ApplyRoundedWindow();

            if (fitOnShown)
                form.Shown += (_, _) => form.FitToWorkingArea();

            form.DpiChanged += (_, _) =>
            {
                form.FitToWorkingArea();
                form.Invalidate(true);
            };

            headerPanel?.Paint += (_, e) => DrawBottomDivider(e.Graphics, headerPanel);
        }

        /// <summary>確保視窗尺寸不超出目前螢幕的工作區（含工作列安全邊界），並可選置中。</summary>
        public void FitToWorkingArea(bool recenter = false)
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
                form.ClampToWorkingArea();
            }
        }

        /// <summary>將視窗位置夾緊於所屬螢幕的工作區內，避免高 DPI 或靠邊時超出可視範圍。</summary>
        public void ClampToWorkingArea()
        {
            if (form is null || form.IsDisposed) return;

            Rectangle area = Screen.FromControl(form).WorkingArea;
            int x = Math.Clamp(form.Left, area.Left, Math.Max(area.Left, area.Right - form.Width));
            int y = Math.Clamp(form.Top, area.Top, Math.Max(area.Top, area.Bottom - form.Height));
            if (x != form.Left || y != form.Top)
                form.Location = new Point(x, y);
        }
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
