using Android.Content;
using Android.Graphics;
using Android.OS;
using Android.Runtime;
using Android.Util;
using Android.Views;

namespace NewYearCountdownM3;

[Register("com.cozywinter.newyearcountdown.WavyProgressView")]
public sealed class WavyProgressView : View
{
    private readonly global::Android.Graphics.Path _wavePath = new();
    private readonly Paint _wavePaint = new(PaintFlags.AntiAlias);
    private readonly Paint _trackPaint = new(PaintFlags.AntiAlias);
    private readonly Paint _dotPaint = new(PaintFlags.AntiAlias);

    private float _progress = 0.5f;
    private Color _waveColor = Color.Rgb(0xF2, 0xB8, 0xC6);
    private Color _trackColor = Color.Rgb(0x42, 0x24, 0x2D);
    private float _density = 1f;
    private bool _running;
    private bool _frameScheduled;
    private Action? _frameTick;

    public WavyProgressView(Context context) : base(context) => Init(context);
    public WavyProgressView(Context context, IAttributeSet? attrs) : base(context, attrs) => Init(context);
    public WavyProgressView(Context context, IAttributeSet? attrs, int defStyleAttr) : base(context, attrs, defStyleAttr) => Init(context, attrs);
    private WavyProgressView(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer) => InitPaints();

    private void Init(Context context)
    {
        _density = context.Resources?.DisplayMetrics?.Density ?? 1f;
        InitPaints();
    }

    private void Init(Context context, IAttributeSet? attrs)
    {
        _density = context.Resources?.DisplayMetrics?.Density ?? 1f;
        InitPaints();
    }

    private void InitPaints()
    {
        _wavePaint.SetStyle(Paint.Style.Stroke);
        _wavePaint.StrokeWidth = 6.0f * _density;
        _wavePaint.StrokeCap = Paint.Cap.Round;
        _wavePaint.StrokeJoin = Paint.Join.Round;

        _trackPaint.SetStyle(Paint.Style.Stroke);
        _trackPaint.StrokeWidth = 4.5f * _density;
        _trackPaint.StrokeCap = Paint.Cap.Round;

        _dotPaint.SetStyle(Paint.Style.Fill);
        _frameTick = OnFrameTick;
    }

    public void SetProgress(float value)
    {
        _progress = Math.Clamp(value, 0f, 1f);
        Invalidate();
    }

    public void SetColors(Color waveColor, Color trackColor)
    {
        _waveColor = waveColor;
        _trackColor = trackColor;
        Invalidate();
    }

    public void StartAnimation()
    {
        _running = true;
        _frameScheduled = false;
        ScheduleNextFrame();
    }

    public void StopAnimation()
    {
        _running = false;
        _frameScheduled = false;
        if (_frameTick != null) RemoveCallbacks(_frameTick);
    }

    private void ScheduleNextFrame()
    {
        if (!_running || _frameScheduled || !IsAttachedToWindow) return;
        _frameScheduled = true;
        PostInvalidateOnAnimation();
        if (_frameTick != null)
        {
            PostDelayed(_frameTick, 20);
        }
    }

    private void OnFrameTick()
    {
        _frameScheduled = false;
        if (!_running || !IsAttachedToWindow) return;
        Invalidate();
    }

    protected override void OnAttachedToWindow()
    {
        base.OnAttachedToWindow();
        StartAnimation();
    }

    protected override void OnDetachedFromWindow()
    {
        StopAnimation();
        base.OnDetachedFromWindow();
    }

    public override void OnWindowFocusChanged(bool hasWindowFocus)
    {
        base.OnWindowFocusChanged(hasWindowFocus);
        if (hasWindowFocus) StartAnimation();
    }

    protected override void OnDraw(Canvas canvas)
    {
        base.OnDraw(canvas);
        float w = Width;
        float h = Height;
        if (w <= 0 || h <= 0) return;

        float pad = 8f * _density;
        float startX = pad;
        float endX = Math.Max(startX + 1f, w - pad);
        float cy = h * 0.5f;
        float activeEndX = startX + (endX - startX) * _progress;

        // Remaining flat track
        _trackPaint.Color = _trackColor;
        if (activeEndX + 8f * _density < endX)
        {
            canvas.DrawLine(activeEndX + 8f * _density, cy, endX, cy, _trackPaint);
        }

        // Bold animated sinusoidal Expressive progress wave
        float amp = Math.Min(h * 0.30f, 7.2f * _density);
        float wavelength = 32f * _density;
        float phase = (SystemClock.UptimeMillis() * 0.001f) * 4.2f;

        _wavePath.Reset();
        float step = 2.5f * _density;
        bool first = true;
        for (float x = startX; x <= activeEndX; x += step)
        {
            float y = cy + (float)Math.Sin(((x - startX) / wavelength) * Math.PI * 2.0 - phase) * amp;
            if (first)
            {
                _wavePath.MoveTo(x, y);
                first = false;
            }
            else
            {
                _wavePath.LineTo(x, y);
            }
        }

        float endY = cy + (float)Math.Sin(((activeEndX - startX) / wavelength) * Math.PI * 2.0 - phase) * amp;
        if (first)
        {
            _wavePath.MoveTo(startX, cy);
        }
        _wavePath.LineTo(activeEndX, endY);

        _wavePaint.Color = _waveColor;
        canvas.DrawPath(_wavePath, _wavePaint);

        _dotPaint.Color = _waveColor;
        canvas.DrawCircle(activeEndX, endY, 4.5f * _density, _dotPaint);

        if (_running)
        {
            _frameScheduled = false;
            ScheduleNextFrame();
        }
    }
}
