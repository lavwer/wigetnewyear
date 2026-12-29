using Android.Content;
using Android.Graphics;

namespace NewYearCountdownM3;

internal readonly record struct ExpressiveTheme(
    int ToneIndex,
    bool IsDark,
    string ToneName,
    Color DotColor,
    Color Background,
    Color SurfaceCard,
    Color SurfaceSoft,
    Color Stroke,
    Color Accent,
    Color Primary,
    Color OnPrimary,
    Color TextPrimary,
    Color TextSecondary,
    Color Track,
    Color SnowColor,
    int WidgetBgResId,
    int WidgetPillResId);

internal static class ThemeHelper
{
    public const string PrefsName = "ny_expressive_v3_prefs";
    public const string KeyTone = "tone_index";
    public const string KeyDarkMode = "is_dark_mode";
    public const string KeyWidgetSnow = "widget_decor_static";
    public const string KeyShowPhrase = "show_phrase";

    public const int ToneCount = 5;
    public const int ToneRed = 0;
    public const int ToneGreen = 1;
    public const int ToneBlue = 2;
    public const int TonePurple = 3;
    public const int ToneGray = 4;

    public static readonly string[] ToneNames =
    [
        "Красный",
        "Зелёный",
        "Синий",
        "Фиолетовый",
        "Серый"
    ];

    public static readonly Color[] ToneDots =
    [
        Rgb(0xE0, 0x4A, 0x62),
        Rgb(0x38, 0xB8, 0x76),
        Rgb(0x47, 0xA8, 0xE5),
        Rgb(0x9D, 0x6E, 0xF2),
        Rgb(0x8C, 0x92, 0x9C)
    ];

    public static int GetTone(Context context)
    {
        var prefs = context.GetSharedPreferences(PrefsName, FileCreationMode.Private);
        int val = prefs?.GetInt(KeyTone, ToneRed) ?? ToneRed;
        return Math.Clamp(val, 0, ToneCount - 1);
    }

    public static void SetTone(Context context, int tone)
    {
        var prefs = context.GetSharedPreferences(PrefsName, FileCreationMode.Private);
        prefs?.Edit()?.PutInt(KeyTone, Math.Clamp(tone, 0, ToneCount - 1))?.Apply();
    }

    public static bool GetDarkMode(Context context)
    {
        var prefs = context.GetSharedPreferences(PrefsName, FileCreationMode.Private);
        return prefs?.GetBoolean(KeyDarkMode, true) ?? true;
    }

    public static void SetDarkMode(Context context, bool isDark)
    {
        var prefs = context.GetSharedPreferences(PrefsName, FileCreationMode.Private);
        prefs?.Edit()?.PutBoolean(KeyDarkMode, isDark)?.Apply();
    }

    public static bool GetWidgetSnow(Context context)
    {
        var prefs = context.GetSharedPreferences(PrefsName, FileCreationMode.Private);
        return prefs?.GetBoolean(KeyWidgetSnow, false) ?? false;
    }

    public static void SetWidgetSnow(Context context, bool enabled)
    {
        var prefs = context.GetSharedPreferences(PrefsName, FileCreationMode.Private);
        prefs?.Edit()?.PutBoolean(KeyWidgetSnow, enabled)?.Apply();
    }

    public static bool GetShowPhrase(Context context)
    {
        var prefs = context.GetSharedPreferences(PrefsName, FileCreationMode.Private);
        return prefs?.GetBoolean(KeyShowPhrase, true) ?? true;
    }

    public static void SetShowPhrase(Context context, bool show)
    {
        var prefs = context.GetSharedPreferences(PrefsName, FileCreationMode.Private);
        prefs?.Edit()?.PutBoolean(KeyShowPhrase, show)?.Apply();
    }

    public static ExpressiveTheme Resolve(Context context)
    {
        return Resolve(GetTone(context), GetDarkMode(context));
    }

