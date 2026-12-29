using Android.Content;
using Android.Graphics;
using Android.OS;
using Android.Runtime;
using Android.Util;
using Android.Views;

namespace NewYearCountdownM3;

[Register("com.cozywinter.newyearcountdown.ExpressiveBackdropView")]
public sealed class ExpressiveBackdropView : View
{
    private const int ShapeCount = 10;
    private const int SnowCount = 40;

    private enum DecoKind { Cookie8, Cookie12, Diamond, Clover, Ring, Sparkle }

    private struct DecoShape
    {
        public DecoKind Kind;
        public float XFrac;
        public float YFrac;
        public float SizeDp;
        public float RotDeg;
        public float RotSpeed;
        public float DriftAmpDp;
        public float DriftSpeed;
        public float Phase;
        public int Alpha;
        public bool UseAccent;
    }

    private struct SnowParticle
    {
        public float X;
        public float Y;
        public float Radius;
        public float SpeedY;
        public float DriftAmp;
        public float DriftSpeed;
        public float Phase;
        public int Alpha;
    }

    private readonly DecoShape[] _shapes =
    [
        new() { Kind = DecoKind.Cookie12, XFrac = 0.08f, YFrac = 0.10f, SizeDp = 46f, RotDeg = 0f,   RotSpeed = 16f,  DriftAmpDp = 7f, DriftSpeed = 0.9f, Phase = 0.2f, Alpha = 112, UseAccent = false },
        new() { Kind = DecoKind.Diamond,  XFrac = 0.88f, YFrac = 0.09f, SizeDp = 32f, RotDeg = 22f,  RotSpeed = -22f, DriftAmpDp = 6f, DriftSpeed = 1.1f, Phase = 1.1f, Alpha = 128, UseAccent = true  },
        new() { Kind = DecoKind.Sparkle,  XFrac = 0.92f, YFrac = 0.23f, SizeDp = 18f, RotDeg = 0f,   RotSpeed = 28f,  DriftAmpDp = 4f, DriftSpeed = 1.4f, Phase = 0.6f, Alpha = 165, UseAccent = false },
        new() { Kind = DecoKind.Clover,   XFrac = 0.06f, YFrac = 0.34f, SizeDp = 30f, RotDeg = 14f,  RotSpeed = -16f, DriftAmpDp = 7f, DriftSpeed = 1.0f, Phase = 2.1f, Alpha = 108, UseAccent = true  },
        new() { Kind = DecoKind.Ring,     XFrac = 0.93f, YFrac = 0.42f, SizeDp = 26f, RotDeg = 0f,   RotSpeed = 0f,   DriftAmpDp = 6f, DriftSpeed = 0.8f, Phase = 1.7f, Alpha = 115, UseAccent = false },
        new() { Kind = DecoKind.Cookie8,  XFrac = 0.90f, YFrac = 0.60f, SizeDp = 38f, RotDeg = 10f,  RotSpeed = 18f,  DriftAmpDp = 7f, DriftSpeed = 0.9f, Phase = 2.8f, Alpha = 110, UseAccent = false },
        new() { Kind = DecoKind.Sparkle,  XFrac = 0.11f, YFrac = 0.57f, SizeDp = 16f, RotDeg = 0f,   RotSpeed = -30f, DriftAmpDp = 4f, DriftSpeed = 1.3f, Phase = 3.2f, Alpha = 160, UseAccent = true  },
        new() { Kind = DecoKind.Diamond,  XFrac = 0.09f, YFrac = 0.78f, SizeDp = 28f, RotDeg = -18f, RotSpeed = 20f,  DriftAmpDp = 6f, DriftSpeed = 1.0f, Phase = 0.9f, Alpha = 118, UseAccent = true  },
        new() { Kind = DecoKind.Clover,   XFrac = 0.89f, YFrac = 0.82f, SizeDp = 34f, RotDeg = 20f,  RotSpeed = -14f, DriftAmpDp = 8f, DriftSpeed = 0.8f, Phase = 1.9f, Alpha = 104, UseAccent = false },
        new() { Kind = DecoKind.Ring,     XFrac = 0.14f, YFrac = 0.21f, SizeDp = 20f, RotDeg = 0f,   RotSpeed = 0f,   DriftAmpDp = 5f, DriftSpeed = 1.2f, Phase = 2.4f, Alpha = 112, UseAccent = true  },
    ];

    private readonly global::Android.Graphics.Path[] _paths = new global::Android.Graphics.Path[ShapeCount];
    private readonly SnowParticle[] _snow = new SnowParticle[SnowCount];
    private readonly Paint _fillPaint = new(PaintFlags.AntiAlias);
    private readonly Paint _strokePaint = new(PaintFlags.AntiAlias);
    private readonly Paint _snowPaint = new(PaintFlags.AntiAlias);
    private readonly Random _rng = new();

    private Color _accentColor = Color.Rgb(0xE0, 0x4A, 0x62);
    private Color _primaryColor = Color.Rgb(0xF2, 0xB8, 0xC6);
    private Color _snowColor = Color.Argb(0xCC, 0xFF, 0xFF, 0xFF);
    private float _density = 1f;
    private int _width;
    private int _height;
    private long _lastMs;
    private bool _running;
    private bool _frameScheduled;
    private Action? _frameTick;

    public ExpressiveBackdropView(Context context) : base(context) => Init(context);
    public ExpressiveBackdropView(Context context, IAttributeSet? attrs) : base(context, attrs) => Init(context);
    public ExpressiveBackdropView(Context context, IAttributeSet? attrs, int defStyleAttr) : base(context, attrs, defStyleAttr) => Init(context);
    private ExpressiveBackdropView(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer) => InitPaths();

