using System.Collections.Concurrent;
using System.Drawing.Text;
using System.Text;

namespace YTDLPGUI.Controls;

/// <summary>應用程式全域字體初始化組態（由啟動階段依作業系統探測或外部自訂注入）。</summary>
public sealed record M3FontOptions(
    string UiFontFamily,
    string MonoFontFamily,
    float SizeScale = 1f,
    float MonoSizeOffset = 0f,
    FontStyle DefaultUiStyle = FontStyle.Regular,
    FontStyle DefaultMonoStyle = FontStyle.Regular);

/// <summary>
/// 集中管理 UI 比例字型與等寬字型（Monospace）的作業系統字體退回偵測、快取池與批次套用：
/// - 程式啟動於建立表單前呼叫 InitializeForCurrentOS() 或 Initialize(options) 完成初始化；
/// - 內部按 (IsMono, Size, Style) 隨需快取 GDI+ Font 句柄，避免各處寫死字體名稱、字號與粗體；
/// - GetForText() 使用 SIMD Ascii.IsValid() 零配置判斷純英數／中文，純英數走等寬、含中文自動切回 UI 字型避免系統退回細明體／宋體。
/// </summary>
public static class M3Fonts
{
    private readonly record struct FontKey(bool IsMono, float Size, FontStyle Style);

    private static readonly ConcurrentDictionary<FontKey, Font> Cache = new();
    private static M3FontOptions? _options;

    public static M3FontOptions CurrentOptions => _options ??= ResolveForCurrentOS();
    public static string UiFontFamily => CurrentOptions.UiFontFamily;
    public static string MonoFontFamily => CurrentOptions.MonoFontFamily;

    /// <summary>依目前作業系統版本與本機已安裝字體清單完成初始化（建議於建立第一個 Form 前呼叫）。</summary>
    public static M3FontOptions InitializeForCurrentOS(
        ReadOnlySpan<string> preferredUiFamilies = default,
        ReadOnlySpan<string> preferredMonoFamilies = default,
        float sizeScale = 1f,
        float monoSizeOffset = -0.5f,
        FontStyle defaultUiStyle = FontStyle.Regular,
        FontStyle defaultMonoStyle = FontStyle.Regular)
    {
        var resolved = ResolveForCurrentOS(
            preferredUiFamilies,
            preferredMonoFamilies,
            sizeScale,
            monoSizeOffset,
            defaultUiStyle,
            defaultMonoStyle);
        Initialize(resolved);
        return resolved;
    }

    /// <summary>以明確組態初始化全域字體設定；若字體設定有變更會清空快取重新按需建立。</summary>
    public static void Initialize(M3FontOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        if (options == _options)
            return;

        _options = options;
        Cache.Clear();
    }

    /// <summary>取得快取的 UI 比例字型（請勿 Dispose）。</summary>
    public static Font GetUi(float size, FontStyle? style = null)
    {
        M3FontOptions opts = CurrentOptions;
        return GetCore(opts, isMono: false, size, style ?? opts.DefaultUiStyle);
    }

    /// <summary>取得快取的等寬字型（請勿 Dispose）。</summary>
    public static Font GetMono(float size, FontStyle? style = null)
    {
        M3FontOptions opts = CurrentOptions;
        return GetCore(opts, isMono: true, size, style ?? opts.DefaultMonoStyle);
    }

    /// <summary>
    /// 依文字內容自動挑選最合適字型：
    /// 啟用 preferMono 且文字為純 ASCII（數字、英文、符號）時回傳等寬字型（預設 Regular 避免粗體過於厚重）；
    /// 含中文或其他非 ASCII 字元時自動回傳 UI 字型，避免 GDI+ FontLink 退回細明體／宋體。
    /// </summary>
    public static Font GetForText(
        string? text,
        float size,
        FontStyle uiStyle = FontStyle.Regular,
        bool preferMono = true,
        FontStyle? monoStyle = null)
    {
        M3FontOptions opts = CurrentOptions;
        bool useMono = preferMono && !string.IsNullOrEmpty(text) && Ascii.IsValid(text);
        FontStyle effectiveStyle = useMono ? (monoStyle ?? opts.DefaultMonoStyle) : uiStyle;
        return GetCore(opts, useMono, size, effectiveStyle);
    }

    /// <summary>
    /// 批次為多個控制項套用等寬字型：
    /// - TextBox 會自動依目前顯示內容（含 PlaceholderText）動態切換等寬／UI 字型，避免中文 Hint 或中文路徑退回新細明體；
    /// - 單行 TextBox 同步關閉 AutoSize 並自動計算垂直 Padding，避免不同字體或 DPI 下字尾遭裁切。
    /// </summary>
    public static void ApplyMono(float size, FontStyle? style = null, params ReadOnlySpan<Control> controls)
    {
        Font monoFont = GetMono(size, style);
        foreach (Control ctrl in controls)
        {
            if (ctrl is TextBox tb)
            {
                AttachAdaptiveMonoTextBox(tb, size, style);
                if (!tb.Multiline)
                    AttachAutoVerticalPadding(tb);
            }
            else
            {
                ctrl.Font = monoFont;
            }
        }
    }

    private static void AttachAdaptiveMonoTextBox(TextBox textBox, float size, FontStyle? style)
    {
        FontStyle uiStyle = style ?? CurrentOptions.DefaultUiStyle;

        void SyncFont()
        {
            if (textBox.IsDisposed)
                return;

            string displayed = string.IsNullOrEmpty(textBox.Text) ? textBox.PlaceholderText : textBox.Text;
            Font target = GetForText(displayed, size, uiStyle: uiStyle, preferMono: true, monoStyle: style);
            if (!ReferenceEquals(textBox.Font, target))
                textBox.Font = target;
        }

        SyncFont();
        textBox.TextChanged += (_, _) => SyncFont();
    }

