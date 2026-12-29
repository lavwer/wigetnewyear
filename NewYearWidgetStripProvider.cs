using Android.App;
using Android.Appwidget;
using Android.Content;
using Android.OS;

namespace NewYearCountdownM3;

[BroadcastReceiver(Exported = true, Label = "@string/widget_strip_name")]
[IntentFilter(new[] { AppWidgetManager.ActionAppwidgetUpdate })]
[MetaData("android.appwidget.provider", Resource = "@xml/widget_strip_info")]
public class NewYearWidgetStripProvider : AppWidgetProvider
{
    public override void OnUpdate(Context? context, AppWidgetManager? appWidgetManager, int[]? appWidgetIds)
    {
        if (context == null || appWidgetManager == null || appWidgetIds == null) return;
        foreach (int id in appWidgetIds)
        {
            WidgetUpdater.UpdateStripWidget(context, appWidgetManager, id, null);
        }
    }

    public override void OnAppWidgetOptionsChanged(Context? context, AppWidgetManager? appWidgetManager, int appWidgetId, Bundle? newOptions)
    {
        base.OnAppWidgetOptionsChanged(context, appWidgetManager, appWidgetId, newOptions);
        if (context == null || appWidgetManager == null) return;
        WidgetUpdater.UpdateStripWidget(context, appWidgetManager, appWidgetId, newOptions);
    }
}
