using Android.App;
using Android.Appwidget;
using Android.Content;
using Android.OS;

namespace NewYearCountdownM3;

[BroadcastReceiver(Exported = true, Label = "@string/widget_wide_name")]
[IntentFilter(new[] { AppWidgetManager.ActionAppwidgetUpdate, WidgetUpdater.ActionRefresh })]
[MetaData("android.appwidget.provider", Resource = "@xml/widget_wide_info")]
public class NewYearWidgetWideProvider : AppWidgetProvider
{
    public override void OnUpdate(Context? context, AppWidgetManager? appWidgetManager, int[]? appWidgetIds)
    {
        if (context == null || appWidgetManager == null || appWidgetIds == null) return;
        foreach (int id in appWidgetIds)
        {
            WidgetUpdater.UpdateWideWidget(context, appWidgetManager, id, null);
        }
    }

    public override void OnAppWidgetOptionsChanged(Context? context, AppWidgetManager? appWidgetManager, int appWidgetId, Bundle? newOptions)
    {
        base.OnAppWidgetOptionsChanged(context, appWidgetManager, appWidgetId, newOptions);
        if (context == null || appWidgetManager == null) return;
        WidgetUpdater.UpdateWideWidget(context, appWidgetManager, appWidgetId, newOptions);
    }

    public override void OnReceive(Context? context, Intent? intent)
    {
        base.OnReceive(context, intent);
        if (context == null || intent == null) return;
        if (intent.Action == WidgetUpdater.ActionRefresh)
        {
            WidgetUpdater.UpdateAllWidgets(context);
        }
    }
}