    /// <summary>
    /// 為嵌於容器（如 M3Card）內的單行無邊框 TextBox 關閉 AutoSize 並自動計算垂直 Padding：
    /// Cascadia Mono 等字體的 GDI PreferredHeight 略小於實際下伸部（j/g/y/,/_），
    /// 關閉 AutoSize 搭配置中頂部留白與貼邊底部留白，既垂直置中又絕不裁切字尾。
    /// </summary>
    private static void AttachAutoVerticalPadding(TextBox textBox)
    {
        if (textBox.Parent is not Control container)
            return;

        textBox.AutoSize = false;

        void UpdatePadding()
        {
            if (textBox.IsDisposed || container.IsDisposed)
                return;

            int availH = container.ClientSize.Height;
            int textH = textBox.PreferredHeight;
            if (availH <= 0 || textH <= 0)
                return;

            int descenderSlack = Math.Max(2, container.ScalePx(2));
            int visualH = textH + descenderSlack;
            int bottom = Math.Max(2, container.ScalePx(3));
            int top = Math.Clamp((availH - visualH) / 2, bottom, Math.Max(bottom, availH - visualH - bottom));

            Padding cur = container.Padding;
            if (cur.Top != top || cur.Bottom != bottom)
                container.Padding = new Padding(cur.Left, top, cur.Right, bottom);
        }

        UpdatePadding();
        container.HandleCreated += (_, _) => UpdatePadding();
        container.SizeChanged += (_, _) => UpdatePadding();
        textBox.FontChanged += (_, _) => UpdatePadding();
    }

    /// <summary>批次為多個控制項套用 UI 比例字型。</summary>
    public static void ApplyUi(float size, FontStyle? style = null, params ReadOnlySpan<Control> controls)
    {
        Font font = GetUi(size, style);
        foreach (Control ctrl in controls)
            ctrl.Font = font;
    }

    /// <summary>批次啟用多個 M3ComboBox 的等寬英數渲染模式（純英數等寬、中文項自動切回 UI 字型）。</summary>
    public static void EnableMonoCombo(params ReadOnlySpan<M3ComboBox> combos)
    {
        foreach (M3ComboBox combo in combos)
            combo.UseMonoFont = true;
    }

    private static Font GetCore(M3FontOptions opts, bool isMono, float size, FontStyle style)
    {
        float adjusted = Math.Max(6f, (size + (isMono ? opts.MonoSizeOffset : 0f)) * opts.SizeScale);
        var key = new FontKey(isMono, adjusted, style);
        return Cache.GetOrAdd(key, (k, o) =>
        {
            string family = k.IsMono ? o.MonoFontFamily : o.UiFontFamily;
            return new Font(family, k.Size, k.Style, GraphicsUnit.Point);
        }, opts);
    }

    private static M3FontOptions ResolveForCurrentOS(
        ReadOnlySpan<string> preferredUiFamilies = default,
        ReadOnlySpan<string> preferredMonoFamilies = default,
        float sizeScale = 1f,
        float monoSizeOffset = -0.5f,
        FontStyle defaultUiStyle = FontStyle.Regular,
        FontStyle defaultMonoStyle = FontStyle.Regular)
    {
        bool isWin11OrLater = OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000);

        ReadOnlySpan<string> uiCandidates = preferredUiFamilies.IsEmpty
            ? ["Microsoft JhengHei UI", "Microsoft JhengHei", "Segoe UI"]
            : preferredUiFamilies;

        // Windows 11 內建 Cascadia Mono；Windows 10 優先選系統內建且 FontLink 完整的 Consolas
        ReadOnlySpan<string> monoCandidates = preferredMonoFamilies.IsEmpty
            ? (isWin11OrLater
                ? ["Consolas", "Lucida Console"]
                : ["Consolas", "Lucida Console"])
            : preferredMonoFamilies;

        HashSet<string> installed = GetInstalledFamilyNames();
        string uiFallback = SystemFonts.MessageBoxFont?.FontFamily.Name ?? FontFamily.GenericSansSerif.Name;
        string monoFallback = FontFamily.GenericMonospace.Name;

        return new M3FontOptions(
            UiFontFamily: ResolveFirstAvailable(uiCandidates, installed, uiFallback),
            MonoFontFamily: ResolveFirstAvailable(monoCandidates, installed, monoFallback),
            SizeScale: Math.Clamp(sizeScale, 0.5f, 2f),
            MonoSizeOffset: Math.Clamp(monoSizeOffset, -3f, 3f),
            DefaultUiStyle: defaultUiStyle,
            DefaultMonoStyle: defaultMonoStyle);
    }

    private static HashSet<string> GetInstalledFamilyNames()
    {
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        try
        {
            using var collection = new InstalledFontCollection();
            foreach (FontFamily family in collection.Families)
                names.Add(family.Name);
        }
        catch
        {
            // 無法列舉系統字體時自動退回預設字族
        }
        return names;
    }

    private static string ResolveFirstAvailable(ReadOnlySpan<string> candidates, HashSet<string> installed, string fallback)
    {
        foreach (string candidate in candidates)
        {
            if (!string.IsNullOrWhiteSpace(candidate) && installed.Contains(candidate))
                return candidate;
        }
        return fallback;
    }
}
