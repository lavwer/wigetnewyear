using Android.Content;
using Android.Graphics;
using Android.OS;
using Android.Runtime;
using Android.Util;
using Android.Views;

namespace NewYearCountdownM3;

[Register("com.cozywinter.newyearcountdown.ExpressiveToggleView")]
public sealed class ExpressiveToggleView : View
{
    public event EventHandler<bool>? CheckedChanged;

    private readonly Paint _trackPaint = new(PaintFlags.AntiAlias);
    private readonly Paint _strokePaint = new(PaintFlags.AntiAlias);
    private readonly Paint _thumbPaint = new(PaintFlags.AntiAlias);
    private float _density = 1f;
    private float _animPos = 1f;
    private bool _isChecked = true;
    private long _lastAnimMs;

    private Color _onTrack = Color.Rgb(0xE0, 0x4A, 0x62);
    private Color _offTrack = Color.Rgb(0x36, 0x1F, 0x26);
    private Color _offStroke = Color.Rgb(0xD1, 0xAE, 0xB6);
    private Color _thumbOn = Color.White;
    private Color _thumbOff = Color.Rgb(0xD1, 0xAE, 0xB6);

    public bool IsChecked
    {
        get => _isChecked;
        set
        {
            if (_isChecked == value) return;
            _isChecked = value;
            _lastAnimMs = 0;
            PostInvalidateOnAnimation();
        }
    }

    public ExpressiveToggleView(Context context) : base(context) => Init(context);
    public ExpressiveToggleView(Context context, IAttributeSet? attrs) : base(context, attrs) => Init(context);
    public ExpressiveToggleView(Context context, IAttributeSet? attrs, int defStyleAttr) : base(context, attrs, defStyleAttr) => Init(context);
    private ExpressiveToggleView(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer) => InitPaints();

    private void Init(Context context)
    {
        _density = context.Resources?.DisplayMetrics?.Density ?? 1f;
        Clickable = true;
        Focusable = true;
        InitPaints();
    }

    private void InitPaints()
    {
        _trackPaint.SetStyle(Paint.Style.Fill);
        _strokePaint.SetStyle(Paint.Style.Stroke);
        _strokePaint.StrokeWidth = 2f * _density;
        _thumbPaint.SetStyle(Paint.Style.Fill);
    }

    public void SetCheckedImmediate(bool isChecked)
    {
        _isChecked = isChecked;
        _animPos = isChecked ? 1f : 0f;
        Invalidate();
    }

    public void ApplyColors(Color onTrack, Color offTrack, Color offStroke, Color thumbOn, Color thumbOff)
    {
        _onTrack = onTrack;
        _offTrack = offTrack;
        _offStroke = offStroke;
        _thumbOn = thumbOn;
        _thumbOff = thumbOff;
        Invalidate();
    }

    public override bool PerformClick()
    {
        base.PerformClick();
        _isChecked = !_isChecked;
        _lastAnimMs = 0;
        CheckedChanged?.Invoke(this, _isChecked);
        Animate()?.ScaleX(0.92f)?.ScaleY(0.92f)?.SetDuration(70)?.WithEndAction(new Java.Lang.Runnable(() =>
        {
            Animate()?.ScaleX(1f)?.ScaleY(1f)?.SetDuration(120)?.Start();
        }))?.Start();
        PostInvalidateOnAnimation();
        return true;
    }

    protected override void OnDraw(Canvas canvas)
    {
        base.OnDraw(canvas);
        float w = Width;
        float h = Height;
        if (w <= 0 || h <= 0) return;

        long now = SystemClock.UptimeMillis();
        float dt = _lastAnimMs == 0 ? 0.016f : Math.Clamp((now - _lastAnimMs) / 1000f, 0.004f, 0.05f);
        _lastAnimMs = now;

        float target = _isChecked ? 1f : 0f;
        float diff = target - _animPos;
        if (Math.Abs(diff) > 0.008f)
        {
            float speed = Math.Clamp(dt * 14f, 0.12f, 0.45f);
            _animPos += diff * speed;
            PostInvalidateOnAnimation();
        }
        else
        {
            _animPos = target;
            _lastAnimMs = 0;
        }

        float pad = 2f * _density;
        float trackR = (h - pad * 2f) * 0.5f;

        _trackPaint.Color = _isChecked ? _onTrack : _offTrack;
        canvas.DrawRoundRect(pad, pad, w - pad, h - pad, trackR, trackR, _trackPaint);

        if (!_isChecked)
        {
            _strokePaint.Color = _offStroke;
            canvas.DrawRoundRect(pad, pad, w - pad, h - pad, trackR, trackR, _strokePaint);
        }

        float minThumbR = trackR * 0.56f;
        float maxThumbR = trackR * 0.78f;
        float thumbR = minThumbR + (maxThumbR - minThumbR) * _animPos;
        float leftCx = pad + trackR;
        float rightCx = w - pad - trackR;
        float cx = leftCx + (rightCx - leftCx) * _animPos;
        float cy = h * 0.5f;

        _thumbPaint.Color = _isChecked ? _thumbOn : _thumbOff;
        canvas.DrawCircle(cx, cy, thumbR, _thumbPaint);
    }
}
