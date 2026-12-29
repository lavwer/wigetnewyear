using Android.Content;
using Android.Graphics;
using Android.OS;
using Android.Runtime;
using Android.Util;
using Android.Views;

namespace NewYearCountdownM3;

public enum ExpressiveShapeMode
{
    Cookie12,
    Cookie10,
    Diamond,
    Circle
}

[Register("com.cozywinter.newyearcountdown.ExpressiveShapeView")]
public sealed class ExpressiveShapeView : View
{
    private readonly global::Android.Graphics.Path _path = new();
    private readonly Paint _paint = new(PaintFlags.AntiAlias);
    private ExpressiveShapeMode _mode = ExpressiveShapeMode.Cookie12;
    private Color _fillColor = Color.Rgb(0xE0, 0x4A, 0x62);
    private float _rotationSpeedDeg;
    private float _staticRotationDeg;
    private bool _running;
    private bool _frameScheduled;
    private Action? _frameTick;
    private int _width;
    private int _height;

    public ExpressiveShapeView(Context context) : base(context) => Init();
    public ExpressiveShapeView(Context context, IAttributeSet? attrs) : base(context, attrs) => Init();
    public ExpressiveShapeView(Context context, IAttributeSet? attrs, int defStyleAttr) : base(context, attrs, defStyleAttr) => Init();
    private ExpressiveShapeView(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer) => Init();

    private void Init()
    {
        _paint.SetStyle(Paint.Style.Fill);
        _frameTick = OnFrameTick;
    }

    public void Configure(ExpressiveShapeMode mode, Color fillColor, float rotationSpeedDeg = 0f, float staticRotationDeg = 0f)
    {
        _mode = mode;
        _fillColor = fillColor;
        _rotationSpeedDeg = rotationSpeedDeg;
        _staticRotationDeg = staticRotationDeg;
        RebuildPath();
        Invalidate();
        if (_rotationSpeedDeg != 0f)
        {
            _running = true;
            _frameScheduled = false;
            ScheduleNextFrame();
        }
    }

    public void SetFillColor(Color fillColor)
    {
        _fillColor = fillColor;
        Invalidate();
    }

    public void StartRotation()
    {
        _running = true;
        if (_rotationSpeedDeg != 0f)
        {
            _frameScheduled = false;
            ScheduleNextFrame();
        }
    }

    public void StopRotation()
    {
        _running = false;
        _frameScheduled = false;
        if (_frameTick != null) RemoveCallbacks(_frameTick);
    }

    private void ScheduleNextFrame()
    {
        if (!_running || _rotationSpeedDeg == 0f || _frameScheduled || !IsAttachedToWindow) return;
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
        if (!_running || _rotationSpeedDeg == 0f || !IsAttachedToWindow) return;
        Invalidate();
    }

    protected override void OnAttachedToWindow()
    {
        base.OnAttachedToWindow();
        if (_rotationSpeedDeg != 0f) StartRotation();
    }

    protected override void OnDetachedFromWindow()
    {
        StopRotation();
        base.OnDetachedFromWindow();
    }

    public override void OnWindowFocusChanged(bool hasWindowFocus)
    {
        base.OnWindowFocusChanged(hasWindowFocus);
        if (hasWindowFocus && _rotationSpeedDeg != 0f) StartRotation();
    }

    protected override void OnSizeChanged(int w, int h, int oldw, int oldh)
    {
        base.OnSizeChanged(w, h, oldw, oldh);
        _width = w;
        _height = h;
        RebuildPath();
        if (_running && _rotationSpeedDeg != 0f) ScheduleNextFrame();
    }

    private void RebuildPath()
    {
        if (_width <= 0 || _height <= 0) return;
        float r = Math.Min(_width, _height) * 0.48f;
        switch (_mode)
        {
            case ExpressiveShapeMode.Cookie12:
                ExpressiveShapeMath.BuildCookiePath(_path, 0, 0, r, r * 0.84f, 12, 96);
                break;
            case ExpressiveShapeMode.Cookie10:
                ExpressiveShapeMath.BuildCookiePath(_path, 0, 0, r, r * 0.82f, 10, 80);
                break;
            case ExpressiveShapeMode.Diamond:
                ExpressiveShapeMath.BuildRoundedSquarePath(_path, 0, 0, r * 0.72f, r * 0.28f);
                break;
            case ExpressiveShapeMode.Circle:
                _path.Reset();
                _path.AddCircle(0, 0, r * 0.88f, global::Android.Graphics.Path.Direction.Cw!);
                break;
        }
    }

    protected override void OnDraw(Canvas canvas)
    {
        base.OnDraw(canvas);
        if (_width <= 0 || _height <= 0) return;

        float angle = _staticRotationDeg;
        if (_rotationSpeedDeg != 0f)
        {
            angle += (SystemClock.UptimeMillis() * 0.001f) * _rotationSpeedDeg;
        }

        _paint.Color = _fillColor;
        canvas.Save();
        canvas.Translate(_width * 0.5f, _height * 0.5f);
        if (angle != 0f) canvas.Rotate(angle);
        canvas.DrawPath(_path, _paint);
        canvas.Restore();

        if (_running && _rotationSpeedDeg != 0f)
        {
            _frameScheduled = false;
            ScheduleNextFrame();
        }
    }
}
