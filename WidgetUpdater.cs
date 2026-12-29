using Android.App;
using Android.Appwidget;
using Android.Content;
using Android.Graphics;
using Android.OS;
using Android.Views;
using Android.Widget;

namespace NewYearCountdownM3;

internal static class WidgetUpdater
{
    public const string ActionRefresh = "com.cozywinter.newyearcountdown.ACTION_REFRESH_WIDGETS";

    public static void UpdateAllWidgets(Context context)
    {
        var manager = AppWidgetManager.GetInstance(context);
        if (manager == null) return;

        UpdateByType(context, manager, typeof(NewYearWidgetCookieProvider), (c, m, id) => UpdateCookieWidget(c, m, id, null));
        UpdateByType(context, manager, typeof(NewYearWidgetWideProvider), (c, m, id) => UpdateWideWidget(c, m, id, null));
        UpdateByType(context, manager, typeof(NewYearWidgetStripProvider), (c, m, id) => UpdateStripWidget(c, m, id, null));
        UpdateByType(context, manager, typeof(NewYearWidgetMiniProvider), (c, m, id) => UpdateMiniWidget(c, m, id, null));
    }

    private static void UpdateByType(
        Context context,
        AppWidgetManager manager,
        Type providerType,
        Action<Context, AppWidgetManager, int> updater)
    {
        var component = new ComponentName(context, Java.Lang.Class.FromType(providerType));
        var ids = manager.GetAppWidgetIds(component);
        if (ids == null) return;
        foreach (int id in ids)
        {
            updater(context, manager, id);
        }
    }

    private static (int widthPx, int heightPx) GetWidgetRenderSize(
        AppWidgetManager manager,
        int appWidgetId,
        Bundle? options,
        int defaultWdp,
        int defaultHdp)
    {
        var opts = options ?? manager.GetAppWidgetOptions(appWidgetId);
        int wdp = defaultWdp;
        int hdp = defaultHdp;
        if (opts != null)
        {
            int minW = opts.GetInt(AppWidgetManager.OptionAppwidgetMinWidth, 0);
            int maxW = opts.GetInt(AppWidgetManager.OptionAppwidgetMaxWidth, 0);
            int minH = opts.GetInt(AppWidgetManager.OptionAppwidgetMinHeight, 0);
            int maxH = opts.GetInt(AppWidgetManager.OptionAppwidgetMaxHeight, 0);
            if (minW > 0 || maxW > 0) wdp = Math.Max(minW, maxW);
            if (minH > 0 || maxH > 0) hdp = Math.Max(minH, maxH);
        }

        // Keep bitmaps crisp yet compact for Binder transaction limits
        int widthPx = Math.Clamp(wdp * 2, 180, 720);
        int heightPx = Math.Clamp(hdp * 2, 96, 420);
        return (widthPx, heightPx);
    }

    private static void ApplyCountdownChronometer(RemoteViews views, int chronoId, CountdownSnapshot snapshot)
    {
        if (snapshot.IsNewYearDay)
        {
            views.SetChronometerCountDown(chronoId, true);
            views.SetChronometer(chronoId, SystemClock.ElapsedRealtime(), null, false);
            views.SetTextViewText(chronoId, "УРА!");
            return;
        }

        long remainingMs = Math.Max(0L, (long)(snapshot.TargetDate - DateTime.Now).TotalMilliseconds);
        long baseTime = SystemClock.ElapsedRealtime() + remainingMs;
        views.SetChronometerCountDown(chronoId, true);
        views.SetChronometer(chronoId, baseTime, null, true);
    }

