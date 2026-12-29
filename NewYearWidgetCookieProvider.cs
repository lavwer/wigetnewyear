using Android.App;
using Android.Appwidget;
using Android.Content;

namespace NewYearCountdownM3;

[BroadcastReceiver(Exported = true, Label = "@string/widget_cookie_name")]
[IntentFilter(new[] { AppWidgetManager.ActionAppwidgetUpdate, WidgetUpdater.ActionRefresh })]
[MetaData("android.appwidget.provider", Resource = "@xml/widget_cookie_info")]
public class NewYearWidgetCookieProvider : AppWidgetProvider
{
    public override void OnUpdate(Context? context, AppWidgetManager? appWidgetManager, int[]? appWidgetIds)
    {
        if (context == null || appWidgetManager == null || appWidgetIds == null) return;
        foreach (int id in appWidgetIds) WidgetUpdater.UpdateCookieWidget(context, appWidgetManager, id);
    }

    public override void OnReceive(Context? context, Intent? intent)
    {
        base.OnReceive(context, intent);
        if (context != null && intent?.Action == WidgetUpdater.ActionRefresh)
        {
            WidgetUpdater.UpdateAllWidgets(context);
        }
    }
}