    private void Init(Context context)
    {
        _density = context.Resources?.DisplayMetrics?.Density ?? 1f;
        _fillPaint.SetStyle(Paint.Style.Fill);
        _strokePaint.SetStyle(Paint.Style.Stroke);
        _strokePaint.StrokeWidth = 2.6f * _density;
        _snowPaint.SetStyle(Paint.Style.Fill);
        InitPaths();
    }

    private void InitPaths()
    {
        for (int i = 0; i < ShapeCount; i++)
        {
            _paths[i] ??= new global::Android.Graphics.Path();
        }
        _frameTick = OnFrameTick;
    }

    internal void ApplyTheme(ExpressiveTheme theme)
    {
        _accentColor = theme.Accent;
        _primaryColor = theme.Primary;
        _snowColor = theme.SnowColor;
        Invalidate();
    }

    public void StartAnimation()
    {
        _running = true;
        _lastMs = 0;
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

    protected override void OnVisibilityChanged(View changedView, [GeneratedEnum] ViewStates visibility)
    {
        base.OnVisibilityChanged(changedView, visibility);
        if (visibility == ViewStates.Visible && _running)
        {
            ScheduleNextFrame();
        }
    }

    protected override void OnSizeChanged(int w, int h, int oldw, int oldh)
    {
        base.OnSizeChanged(w, h, oldw, oldh);
        _width = w;
        _height = h;
        if (w <= 0 || h <= 0) return;

        for (int i = 0; i < ShapeCount; i++)
        {
            float r = _shapes[i].SizeDp * _density;
            switch (_shapes[i].Kind)
            {
                case DecoKind.Cookie8:
                    ExpressiveShapeMath.BuildCookiePath(_paths[i], 0, 0, r, r * 0.78f, 8, 64);
                    break;
                case DecoKind.Cookie12:
                    ExpressiveShapeMath.BuildCookiePath(_paths[i], 0, 0, r, r * 0.80f, 12, 80);
                    break;
                case DecoKind.Diamond:
                    ExpressiveShapeMath.BuildRoundedSquarePath(_paths[i], 0, 0, r * 0.78f, r * 0.34f);
                    break;
                case DecoKind.Clover:
                    ExpressiveShapeMath.BuildCloverPath(_paths[i], 0, 0, r);
                    break;
                case DecoKind.Sparkle:
                    ExpressiveShapeMath.BuildSparklePath(_paths[i], 0, 0, r);
                    break;
                case DecoKind.Ring:
                    _paths[i].Reset();
                    _paths[i].AddCircle(0, 0, r * 0.82f, global::Android.Graphics.Path.Direction.Cw!);
                    break;
            }
        }

        for (int i = 0; i < SnowCount; i++)
        {
            ResetSnow(ref _snow[i], randomY: true);
        }

        if (_running) ScheduleNextFrame();
    }

    private void ResetSnow(ref SnowParticle s, bool randomY)
    {
        s.Radius = (1.6f + (float)_rng.NextDouble() * 2.8f) * _density;
        s.X = (float)_rng.NextDouble() * _width;
        s.Y = randomY ? (float)_rng.NextDouble() * _height : -s.Radius * 2f;
        s.SpeedY = (24f + (float)_rng.NextDouble() * 38f) * _density;
        s.DriftAmp = (8f + (float)_rng.NextDouble() * 16f) * _density;
        s.DriftSpeed = 0.8f + (float)_rng.NextDouble() * 1.3f;
        s.Phase = (float)(_rng.NextDouble() * Math.PI * 2.0);
        s.Alpha = 90 + _rng.Next(125);
    }

    protected override void OnDraw(Canvas canvas)
    {
        base.OnDraw(canvas);
        if (_width <= 0 || _height <= 0) return;

        long now = SystemClock.UptimeMillis();
        float dt = _lastMs == 0 ? 0.016f : Math.Clamp((now - _lastMs) / 1000f, 0.004f, 0.06f);
        _lastMs = now;
        float t = now * 0.001f;

        // 1. Floating Material 3 Expressive shapes
        for (int i = 0; i < ShapeCount; i++)
        {
            ref DecoShape s = ref _shapes[i];
            float cx = s.XFrac * _width;
            float cy = s.YFrac * _height + (float)Math.Sin(t * s.DriftSpeed + s.Phase) * (s.DriftAmpDp * _density);
            float rot = s.RotDeg + t * s.RotSpeed;

            Color c = s.UseAccent ? _accentColor : _primaryColor;

            canvas.Save();
            canvas.Translate(cx, cy);
            if (rot != 0f) canvas.Rotate(rot);

            if (s.Kind == DecoKind.Ring)
            {
                _strokePaint.Color = c;
                _strokePaint.Alpha = s.Alpha;
                canvas.DrawPath(_paths[i], _strokePaint);
            }
            else
            {
                _fillPaint.Color = c;
                _fillPaint.Alpha = s.Alpha;
                canvas.DrawPath(_paths[i], _fillPaint);
            }
            canvas.Restore();
        }

        // 2. Soft falling snow particles
        _snowPaint.Color = _snowColor;
        for (int i = 0; i < SnowCount; i++)
        {
            ref SnowParticle f = ref _snow[i];
            if (_running)
            {
                f.Y += f.SpeedY * dt;
                if (f.Y - f.Radius > _height)
                {
                    ResetSnow(ref f, randomY: false);
                }
            }
            float x = f.X + (float)Math.Sin(t * f.DriftSpeed + f.Phase) * f.DriftAmp;
            _snowPaint.Alpha = f.Alpha;
            canvas.DrawCircle(x, f.Y, f.Radius, _snowPaint);
        }

        if (_running)
        {
            _frameScheduled = false;
            ScheduleNextFrame();
        }
    }
}