    public static void UpdateCookieWidget(Context context, AppWidgetManager manager, int appWidgetId, Bundle? options = null)
    {
        var snapshot = CountdownHelper.GetSnapshot(DateTime.Now);
        var theme = ThemeHelper.Resolve(context);
        bool showDecor = ThemeHelper.GetWidgetSnow(context);
        var (wPx, hPx) = GetWidgetRenderSize(manager, appWidgetId, options, 150, 150);

        var views = new RemoteViews(context.PackageName, Resource.Layout.widget_cookie);
        views.SetInt(Resource.Id.wCookieRoot, "setBackgroundResource", theme.WidgetBgResId);
        views.SetInt(Resource.Id.wCookieDays, "setBackgroundResource", theme.WidgetPillResId);
        views.SetInt(Resource.Id.wCookieFooterPill, "setBackgroundResource", theme.WidgetPillResId);

        ApplyStaticDecor(views, Resource.Id.wCookieDecor, showDecor, theme, wPx, hPx);

        int cookieSize = Math.Clamp(Math.Min(wPx, hPx), 160, 280);
        using var heroBmp = WidgetArtRenderer.CreateCookieBadgeBitmap(theme.Accent, theme.Primary, size: cookieSize, lobes: 12);
        views.SetImageViewBitmap(Resource.Id.wCookieHeroBg, heroBmp);

        views.SetInt(Resource.Id.wCookieMiniBadge, "setColorFilter", theme.SurfaceSoft.ToArgb());
        views.SetInt(Resource.Id.wCookieTree, "setColorFilter", theme.Primary.ToArgb());
        views.SetInt(Resource.Id.wCookieSparkle, "setColorFilter", theme.Primary.ToArgb());

        if (snapshot.IsNewYearDay)
        {
            views.SetTextViewText(Resource.Id.wCookieDays, "УРА");
            views.SetTextViewText(Resource.Id.wCookieDaysLabel, $"с {snapshot.CurrentYear}!");
            views.SetTextViewText(Resource.Id.wCookieFooterPill, "С Новым годом!");
        }
        else
        {
            views.SetTextViewText(Resource.Id.wCookieDays, snapshot.Days.ToString());
            views.SetTextViewText(Resource.Id.wCookieDaysLabel, $"{CountdownHelper.PluralDays(snapshot.Days)} до {snapshot.TargetYear}");
            views.SetTextViewText(Resource.Id.wCookieFooterPill, $"{snapshot.ProgressPercent:0.0}% года");
        }

        views.SetTextColor(Resource.Id.wCookieDays, theme.TextPrimary);
        views.SetTextColor(Resource.Id.wCookieDaysLabel, Color.White);
        views.SetTextColor(Resource.Id.wCookieFooterPill, theme.Primary);

        views.SetOnClickPendingIntent(Resource.Id.wCookieRoot, CreateOpenAppPendingIntent(context, 100 + appWidgetId));
        manager.UpdateAppWidget(appWidgetId, views);
    }

