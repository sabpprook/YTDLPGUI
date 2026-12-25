using YTDLPGUI.Controls;

namespace YTDLPGUI;

internal static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => ShowUnhandledException(e.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            if (e.ExceptionObject is Exception ex)
                ShowUnhandledException(ex);
        };

        ApplicationConfiguration.Initialize();
        M3Fonts.InitializeForCurrentOS();
        Application.Run(new fmGUI());
    }

    private static void ShowUnhandledException(Exception ex)
    {
        try
        {
            Form? owner = Form.ActiveForm ?? (Application.OpenForms.Count > 0 ? Application.OpenForms[0] : null);
            string message = $"程式發生未預期的錯誤：\n\n{ex.Message}\n\n{ex.GetType().Name}\n{ex.StackTrace}";

            if (owner is { IsDisposed: false, InvokeRequired: true })
            {
                owner.Invoke(() => M3MessageBox.Show(owner, message, "未預期錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error));
            }
            else
            {
                M3MessageBox.Show(owner is { IsDisposed: false } ? owner : null, message, "未預期錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        catch
        {
            // UI 執行緒無法建立對話框時安靜略過，避免二次崩潰
        }
    }
}
