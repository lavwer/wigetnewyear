using Android.App;
using Android.Appwidget;
using Android.Content;

namespace NewYearCountdownM3;

[BroadcastReceiver(Exported = true, Label = "@string/widget_strip_name")]
[IntentFilter(new[] { AppWidgetManager.ActionAppwidgetUpdate, WidgetUpdater.ActionRefresh })]
[MetaData("android.appwidget.provider", Resource = "@xml/widget_strip_info")]
public class NewYearWidgetStripProvider : AppWidgetProvider
{
    public override void OnUpdate(Context? context, AppWidgetManager? appWidgetManager, int[]? appWidgetIds)
    {
        if (context == null || appWidgetManager == null || appWidgetIds == null) return;
        foreach (int id in appWidgetIds) WidgetUpdater.UpdateStripWidget(context, appWidgetManager, id);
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