    public static ExpressiveTheme Resolve(int tone, bool isDark)
    {
        int t = Math.Clamp(tone, 0, ToneCount - 1);
        return (t, isDark) switch
        {
            // 0: Red / New Year (default, matching video)
            (0, true) => new ExpressiveTheme(
                0, true, ToneNames[0], ToneDots[0],
                Rgb(0x1A, 0x0E, 0x12), Rgb(0x28, 0x17, 0x1C), Rgb(0x36, 0x1F, 0x26), Rgb(0x47, 0x26, 0x30),
                Rgb(0xE0, 0x4A, 0x62), Rgb(0xF2, 0xB8, 0xC6), Rgb(0x3B, 0x10, 0x18),
                Rgb(0xFC, 0xF2, 0xF4), Rgb(0xD1, 0xAE, 0xB6), Rgb(0x42, 0x24, 0x2D), Argb(0xB8, 0xFF, 0xF4, 0xF6),
                Resource.Drawable.bg_widget_t0_dark, Resource.Drawable.bg_wpill_t0_dark),
            (0, false) => new ExpressiveTheme(
                0, false, ToneNames[0], ToneDots[0],
                Rgb(0xFC, 0xF2, 0xF4), Rgb(0xF6, 0xE2, 0xE6), Rgb(0xEE, 0xD0, 0xD6), Rgb(0xE4, 0xBE, 0xC7),
                Rgb(0xC8, 0x33, 0x4E), Rgb(0xC8, 0x33, 0x4E), Rgb(0xFF, 0xFF, 0xFF),
                Rgb(0x2B, 0x14, 0x1A), Rgb(0x6E, 0x4A, 0x53), Rgb(0xE8, 0xC8, 0xCF), Argb(0xCC, 0xFF, 0xFF, 0xFF),
                Resource.Drawable.bg_widget_t0_light, Resource.Drawable.bg_wpill_t0_light),

            // 1: Green / Fir
            (1, true) => new ExpressiveTheme(
                1, true, ToneNames[1], ToneDots[1],
                Rgb(0x0E, 0x1A, 0x14), Rgb(0x16, 0x29, 0x1F), Rgb(0x20, 0x38, 0x2B), Rgb(0x28, 0x47, 0x36),
                Rgb(0x42, 0xB8, 0x7A), Rgb(0xA8, 0xE8, 0xC2), Rgb(0x0B, 0x30, 0x1C),
                Rgb(0xEF, 0xFA, 0xF3), Rgb(0xA5, 0xCC, 0xB5), Rgb(0x26, 0x42, 0x33), Argb(0xB8, 0xF0, 0xFF, 0xF5),
                Resource.Drawable.bg_widget_t1_dark, Resource.Drawable.bg_wpill_t1_dark),
            (1, false) => new ExpressiveTheme(
                1, false, ToneNames[1], ToneDots[1],
                Rgb(0xF1, 0xFA, 0xF4), Rgb(0xDC, 0xF1, 0xE4), Rgb(0xCB, 0xE8, 0xD6), Rgb(0xB8, 0xDC, 0xC5),
                Rgb(0x18, 0x7A, 0x47), Rgb(0x18, 0x7A, 0x47), Rgb(0xFF, 0xFF, 0xFF),
                Rgb(0x10, 0x28, 0x1B), Rgb(0x43, 0x6B, 0x54), Rgb(0xC2, 0xE0, 0xCD), Argb(0xCC, 0xFF, 0xFF, 0xFF),
                Resource.Drawable.bg_widget_t1_light, Resource.Drawable.bg_wpill_t1_light),

            // 2: Blue / Frost
            (2, true) => new ExpressiveTheme(
                2, true, ToneNames[2], ToneDots[2],
                Rgb(0x0E, 0x17, 0x1E), Rgb(0x16, 0x25, 0x30), Rgb(0x1F, 0x34, 0x44), Rgb(0x28, 0x43, 0x56),
                Rgb(0x4F, 0xB4, 0xE8), Rgb(0xA8, 0xDC, 0xFA), Rgb(0x08, 0x2A, 0x3D),
                Rgb(0xEF, 0xF7, 0xFC), Rgb(0xA5, 0xC4, 0xD6), Rgb(0x26, 0x3D, 0x4D), Argb(0xC0, 0xF0, 0xF9, 0xFF),
                Resource.Drawable.bg_widget_t2_dark, Resource.Drawable.bg_wpill_t2_dark),
            (2, false) => new ExpressiveTheme(
                2, false, ToneNames[2], ToneDots[2],
                Rgb(0xF0, 0xF7, 0xFC), Rgb(0xDC, 0xEB, 0xF5), Rgb(0xCB, 0xE1, 0xF0), Rgb(0xB8, 0xD5, 0xE8),
                Rgb(0x17, 0x6F, 0xA3), Rgb(0x17, 0x6F, 0xA3), Rgb(0xFF, 0xFF, 0xFF),
                Rgb(0x10, 0x24, 0x30), Rgb(0x44, 0x65, 0x78), Rgb(0xC2, 0xDA, 0xEA), Argb(0xCC, 0xFF, 0xFF, 0xFF),
                Resource.Drawable.bg_widget_t2_light, Resource.Drawable.bg_wpill_t2_light),

            // 3: Purple / Winter Evening
            (3, true) => new ExpressiveTheme(
                3, true, ToneNames[3], ToneDots[3],
                Rgb(0x16, 0x10, 0x1E), Rgb(0x24, 0x1A, 0x30), Rgb(0x31, 0x24, 0x42), Rgb(0x3D, 0x2D, 0x54),
                Rgb(0xA8, 0x7B, 0xF5), Rgb(0xD9, 0xC4, 0xFF), Rgb(0x28, 0x12, 0x4D),
                Rgb(0xF6, 0xF2, 0xFC), Rgb(0xC0, 0xB0, 0xD8), Rgb(0x39, 0x29, 0x4F), Argb(0xB8, 0xF7, 0xF2, 0xFF),
                Resource.Drawable.bg_widget_t3_dark, Resource.Drawable.bg_wpill_t3_dark),
            (3, false) => new ExpressiveTheme(
                3, false, ToneNames[3], ToneDots[3],
                Rgb(0xF6, 0xF2, 0xFC), Rgb(0xE8, 0xDD, 0xF7), Rgb(0xDB, 0xCB, 0xF2), Rgb(0xCE, 0xBA, 0xEA),
                Rgb(0x6A, 0x3A, 0xB8), Rgb(0x6A, 0x3A, 0xB8), Rgb(0xFF, 0xFF, 0xFF),
                Rgb(0x21, 0x13, 0x33), Rgb(0x5D, 0x47, 0x78), Rgb(0xD2, 0xC2, 0xEB), Argb(0xCC, 0xFF, 0xFF, 0xFF),
                Resource.Drawable.bg_widget_t3_light, Resource.Drawable.bg_wpill_t3_light),

            // 4: Gray / Snow Graphite
            (4, true) => new ExpressiveTheme(
                4, true, ToneNames[4], ToneDots[4],
                Rgb(0x14, 0x15, 0x17), Rgb(0x22, 0x24, 0x28), Rgb(0x2F, 0x32, 0x38), Rgb(0x3B, 0x3E, 0x46),
                Rgb(0xB8, 0xBE, 0xC8), Rgb(0xDC, 0xE0, 0xE6), Rgb(0x1C, 0x1F, 0x24),
                Rgb(0xF4, 0xF5, 0xF7), Rgb(0xB2, 0xB6, 0xBE), Rgb(0x34, 0x37, 0x3E), Argb(0xB8, 0xFF, 0xFF, 0xFF),
                Resource.Drawable.bg_widget_t4_dark, Resource.Drawable.bg_wpill_t4_dark),
            _ => new ExpressiveTheme(
                4, false, ToneNames[4], ToneDots[4],
                Rgb(0xF4, 0xF5, 0xF7), Rgb(0xE4, 0xE6, 0xEB), Rgb(0xD8, 0xDB, 0xE2), Rgb(0xCB, 0xCF, 0xD8),
                Rgb(0x4B, 0x51, 0x5C), Rgb(0x4B, 0x51, 0x5C), Rgb(0xFF, 0xFF, 0xFF),
                Rgb(0x1B, 0x1E, 0x23), Rgb(0x59, 0x5F, 0x6A), Rgb(0xCF, 0xD3, 0xDC), Argb(0xCC, 0xFF, 0xFF, 0xFF),
                Resource.Drawable.bg_widget_t4_light, Resource.Drawable.bg_wpill_t4_light)
        };
    }

    private static Color Rgb(int r, int g, int b) => new(r, g, b);
    private static Color Argb(int a, int r, int g, int b) => new(r, g, b, a);
}