    public static void UpdateWideWidget(Context context, AppWidgetManager manager, int appWidgetId, Bundle? options = null)
    {
        var snapshot = CountdownHelper.GetSnapshot(DateTime.Now);
        var theme = ThemeHelper.Resolve(context);
        bool showPhrase = ThemeHelper.GetShowPhrase(context);
        bool showDecor = ThemeHelper.GetWidgetSnow(context);
        var (wPx, hPx) = GetWidgetRenderSize(manager, appWidgetId, options, 290, 130);

        var views = new RemoteViews(context.PackageName, Resource.Layout.widget_wide);
        views.SetInt(Resource.Id.wWideRoot, "setBackgroundResource", theme.WidgetBgResId);
        views.SetInt(Resource.Id.wWideDaysPillBg, "setBackgroundResource", theme.WidgetPillResId);
        views.SetInt(Resource.Id.wWideChrono, "setBackgroundResource", theme.WidgetPillResId);
        views.SetInt(Resource.Id.wWideTipCard, "setBackgroundResource", theme.WidgetPillResId);

        ApplyStaticDecor(views, Resource.Id.wWideDecor, showDecor, theme, wPx, hPx);

        views.SetInt(Resource.Id.wWideBadgeBg, "setColorFilter", theme.Accent.ToArgb());
        views.SetInt(Resource.Id.wWideIcon, "setColorFilter", Color.White.ToArgb());
        views.SetInt(Resource.Id.wWideRefreshBg, "setColorFilter", theme.SurfaceSoft.ToArgb());
        views.SetInt(Resource.Id.wWideRefresh, "setColorFilter", theme.TextPrimary.ToArgb());
        views.SetInt(Resource.Id.wWideTipIcon, "setColorFilter", theme.Accent.ToArgb());

        views.SetTextViewText(Resource.Id.wWideTitle, snapshot.Headline);
        views.SetTextColor(Resource.Id.wWideTitle, theme.TextPrimary);

        views.SetTextViewText(Resource.Id.wWidePercent, $"{snapshot.ProgressPercent:0.0}% года прошло");
        views.SetTextColor(Resource.Id.wWidePercent, theme.TextSecondary);

        views.SetTextViewText(Resource.Id.wWideDaysPillBg, snapshot.IsNewYearDay ? "УРА" : snapshot.Days.ToString());
        views.SetTextViewText(Resource.Id.wWideDaysLabel, snapshot.IsNewYearDay ? snapshot.CurrentYear.ToString() : CountdownHelper.PluralDays(snapshot.Days));
        views.SetTextColor(Resource.Id.wWideDaysPillBg, theme.TextPrimary);
        views.SetTextColor(Resource.Id.wWideDaysLabel, theme.Primary);

        ApplyCountdownChronometer(views, Resource.Id.wWideChrono, snapshot);
        views.SetTextColor(Resource.Id.wWideChrono, theme.TextPrimary);
        views.SetTextColor(Resource.Id.wWideChronoLabel, theme.Primary);

        int waveW = Math.Clamp(wPx - 40, 320, 680);
        int waveH = Math.Clamp(hPx / 6, 40, 56);
        using var wavyBmp = WidgetArtRenderer.CreateWavyProgressBitmap(
            snapshot.ProgressRatio,
            theme.Accent,
            theme.Track,
            theme.Primary,
            width: waveW,
            height: waveH);
        views.SetImageViewBitmap(Resource.Id.wWideWavyProgress, wavyBmp);

        if (showPhrase)
        {
            views.SetViewVisibility(Resource.Id.wWideTipCard, ViewStates.Visible);
            views.SetTextViewText(Resource.Id.wWideSubtitle, snapshot.CozyPhrase);
            views.SetTextColor(Resource.Id.wWideSubtitle, theme.TextPrimary);
        }
        else
        {
            views.SetViewVisibility(Resource.Id.wWideTipCard, ViewStates.Gone);
        }

        views.SetOnClickPendingIntent(Resource.Id.wWideRoot, CreateOpenAppPendingIntent(context, 200 + appWidgetId));
        views.SetOnClickPendingIntent(Resource.Id.wWideRefreshWrap, CreateRefreshPendingIntent(context, 300 + appWidgetId));
        manager.UpdateAppWidget(appWidgetId, views);
    }

    public static void UpdateStripWidget(Context context, AppWidgetManager manager, int appWidgetId, Bundle? options = null)
    {
        var snapshot = CountdownHelper.GetSnapshot(DateTime.Now);
        var theme = ThemeHelper.Resolve(context);
        bool showDecor = ThemeHelper.GetWidgetSnow(context);
        var (wPx, hPx) = GetWidgetRenderSize(manager, appWidgetId, options, 290, 68);

        var views = new RemoteViews(context.PackageName, Resource.Layout.widget_strip);
        views.SetInt(Resource.Id.wStripRoot, "setBackgroundResource", theme.WidgetBgResId);
        views.SetInt(Resource.Id.wStripDays, "setBackgroundResource", theme.WidgetPillResId);
        views.SetInt(Resource.Id.wStripChrono, "setBackgroundResource", theme.WidgetPillResId);
        views.SetInt(Resource.Id.wStripPercentPill, "setBackgroundResource", theme.WidgetPillResId);

        ApplyStaticDecor(views, Resource.Id.wStripDecor, showDecor, theme, wPx, hPx);

        views.SetInt(Resource.Id.wStripBadgeBg, "setColorFilter", theme.Accent.ToArgb());
        views.SetInt(Resource.Id.wStripIcon, "setColorFilter", Color.White.ToArgb());

        views.SetTextViewText(Resource.Id.wStripDays, snapshot.IsNewYearDay ? "УРА" : $"{snapshot.Days} д");
        views.SetTextViewText(Resource.Id.wStripPercentPill, $"{snapshot.ProgressPercent:0.0}%");
        views.SetTextColor(Resource.Id.wStripDays, theme.TextPrimary);
        views.SetTextColor(Resource.Id.wStripPercentPill, theme.Primary);

        ApplyCountdownChronometer(views, Resource.Id.wStripChrono, snapshot);
        views.SetTextColor(Resource.Id.wStripChrono, theme.TextPrimary);

        int waveW = Math.Clamp(wPx - 40, 320, 680);
        using var wavyBmp = WidgetArtRenderer.CreateWavyProgressBitmap(
            snapshot.ProgressRatio,
            theme.Accent,
            theme.Track,
            theme.Primary,
            width: waveW,
            height: 36);
        views.SetImageViewBitmap(Resource.Id.wStripWavyProgress, wavyBmp);

        views.SetOnClickPendingIntent(Resource.Id.wStripRoot, CreateOpenAppPendingIntent(context, 400 + appWidgetId));
        manager.UpdateAppWidget(appWidgetId, views);
    }

