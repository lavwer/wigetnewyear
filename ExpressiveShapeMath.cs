using Android.Graphics;

namespace NewYearCountdownM3;

internal static class ExpressiveShapeMath
{
    public static void BuildCookiePath(global::Android.Graphics.Path path, float cx, float cy, float outerRadius, float innerRadius, int lobes, int steps = 84)
    {
        path.Reset();
        double tau = Math.PI * 2.0;
        for (int i = 0; i <= steps; i++)
        {
            double angle = (i / (double)steps) * tau;
            double r = innerRadius + (outerRadius - innerRadius) * (0.5 + 0.5 * Math.Cos(lobes * angle));
            float x = cx + (float)(r * Math.Cos(angle));
            float y = cy + (float)(r * Math.Sin(angle));
            if (i == 0) path.MoveTo(x, y);
            else path.LineTo(x, y);
        }
        path.Close();
    }

    public static void BuildCloverPath(global::Android.Graphics.Path path, float cx, float cy, float radius)
    {
        BuildCookiePath(path, cx, cy, radius, radius * 0.62f, 4, 64);
    }

    public static void BuildSparklePath(global::Android.Graphics.Path path, float cx, float cy, float radius)
    {
        path.Reset();
        float k = radius * 0.24f;
        path.MoveTo(cx, cy - radius);
        path.QuadTo(cx + k, cy - k, cx + radius, cy);
        path.QuadTo(cx + k, cy + k, cx, cy + radius);
        path.QuadTo(cx - k, cy + k, cx - radius, cy);
        path.QuadTo(cx - k, cy - k, cx, cy - radius);
        path.Close();
    }

    public static void BuildRoundedSquarePath(global::Android.Graphics.Path path, float cx, float cy, float halfSize, float cornerRadius)
    {
        path.Reset();
        path.AddRoundRect(
            cx - halfSize,
            cy - halfSize,
            cx + halfSize,
            cy + halfSize,
            cornerRadius,
            cornerRadius,
            global::Android.Graphics.Path.Direction.Cw!);
    }
}
