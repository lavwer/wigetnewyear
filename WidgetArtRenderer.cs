using Android.Graphics;

namespace NewYearCountdownM3;

internal static class WidgetArtRenderer
{
    public static Bitmap CreateWavyProgressBitmap(
        float progress,
        Color waveColor,
        Color trackColor,
        Color dotColor,
        int width = 560,
        int height = 52)
    {
        float clamped = Math.Clamp(progress, 0f, 1f);
        var bitmap = Bitmap.CreateBitmap(width, height, Bitmap.Config.Argb8888!)!;
        using var canvas = new Canvas(bitmap);
        canvas.DrawColor(Color.Transparent);

        float pad = 16f;
        float startX = pad;
        float endX = width - pad;
        float cy = height * 0.5f;
        float activeEndX = startX + (endX - startX) * clamped;

        using var trackPaint = new Paint(PaintFlags.AntiAlias)
        {
            Color = trackColor,
            StrokeWidth = 9f,
            StrokeCap = Paint.Cap.Round
        };
        trackPaint.SetStyle(Paint.Style.Stroke);

        if (activeEndX + 12f < endX)
        {
            canvas.DrawLine(activeEndX + 12f, cy, endX, cy, trackPaint);
        }

        using var wavePaint = new Paint(PaintFlags.AntiAlias)
        {
            Color = waveColor,
            StrokeWidth = 10f,
            StrokeCap = Paint.Cap.Round,
            StrokeJoin = Paint.Join.Round
        };
        wavePaint.SetStyle(Paint.Style.Stroke);

        float amp = Math.Min(height * 0.25f, 11f);
        float wavelength = 68f;
        using var path = new global::Android.Graphics.Path();
        bool first = true;
        for (float x = startX; x <= activeEndX; x += 4f)
        {
            float y = cy + (float)Math.Sin(((x - startX) / wavelength) * Math.PI * 2.0) * amp;
            if (first)
            {
                path.MoveTo(x, y);
                first = false;
            }
            else
            {
                path.LineTo(x, y);
            }
        }
        float endY = cy + (float)Math.Sin(((activeEndX - startX) / wavelength) * Math.PI * 2.0) * amp;
        if (first) path.MoveTo(startX, cy);
        path.LineTo(activeEndX, endY);
        canvas.DrawPath(path, wavePaint);

        using var dotPaint = new Paint(PaintFlags.AntiAlias) { Color = dotColor };
        dotPaint.SetStyle(Paint.Style.Fill);
        canvas.DrawCircle(activeEndX, endY, 7.5f, dotPaint);

        return bitmap;
    }

    public static Bitmap CreateCookieBadgeBitmap(
        Color fillColor,
        Color? ringColor = null,
        int size = 180,
        int lobes = 12)
    {
        var bitmap = Bitmap.CreateBitmap(size, size, Bitmap.Config.Argb8888!)!;
        using var canvas = new Canvas(bitmap);
        canvas.DrawColor(Color.Transparent);

        float cx = size * 0.5f;
        float cy = size * 0.5f;
        float outerR = size * 0.46f;
        float innerR = outerR * 0.84f;

        using var path = new global::Android.Graphics.Path();
        ExpressiveShapeMath.BuildCookiePath(path, cx, cy, outerR, innerR, lobes, 96);

        using var fillPaint = new Paint(PaintFlags.AntiAlias) { Color = fillColor };
        fillPaint.SetStyle(Paint.Style.Fill);
        canvas.DrawPath(path, fillPaint);

        if (ringColor.HasValue)
        {
            using var ringPaint = new Paint(PaintFlags.AntiAlias)
            {
                Color = ringColor.Value,
                StrokeWidth = 3.5f
            };
            ringPaint.SetStyle(Paint.Style.Stroke);
            canvas.DrawPath(path, ringPaint);
        }

        return bitmap;
    }

    public static Bitmap CreateStaticDecorBitmap(
        Color accentColor,
        Color primaryColor,
        Color snowColor,
        int width = 420,
        int height = 200)
    {
        var bitmap = Bitmap.CreateBitmap(width, height, Bitmap.Config.Argb8888!)!;
        using var canvas = new Canvas(bitmap);
        canvas.DrawColor(Color.Transparent);

        using var paint = new Paint(PaintFlags.AntiAlias);
        paint.SetStyle(Paint.Style.Fill);

        // Soft sparkles
        using var sparkle = new global::Android.Graphics.Path();
        DrawSparkle(canvas, sparkle, paint, width * 0.86f, height * 0.24f, 11f, primaryColor, 115);
        DrawSparkle(canvas, sparkle, paint, width * 0.14f, height * 0.78f, 9f, accentColor, 100);
        DrawSparkle(canvas, sparkle, paint, width * 0.76f, height * 0.80f, 7f, snowColor, 95);

        // Small tilted diamond accent
        using var diamond = new global::Android.Graphics.Path();
        ExpressiveShapeMath.BuildRoundedSquarePath(diamond, 0, 0, 12f, 4.5f);
        canvas.Save();
        canvas.Translate(width * 0.92f, height * 0.62f);
        canvas.Rotate(20f);
        paint.Color = accentColor;
        paint.Alpha = 60;
        canvas.DrawPath(diamond, paint);
        canvas.Restore();

        // Static gentle snow dots (zero animation, zero battery drain)
        paint.Color = snowColor;
        (float x, float y, float r, int a)[] dots =
        [
            (0.08f, 0.16f, 4.0f, 85),
            (0.24f, 0.12f, 2.8f, 70),
            (0.46f, 0.09f, 3.2f, 65),
            (0.68f, 0.14f, 3.8f, 80),
            (0.95f, 0.18f, 3.0f, 70),
            (0.05f, 0.56f, 3.2f, 65),
            (0.32f, 0.88f, 2.8f, 60),
            (0.58f, 0.86f, 3.4f, 70),
            (0.84f, 0.88f, 3.0f, 65)
        ];
        foreach (var dot in dots)
        {
            paint.Alpha = dot.a;
            canvas.DrawCircle(dot.x * width, dot.y * height, dot.r, paint);
        }

        return bitmap;
    }

    private static void DrawSparkle(
        Canvas canvas,
        global::Android.Graphics.Path path,
        Paint paint,
        float cx,
        float cy,
        float r,
        Color color,
        int alpha)
    {
        ExpressiveShapeMath.BuildSparklePath(path, cx, cy, r);
        paint.Color = color;
        paint.Alpha = alpha;
        canvas.DrawPath(path, paint);
    }
}
