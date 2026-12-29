using Android.App;
using Android.Appwidget;
using Android.Content;
using Android.Graphics;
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

        UpdateByType(context, manager, typeof(NewYearWidgetCookieProvider), UpdateCookieWidget);
        UpdateByType(context, manager, typeof(NewYearWidgetWideProvider), UpdateWideWidget);
        UpdateByType(context, manager, typeof(NewYearWidgetStripProvider), UpdateStripWidget);
        UpdateByType(context, manager, typeof(NewYearWidgetMiniProvider), UpdateMiniWidget);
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

    public static void UpdateCookieWidget(Context context, AppWidgetManager manager, int appWidgetId)
    {
        var snapshot = CountdownHelper.GetSnapshot(DateTime.Now);
        var theme = ThemeHelper.Resolve(context);
        bool showDecor = ThemeHelper.GetWidgetSnow(context);

        var views = new RemoteViews(context.PackageName, Resource.Layout.widget_cookie);
        views.SetInt(Resource.Id.wCookieRoot, "setBackgroundResource", theme.WidgetBgResId);
        views.SetInt(Resource.Id.wCookieFooterPill, "setBackgroundResource", theme.WidgetPillResId);
        views.SetInt(Resource.Id.wCookieDaysPill, "setBackgroundResource", theme.WidgetPillResId);

        ApplyStaticDecor(views, Resource.Id.wCookieDecor, showDecor, theme, 260, 260);

        using var heroBmp = WidgetArtRenderer.CreateCookieBadgeBitmap(theme.Accent, theme.Primary, size: 200, lobes: 12);
        views.SetImageViewBitmap(Resource.Id.wCookieHeroBg, heroBmp);

        views.SetInt(Resource.Id.wCookieMiniBadge, "setColorFilter", theme.SurfaceSoft.ToArgb());
        views.SetInt(Resource.Id.wCookieTree, "setColorFilter", theme.Primary.ToArgb());
        views.SetInt(Resource.Id.wCookieSparkle, "setColorFilter", theme.Primary.ToArgb());

        if (snapshot.IsNewYearDay)
        {
            views.SetTextViewText(Resource.Id.wCookieDays, "УРА");
            views.SetTextViewText(Resource.Id.wCookieDaysPill, $"с {snapshot.CurrentYear}!");
            views.SetTextViewText(Resource.Id.wCookieFooterPill, "С Новым годом!");
        }
        else
        {
            views.SetTextViewText(Resource.Id.wCookieDays, snapshot.Days.ToString());
            views.SetTextViewText(Resource.Id.wCookieDaysPill, $"{CountdownHelper.PluralDays(snapshot.Days)} до {snapshot.TargetYear}");
            views.SetTextViewText(Resource.Id.wCookieFooterPill, $"{snapshot.ProgressPercent:0.0}% года");
        }

        views.SetTextColor(Resource.Id.wCookieDays, Color.White);
        views.SetTextColor(Resource.Id.wCookieDaysPill, theme.TextPrimary);
        views.SetTextColor(Resource.Id.wCookieFooterPill, theme.Primary);

        views.SetOnClickPendingIntent(Resource.Id.wCookieRoot, CreateOpenAppPendingIntent(context, 100 + appWidgetId));
        manager.UpdateAppWidget(appWidgetId, views);
    }

    public static void UpdateWideWidget(Context context, AppWidgetManager manager, int appWidgetId)
    {
        var snapshot = CountdownHelper.GetSnapshot(DateTime.Now);
        var theme = ThemeHelper.Resolve(context);
        bool showPhrase = ThemeHelper.GetShowPhrase(context);
        bool showDecor = ThemeHelper.GetWidgetSnow(context);

        var views = new RemoteViews(context.PackageName, Resource.Layout.widget_wide);
        views.SetInt(Resource.Id.wWideRoot, "setBackgroundResource", theme.WidgetBgResId);
        views.SetInt(Resource.Id.wWideTipCard, "setBackgroundResource", theme.WidgetPillResId);
        views.SetInt(Resource.Id.wWideDaysPill, "setBackgroundResource", theme.WidgetPillResId);
        views.SetInt(Resource.Id.wWideHoursPill, "setBackgroundResource", theme.WidgetPillResId);
        views.SetInt(Resource.Id.wWideMinutesPill, "setBackgroundResource", theme.WidgetPillResId);

        ApplyStaticDecor(views, Resource.Id.wWideDecor, showDecor, theme, 460, 220);

        views.SetInt(Resource.Id.wWideBadgeBg, "setColorFilter", theme.Accent.ToArgb());
        views.SetInt(Resource.Id.wWideIcon, "setColorFilter", Color.White.ToArgb());
        views.SetInt(Resource.Id.wWideRefreshBg, "setColorFilter", theme.SurfaceSoft.ToArgb());
        views.SetInt(Resource.Id.wWideRefresh, "setColorFilter", theme.TextPrimary.ToArgb());
        views.SetInt(Resource.Id.wWideTipIcon, "setColorFilter", theme.Accent.ToArgb());

        views.SetTextViewText(Resource.Id.wWideTitle, snapshot.Headline);
        views.SetTextColor(Resource.Id.wWideTitle, theme.TextPrimary);

        views.SetTextViewText(Resource.Id.wWidePercent, $"{snapshot.ProgressPercent:0.0}% года прошло");
        views.SetTextColor(Resource.Id.wWidePercent, theme.TextSecondary);

        views.SetTextViewText(Resource.Id.wWideDays, snapshot.Days.ToString());
        views.SetTextViewText(Resource.Id.wWideHours, snapshot.Hours.ToString("00"));
        views.SetTextViewText(Resource.Id.wWideMinutes, snapshot.Minutes.ToString("00"));

        views.SetTextViewText(Resource.Id.wWideDaysPill, CountdownHelper.PluralDays(snapshot.Days));
        views.SetTextViewText(Resource.Id.wWideHoursPill, CountdownHelper.PluralHours(snapshot.Hours));
        views.SetTextViewText(Resource.Id.wWideMinutesPill, CountdownHelper.PluralMinutes(snapshot.Minutes));

        views.SetTextColor(Resource.Id.wWideDays, theme.TextPrimary);
        views.SetTextColor(Resource.Id.wWideHours, theme.TextPrimary);
        views.SetTextColor(Resource.Id.wWideMinutes, theme.TextPrimary);
        views.SetTextColor(Resource.Id.wWideDaysPill, theme.Primary);
        views.SetTextColor(Resource.Id.wWideHoursPill, theme.Primary);
        views.SetTextColor(Resource.Id.wWideMinutesPill, theme.Primary);

        using var wavyBmp = WidgetArtRenderer.CreateWavyProgressBitmap(
            snapshot.ProgressRatio,
            theme.Accent,
            theme.Track,
            theme.Primary,
            width: 560,
            height: 46);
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

    public static void UpdateStripWidget(Context context, AppWidgetManager manager, int appWidgetId)
    {
        var snapshot = CountdownHelper.GetSnapshot(DateTime.Now);
        var theme = ThemeHelper.Resolve(context);
        bool showDecor = ThemeHelper.GetWidgetSnow(context);

        var views = new RemoteViews(context.PackageName, Resource.Layout.widget_strip);
        views.SetInt(Resource.Id.wStripRoot, "setBackgroundResource", theme.WidgetBgResId);
        views.SetInt(Resource.Id.wStripDaysPill, "setBackgroundResource", theme.WidgetPillResId);
        views.SetInt(Resource.Id.wStripHoursPill, "setBackgroundResource", theme.WidgetPillResId);
        views.SetInt(Resource.Id.wStripMinutesPill, "setBackgroundResource", theme.WidgetPillResId);
        views.SetInt(Resource.Id.wStripPercentPill, "setBackgroundResource", theme.WidgetPillResId);

        ApplyStaticDecor(views, Resource.Id.wStripDecor, showDecor, theme, 460, 120);

        views.SetInt(Resource.Id.wStripBadgeBg, "setColorFilter", theme.Accent.ToArgb());
        views.SetInt(Resource.Id.wStripIcon, "setColorFilter", Color.White.ToArgb());

        views.SetTextViewText(Resource.Id.wStripDays, snapshot.Days.ToString());
        views.SetTextViewText(Resource.Id.wStripHours, snapshot.Hours.ToString("00"));
        views.SetTextViewText(Resource.Id.wStripMinutes, snapshot.Minutes.ToString("00"));
        views.SetTextViewText(Resource.Id.wStripPercentPill, $"{snapshot.ProgressPercent:0.0}%");

        views.SetTextColor(Resource.Id.wStripDays, theme.TextPrimary);
        views.SetTextColor(Resource.Id.wStripHours, theme.TextPrimary);
        views.SetTextColor(Resource.Id.wStripMinutes, theme.TextPrimary);
        views.SetTextColor(Resource.Id.wStripDaysPill, theme.Primary);
        views.SetTextColor(Resource.Id.wStripHoursPill, theme.Primary);
        views.SetTextColor(Resource.Id.wStripMinutesPill, theme.Primary);
        views.SetTextColor(Resource.Id.wStripPercentPill, theme.Primary);

        using var wavyBmp = WidgetArtRenderer.CreateWavyProgressBitmap(
            snapshot.ProgressRatio,
            theme.Accent,
            theme.Track,
            theme.Primary,
            width: 560,
            height: 36);
        views.SetImageViewBitmap(Resource.Id.wStripWavyProgress, wavyBmp);

        views.SetOnClickPendingIntent(Resource.Id.wStripRoot, CreateOpenAppPendingIntent(context, 400 + appWidgetId));
        manager.UpdateAppWidget(appWidgetId, views);
    }

    public static void UpdateMiniWidget(Context context, AppWidgetManager manager, int appWidgetId)
    {
        var snapshot = CountdownHelper.GetSnapshot(DateTime.Now);
        var theme = ThemeHelper.Resolve(context);
        bool showDecor = ThemeHelper.GetWidgetSnow(context);

        var views = new RemoteViews(context.PackageName, Resource.Layout.widget_mini);
        views.SetInt(Resource.Id.wMiniRoot, "setBackgroundResource", theme.WidgetBgResId);
        views.SetInt(Resource.Id.wMiniLabelPill, "setBackgroundResource", theme.WidgetPillResId);
        views.SetInt(Resource.Id.wMiniPercentPill, "setBackgroundResource", theme.WidgetPillResId);

        ApplyStaticDecor(views, Resource.Id.wMiniDecor, showDecor, theme, 260, 120);

        views.SetInt(Resource.Id.wMiniBadgeBg, "setColorFilter", theme.Accent.ToArgb());
        views.SetInt(Resource.Id.wMiniIcon, "setColorFilter", Color.White.ToArgb());

        if (snapshot.IsNewYearDay)
        {
            views.SetTextViewText(Resource.Id.wMiniDays, "УРА");
            views.SetTextViewText(Resource.Id.wMiniLabelPill, snapshot.CurrentYear.ToString());
            views.SetTextViewText(Resource.Id.wMiniPercentPill, "100%");
        }
        else
        {
            views.SetTextViewText(Resource.Id.wMiniDays, snapshot.Days.ToString());
            views.SetTextViewText(Resource.Id.wMiniLabelPill, $"до {snapshot.TargetYear}");
            views.SetTextViewText(Resource.Id.wMiniPercentPill, $"{snapshot.ProgressPercent:0}%");
        }

        views.SetTextColor(Resource.Id.wMiniDays, theme.TextPrimary);
        views.SetTextColor(Resource.Id.wMiniLabelPill, theme.Primary);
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