    public static void UpdateMiniWidget(Context context, AppWidgetManager manager, int appWidgetId, Bundle? options = null)
    {
        var snapshot = CountdownHelper.GetSnapshot(DateTime.Now);
        var theme = ThemeHelper.Resolve(context);
        bool showDecor = ThemeHelper.GetWidgetSnow(context);
        var (wPx, hPx) = GetWidgetRenderSize(manager, appWidgetId, options, 150, 68);

        var views = new RemoteViews(context.PackageName, Resource.Layout.widget_mini);
        views.SetInt(Resource.Id.wMiniRoot, "setBackgroundResource", theme.WidgetBgResId);
        views.SetInt(Resource.Id.wMiniDays, "setBackgroundResource", theme.WidgetPillResId);
        views.SetInt(Resource.Id.wMiniPercentPill, "setBackgroundResource", theme.WidgetPillResId);

        ApplyStaticDecor(views, Resource.Id.wMiniDecor, showDecor, theme, wPx, hPx);

        views.SetInt(Resource.Id.wMiniBadgeBg, "setColorFilter", theme.Accent.ToArgb());
        views.SetInt(Resource.Id.wMiniIcon, "setColorFilter", Color.White.ToArgb());

        if (snapshot.IsNewYearDay)
        {
            views.SetTextViewText(Resource.Id.wMiniDays, "УРА");
            views.SetTextViewText(Resource.Id.wMiniLabel, snapshot.CurrentYear.ToString());
            views.SetTextViewText(Resource.Id.wMiniPercentPill, "100%");
        }
        else
        {
            views.SetTextViewText(Resource.Id.wMiniDays, snapshot.Days.ToString());
            views.SetTextViewText(Resource.Id.wMiniLabel, $"до {snapshot.TargetYear}");
            views.SetTextViewText(Resource.Id.wMiniPercentPill, $"{snapshot.ProgressPercent:0}%");
        }

        views.SetTextColor(Resource.Id.wMiniDays, theme.TextPrimary);
        views.SetTextColor(Resource.Id.wMiniLabel, theme.Primary);
        views.SetTextColor(Resource.Id.wMiniPercentPill, theme.Accent);

        views.SetOnClickPendingIntent(Resource.Id.wMiniRoot, CreateOpenAppPendingIntent(context, 500 + appWidgetId));
        manager.UpdateAppWidget(appWidgetId, views);
    }

    private static void ApplyStaticDecor(
        RemoteViews views,
        int imageViewId,
        bool enabled,
        ExpressiveTheme theme,
        int width,
        int height)
    {
        if (enabled)
        {
            using var decorBmp = WidgetArtRenderer.CreateStaticDecorBitmap(
                theme.Accent,
                theme.Primary,
                theme.SnowColor,
                width,
                height);
            views.SetImageViewBitmap(imageViewId, decorBmp);
            views.SetViewVisibility(imageViewId, ViewStates.Visible);
        }
        else
        {
            views.SetViewVisibility(imageViewId, ViewStates.Gone);
        }
    }

    private static PendingIntent CreateOpenAppPendingIntent(Context context, int requestCode)
    {
        var intent = new Intent(context, typeof(MainActivity));
        intent.SetFlags(ActivityFlags.NewTask | ActivityFlags.ClearTop);
        return PendingIntent.GetActivity(
            context,
            requestCode,
            intent,
            PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable)!;
    }

    private static PendingIntent CreateRefreshPendingIntent(Context context, int requestCode)
    {
        var intent = new Intent(context, typeof(NewYearWidgetWideProvider));
        intent.SetAction(ActionRefresh);
        return PendingIntent.GetBroadcast(
            context,
            requestCode,
            intent,
            PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable)!;
    }
}
