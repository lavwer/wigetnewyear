using Android.App;
using Android.Appwidget;
using Android.Content;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.OS;
using Android.Views;
using Android.Widget;

namespace NewYearCountdownM3;

[Activity(
    Label = "@string/app_name",
    MainLauncher = true,
    Exported = true,
    Theme = "@style/AppTheme")]
public class MainActivity : Activity
{
    private Handler? _handler;
    private Action? _tickRunnable;
    private float _density = 1f;

    private FrameLayout? _rootContainer;
    private ExpressiveBackdropView? _backdropView;
    private ExpressiveShapeView? _heroCookie;
    private WavyProgressView? _wavyProgress;

    private LinearLayout? _pillYear;
    private ImageView? _imgYearIcon;
    private TextView? _txtYearPill;
    private LinearLayout? _btnToneMenu;
    private ExpressiveShapeView? _toneMenuDot;
    private TextView? _txtToneBtn;

    private ImageView? _imgHeroIcon;
    private TextView? _txtHeroDays;
    private TextView? _txtHeroLabel;
    private TextView? _txtPillDays;
    private TextView? _txtPillHours;
    private TextView? _txtPillMinutes;
    private TextView? _txtPillSeconds;
    private TextView? _txtPillDaysLbl;
    private TextView? _txtPillHoursLbl;
    private TextView? _txtPillMinutesLbl;
    private TextView? _txtPillSecondsLbl;

    private LinearLayout? _cardProgress;
    private TextView? _txtProgressTitle;
    private TextView? _txtProgressPercent;

    private LinearLayout? _tileAddCookie;
    private ExpressiveShapeView? _badgeCookie;
    private ImageView? _iconCookie;
    private TextView? _txtTileCookie;
    private TextView? _txtTileCookieSub;

    private LinearLayout? _tileAddWide;
    private ExpressiveShapeView? _badgeWide;
    private ImageView? _iconWide;
    private TextView? _txtTileWide;
    private TextView? _txtTileWideSub;

    private LinearLayout? _tileAddStrip;
    private ExpressiveShapeView? _badgeStrip;
    private ImageView? _iconStrip;
    private TextView? _txtTileStrip;
    private TextView? _txtTileStripSub;

    private LinearLayout? _tileAddMini;
    private ExpressiveShapeView? _badgeMini;
    private ImageView? _iconMini;
    private TextView? _txtTileMini;
    private TextView? _txtTileMiniSub;

    private LinearLayout? _cardToggles;
    private ExpressiveShapeView? _badgeSnowToggle;
    private ImageView? _iconSnowToggle;
    private TextView? _txtSnowToggle;
    private ExpressiveToggleView? _toggleWidgetSnow;

    private ExpressiveShapeView? _badgePhraseToggle;
    private ImageView? _iconPhraseToggle;
    private TextView? _txtPhraseToggle;
    private ExpressiveToggleView? _togglePhrase;

    private LinearLayout? _cardTip;
    private ExpressiveShapeView? _badgeTip;
    private ImageView? _iconTip;
    private TextView? _txtTipTitle;
    private TextView? _txtTipBody;

    private readonly ExpressiveShapeView?[] _toneRings = new ExpressiveShapeView?[ThemeHelper.ToneCount];
    private readonly ExpressiveShapeView?[] _toneDots = new ExpressiveShapeView?[ThemeHelper.ToneCount];

    private FrameLayout? _toneMenuOverlay;
    private LinearLayout? _toneMenuCard;
    private readonly LinearLayout?[] _menuRows = new LinearLayout?[ThemeHelper.ToneCount];
    private readonly ExpressiveShapeView?[] _menuDots = new ExpressiveShapeView?[ThemeHelper.ToneCount];
    private readonly TextView?[] _menuTexts = new TextView?[ThemeHelper.ToneCount];
    private readonly ImageView?[] _menuChecks = new ImageView?[ThemeHelper.ToneCount];
    private TextView? _btnModeLight;
    private TextView? _btnModeDark;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        SetContentView(Resource.Layout.activity_main);
        _density = Resources?.DisplayMetrics?.Density ?? 1f;

        BindViews();
        WireEvents();

        _toggleWidgetSnow?.SetCheckedImmediate(ThemeHelper.GetWidgetSnow(this));
        _togglePhrase?.SetCheckedImmediate(ThemeHelper.GetShowPhrase(this));

        ApplyFullTheme();
        UpdateCountdownUi();
        WidgetUpdater.UpdateAllWidgets(this);

        _handler = new Handler(Looper.MainLooper!);
        _tickRunnable = () =>
        {
            UpdateCountdownUi();
            _handler?.PostDelayed(_tickRunnable!, 1000);
        };
    }

    private void BindViews()
    {
        _rootContainer = FindViewById<FrameLayout>(Resource.Id.rootContainer);
        _backdropView = FindViewById<ExpressiveBackdropView>(Resource.Id.backdropView);
        _heroCookie = FindViewById<ExpressiveShapeView>(Resource.Id.heroCookie);
        _wavyProgress = FindViewById<WavyProgressView>(Resource.Id.wavyProgress);

        _pillYear = FindViewById<LinearLayout>(Resource.Id.pillYear);
        _imgYearIcon = FindViewById<ImageView>(Resource.Id.imgYearIcon);
        _txtYearPill = FindViewById<TextView>(Resource.Id.txtYearPill);
        _btnToneMenu = FindViewById<LinearLayout>(Resource.Id.btnToneMenu);
        _toneMenuDot = FindViewById<ExpressiveShapeView>(Resource.Id.toneMenuDot);
        _txtToneBtn = FindViewById<TextView>(Resource.Id.txtToneBtn);

        _imgHeroIcon = FindViewById<ImageView>(Resource.Id.imgHeroIcon);
        _txtHeroDays = FindViewById<TextView>(Resource.Id.txtHeroDays);
        _txtHeroLabel = FindViewById<TextView>(Resource.Id.txtHeroLabel);
        _txtPillDays = FindViewById<TextView>(Resource.Id.txtPillDays);
        _txtPillHours = FindViewById<TextView>(Resource.Id.txtPillHours);
        _txtPillMinutes = FindViewById<TextView>(Resource.Id.txtPillMinutes);
        _txtPillSeconds = FindViewById<TextView>(Resource.Id.txtPillSeconds);
        _txtPillDaysLbl = FindViewById<TextView>(Resource.Id.txtPillDaysLbl);
        _txtPillHoursLbl = FindViewById<TextView>(Resource.Id.txtPillHoursLbl);
        _txtPillMinutesLbl = FindViewById<TextView>(Resource.Id.txtPillMinutesLbl);
        _txtPillSecondsLbl = FindViewById<TextView>(Resource.Id.txtPillSecondsLbl);

        _cardProgress = FindViewById<LinearLayout>(Resource.Id.cardProgress);
        _txtProgressTitle = FindViewById<TextView>(Resource.Id.txtProgressTitle);
        _txtProgressPercent = FindViewById<TextView>(Resource.Id.txtProgressPercent);

        _tileAddCookie = FindViewById<LinearLayout>(Resource.Id.tileAddCookie);
        _badgeCookie = FindViewById<ExpressiveShapeView>(Resource.Id.badgeCookie);
        _iconCookie = FindViewById<ImageView>(Resource.Id.iconCookie);
        _txtTileCookie = FindViewById<TextView>(Resource.Id.txtTileCookie);
        _txtTileCookieSub = FindViewById<TextView>(Resource.Id.txtTileCookieSub);

        _tileAddWide = FindViewById<LinearLayout>(Resource.Id.tileAddWide);
        _badgeWide = FindViewById<ExpressiveShapeView>(Resource.Id.badgeWide);
        _iconWide = FindViewById<ImageView>(Resource.Id.iconWide);
        _txtTileWide = FindViewById<TextView>(Resource.Id.txtTileWide);
        _txtTileWideSub = FindViewById<TextView>(Resource.Id.txtTileWideSub);

        _tileAddStrip = FindViewById<LinearLayout>(Resource.Id.tileAddStrip);
        _badgeStrip = FindViewById<ExpressiveShapeView>(Resource.Id.badgeStrip);
        _iconStrip = FindViewById<ImageView>(Resource.Id.iconStrip);
        _txtTileStrip = FindViewById<TextView>(Resource.Id.txtTileStrip);
        _txtTileStripSub = FindViewById<TextView>(Resource.Id.txtTileStripSub);

        _tileAddMini = FindViewById<LinearLayout>(Resource.Id.tileAddMini);
        _badgeMini = FindViewById<ExpressiveShapeView>(Resource.Id.badgeMini);
        _iconMini = FindViewById<ImageView>(Resource.Id.iconMini);
        _txtTileMini = FindViewById<TextView>(Resource.Id.txtTileMini);
        _txtTileMiniSub = FindViewById<TextView>(Resource.Id.txtTileMiniSub);

        _cardToggles = FindViewById<LinearLayout>(Resource.Id.cardToggles);
        _badgeSnowToggle = FindViewById<ExpressiveShapeView>(Resource.Id.badgeSnowToggle);
        _iconSnowToggle = FindViewById<ImageView>(Resource.Id.iconSnowToggle);
        _txtSnowToggle = FindViewById<TextView>(Resource.Id.txtSnowToggle);
        _toggleWidgetSnow = FindViewById<ExpressiveToggleView>(Resource.Id.toggleWidgetSnow);

        _badgePhraseToggle = FindViewById<ExpressiveShapeView>(Resource.Id.badgePhraseToggle);
        _iconPhraseToggle = FindViewById<ImageView>(Resource.Id.iconPhraseToggle);
        _txtPhraseToggle = FindViewById<TextView>(Resource.Id.txtPhraseToggle);
        _togglePhrase = FindViewById<ExpressiveToggleView>(Resource.Id.togglePhrase);

        _cardTip = FindViewById<LinearLayout>(Resource.Id.cardTip);
        _badgeTip = FindViewById<ExpressiveShapeView>(Resource.Id.badgeTip);
        _iconTip = FindViewById<ImageView>(Resource.Id.iconTip);
        _txtTipTitle = FindViewById<TextView>(Resource.Id.txtTipTitle);
        _txtTipBody = FindViewById<TextView>(Resource.Id.txtTipBody);

        _toneRings[0] = FindViewById<ExpressiveShapeView>(Resource.Id.toneRing0);
        _toneRings[1] = FindViewById<ExpressiveShapeView>(Resource.Id.toneRing1);
        _toneRings[2] = FindViewById<ExpressiveShapeView>(Resource.Id.toneRing2);
        _toneRings[3] = FindViewById<ExpressiveShapeView>(Resource.Id.toneRing3);
        _toneRings[4] = FindViewById<ExpressiveShapeView>(Resource.Id.toneRing4);

        _toneDots[0] = FindViewById<ExpressiveShapeView>(Resource.Id.toneDot0);
        _toneDots[1] = FindViewById<ExpressiveShapeView>(Resource.Id.toneDot1);
        _toneDots[2] = FindViewById<ExpressiveShapeView>(Resource.Id.toneDot2);
        _toneDots[3] = FindViewById<ExpressiveShapeView>(Resource.Id.toneDot3);
        _toneDots[4] = FindViewById<ExpressiveShapeView>(Resource.Id.toneDot4);

        _toneMenuOverlay = FindViewById<FrameLayout>(Resource.Id.toneMenuOverlay);
        _toneMenuCard = FindViewById<LinearLayout>(Resource.Id.toneMenuCard);

        _menuRows[0] = FindViewById<LinearLayout>(Resource.Id.menuTone0);
        _menuRows[1] = FindViewById<LinearLayout>(Resource.Id.menuTone1);
        _menuRows[2] = FindViewById<LinearLayout>(Resource.Id.menuTone2);
        _menuRows[3] = FindViewById<LinearLayout>(Resource.Id.menuTone3);
        _menuRows[4] = FindViewById<LinearLayout>(Resource.Id.menuTone4);

        _menuDots[0] = FindViewById<ExpressiveShapeView>(Resource.Id.menuDot0);
        _menuDots[1] = FindViewById<ExpressiveShapeView>(Resource.Id.menuDot1);
        _menuDots[2] = FindViewById<ExpressiveShapeView>(Resource.Id.menuDot2);
        _menuDots[3] = FindViewById<ExpressiveShapeView>(Resource.Id.menuDot3);
        _menuDots[4] = FindViewById<ExpressiveShapeView>(Resource.Id.menuDot4);

        _menuTexts[0] = FindViewById<TextView>(Resource.Id.menuText0);
        _menuTexts[1] = FindViewById<TextView>(Resource.Id.menuText1);
        _menuTexts[2] = FindViewById<TextView>(Resource.Id.menuText2);
        _menuTexts[3] = FindViewById<TextView>(Resource.Id.menuText3);
        _menuTexts[4] = FindViewById<TextView>(Resource.Id.menuText4);

        _menuChecks[0] = FindViewById<ImageView>(Resource.Id.menuCheck0);
        _menuChecks[1] = FindViewById<ImageView>(Resource.Id.menuCheck1);
        _menuChecks[2] = FindViewById<ImageView>(Resource.Id.menuCheck2);
        _menuChecks[3] = FindViewById<ImageView>(Resource.Id.menuCheck3);
        _menuChecks[4] = FindViewById<ImageView>(Resource.Id.menuCheck4);

        _btnModeLight = FindViewById<TextView>(Resource.Id.btnModeLight);
        _btnModeDark = FindViewById<TextView>(Resource.Id.btnModeDark);
    }

    private void WireEvents()
    {
        if (_btnToneMenu != null)
        {
            _btnToneMenu.Click += (_, _) =>
            {
                if (_toneMenuOverlay != null)
                {
                    _toneMenuOverlay.Visibility = _toneMenuOverlay.Visibility == ViewStates.Visible
                        ? ViewStates.Gone
                        : ViewStates.Visible;
                }
            };
        }

        if (_toneMenuOverlay != null)
        {
            _toneMenuOverlay.Click += (_, _) => _toneMenuOverlay.Visibility = ViewStates.Gone;
        }

        int[] slotIds = [Resource.Id.toneSlot0, Resource.Id.toneSlot1, Resource.Id.toneSlot2, Resource.Id.toneSlot3, Resource.Id.toneSlot4];
        for (int i = 0; i < ThemeHelper.ToneCount; i++)
        {
            int idx = i;
            var slot = FindViewById<FrameLayout>(slotIds[i]);
            if (slot != null)
            {
                slot.Click += (_, _) => { BounceView(slot); SelectTone(idx, closeMenu: false); };
            }
            if (_menuRows[i] != null)
            {
                _menuRows[i]!.Click += (_, _) => SelectTone(idx, closeMenu: true);
            }
        }

        if (_btnModeLight != null) _btnModeLight.Click += (_, _) => { BounceView(_btnModeLight); SelectDarkMode(false); };
        if (_btnModeDark != null) _btnModeDark.Click += (_, _) => { BounceView(_btnModeDark); SelectDarkMode(true); };

        if (_tileAddCookie != null)
        {
            _tileAddCookie.Click += (_, _) => { BounceView(_tileAddCookie); PinWidget(typeof(NewYearWidgetCookieProvider), "Звёздочка 2×2"); };
        }
        if (_tileAddWide != null)
        {
            _tileAddWide.Click += (_, _) => { BounceView(_tileAddWide); PinWidget(typeof(NewYearWidgetWideProvider), "Полный 4×2"); };
        }
        if (_tileAddStrip != null)
        {
            _tileAddStrip.Click += (_, _) => { BounceView(_tileAddStrip); PinWidget(typeof(NewYearWidgetStripProvider), "Лента 4×1"); };
        }
        if (_tileAddMini != null)
        {
            _tileAddMini.Click += (_, _) => { BounceView(_tileAddMini); PinWidget(typeof(NewYearWidgetMiniProvider), "Мини 2×1"); };
        }

        if (_toggleWidgetSnow != null)
        {
            _toggleWidgetSnow.CheckedChanged += (_, isChecked) =>
            {
                ThemeHelper.SetWidgetSnow(this, isChecked);
                WidgetUpdater.UpdateAllWidgets(this);
            };
        }

        if (_togglePhrase != null)
        {
            _togglePhrase.CheckedChanged += (_, isChecked) =>
            {
                ThemeHelper.SetShowPhrase(this, isChecked);
                WidgetUpdater.UpdateAllWidgets(this);
            };
        }
    }

    private void SelectTone(int tone, bool closeMenu)
    {
        ThemeHelper.SetTone(this, tone);
        ApplyFullTheme();
        WidgetUpdater.UpdateAllWidgets(this);
        if (closeMenu && _toneMenuOverlay != null)
        {
            _toneMenuOverlay.Visibility = ViewStates.Gone;
        }
    }

    private void SelectDarkMode(bool isDark)
    {
        ThemeHelper.SetDarkMode(this, isDark);
        ApplyFullTheme();
        WidgetUpdater.UpdateAllWidgets(this);
    }

    private void ApplyFullTheme()
    {
        var theme = ThemeHelper.Resolve(this);

        _rootContainer?.SetBackgroundColor(theme.Background);
        Window?.SetStatusBarColor(theme.Background);
        Window?.SetNavigationBarColor(theme.Background);

        _backdropView?.ApplyTheme(theme);

        // Top bar pills
        if (_pillYear != null) _pillYear.Background = MakeRounded(theme.SurfaceCard, 999f, theme.Stroke);
        _imgYearIcon?.SetColorFilter(theme.Accent);
        _txtYearPill?.SetTextColor(theme.TextPrimary);

        if (_btnToneMenu != null) _btnToneMenu.Background = MakeRounded(theme.SurfaceCard, 999f, theme.Stroke);
        _toneMenuDot?.Configure(ExpressiveShapeMode.Circle, theme.Accent);
        _txtToneBtn?.SetTextColor(theme.TextPrimary);

        // Hero rotating scalloped cookie
        _heroCookie?.Configure(ExpressiveShapeMode.Cookie12, theme.Accent, rotationSpeedDeg: 10f);
        _imgHeroIcon?.SetColorFilter(Color.White);
        _txtHeroDays?.SetTextColor(Color.White);
        _txtHeroLabel?.SetTextColor(Color.Argb(230, 255, 255, 255));

        // Live 4-pill countdown (soft tonal-shadow capsules behind every number)
        Color pillShadow = theme.IsDark ? Color.Argb(110, 0, 0, 0) : Color.Argb(44, 0, 0, 0);
        if (_txtPillDays != null)
        {
            _txtPillDays.Background = MakeShadowPill(theme.SurfaceCard, pillShadow, theme.Stroke);
            _txtPillDays.SetTextColor(theme.TextPrimary);
        }
        if (_txtPillHours != null)
        {
            _txtPillHours.Background = MakeShadowPill(theme.SurfaceCard, pillShadow, theme.Stroke);
            _txtPillHours.SetTextColor(theme.TextPrimary);
        }
        if (_txtPillMinutes != null)
        {
            _txtPillMinutes.Background = MakeShadowPill(theme.SurfaceCard, pillShadow, theme.Stroke);
            _txtPillMinutes.SetTextColor(theme.TextPrimary);
        }
        if (_txtPillSeconds != null)
        {
            _txtPillSeconds.Background = MakeShadowPill(theme.Primary, pillShadow, null);
            _txtPillSeconds.SetTextColor(theme.OnPrimary);
        }
        _txtPillDaysLbl?.SetTextColor(theme.TextSecondary);
        _txtPillHoursLbl?.SetTextColor(theme.TextSecondary);
        _txtPillMinutesLbl?.SetTextColor(theme.TextSecondary);
        _txtPillSecondsLbl?.SetTextColor(theme.Accent);

        // Progress card + wavy bar
        if (_cardProgress != null) _cardProgress.Background = MakeRounded(theme.SurfaceCard, 24f, theme.Stroke);
        _txtProgressTitle?.SetTextColor(theme.TextSecondary);
        _txtProgressPercent?.SetTextColor(theme.Accent);
        _wavyProgress?.SetColors(theme.Accent, theme.Track);

        // 2x2 widget pin tiles
        if (_tileAddCookie != null) _tileAddCookie.Background = MakeRounded(theme.SurfaceCard, 24f, theme.Stroke);
        _badgeCookie?.Configure(ExpressiveShapeMode.Cookie10, theme.Primary, rotationSpeedDeg: 0f);
        _iconCookie?.SetColorFilter(theme.OnPrimary);
        _txtTileCookie?.SetTextColor(theme.TextPrimary);
        _txtTileCookieSub?.SetTextColor(theme.TextSecondary);

        if (_tileAddWide != null) _tileAddWide.Background = MakeRounded(theme.SurfaceCard, 24f, theme.Stroke);
        _badgeWide?.Configure(ExpressiveShapeMode.Diamond, theme.Accent, rotationSpeedDeg: 0f, staticRotationDeg: 14f);
        _iconWide?.SetColorFilter(Color.White);
        _txtTileWide?.SetTextColor(theme.TextPrimary);
        _txtTileWideSub?.SetTextColor(theme.TextSecondary);

        if (_tileAddStrip != null) _tileAddStrip.Background = MakeRounded(theme.SurfaceCard, 24f, theme.Stroke);
        _badgeStrip?.Configure(ExpressiveShapeMode.Diamond, theme.Primary, rotationSpeedDeg: 0f, staticRotationDeg: -12f);
        _iconStrip?.SetColorFilter(theme.OnPrimary);
        _txtTileStrip?.SetTextColor(theme.TextPrimary);
        _txtTileStripSub?.SetTextColor(theme.TextSecondary);

        if (_tileAddMini != null) _tileAddMini.Background = MakeRounded(theme.SurfaceCard, 24f, theme.Stroke);
        _badgeMini?.Configure(ExpressiveShapeMode.Cookie10, theme.Accent, rotationSpeedDeg: 0f);
        _iconMini?.SetColorFilter(Color.White);
        _txtTileMini?.SetTextColor(theme.TextPrimary);
        _txtTileMiniSub?.SetTextColor(theme.TextSecondary);

        // Toggle card
        if (_cardToggles != null) _cardToggles.Background = MakeRounded(theme.SurfaceCard, 24f, theme.Stroke);
        _badgeSnowToggle?.Configure(ExpressiveShapeMode.Cookie10, theme.SurfaceSoft);
        _iconSnowToggle?.SetColorFilter(theme.Accent);
        _txtSnowToggle?.SetTextColor(theme.TextPrimary);
        _toggleWidgetSnow?.ApplyColors(theme.Accent, theme.SurfaceSoft, theme.TextSecondary, Color.White, theme.TextSecondary);

        _badgePhraseToggle?.Configure(ExpressiveShapeMode.Diamond, theme.SurfaceSoft, 0f, 12f);
        _iconPhraseToggle?.SetColorFilter(theme.Accent);
        _txtPhraseToggle?.SetTextColor(theme.TextPrimary);
        _togglePhrase?.ApplyColors(theme.Accent, theme.SurfaceSoft, theme.TextSecondary, Color.White, theme.TextSecondary);

        // Cozy tip card
        if (_cardTip != null) _cardTip.Background = MakeRounded(theme.SurfaceCard, 24f, theme.Stroke);
        _badgeTip?.Configure(ExpressiveShapeMode.Cookie10, theme.Primary, rotationSpeedDeg: 8f);
        _iconTip?.SetColorFilter(theme.OnPrimary);
        _txtTipTitle?.SetTextColor(theme.TextPrimary);
        _txtTipBody?.SetTextColor(theme.TextSecondary);

        // Bottom 5-tone selector bar (active wrapped in rotating cookie!)
        for (int i = 0; i < ThemeHelper.ToneCount; i++)
        {
            bool active = i == theme.ToneIndex;
            _toneDots[i]?.Configure(ExpressiveShapeMode.Circle, ThemeHelper.ToneDots[i]);
            if (_toneRings[i] != null)
            {
                _toneRings[i]!.Configure(
                    ExpressiveShapeMode.Cookie10,
                    theme.IsDark ? Color.White : theme.TextPrimary,
                    rotationSpeedDeg: active ? 18f : 0f);
                _toneRings[i]!.Visibility = active ? ViewStates.Visible : ViewStates.Invisible;
            }
        }

        // Floating tone menu card
        if (_toneMenuCard != null) _toneMenuCard.Background = MakeRounded(theme.SurfaceCard, 22f, theme.Stroke);
        for (int i = 0; i < ThemeHelper.ToneCount; i++)
        {
            bool active = i == theme.ToneIndex;
            _menuDots[i]?.Configure(ExpressiveShapeMode.Circle, ThemeHelper.ToneDots[i]);
            _menuTexts[i]?.SetTextColor(theme.TextPrimary);
            if (_menuRows[i] != null)
            {
                _menuRows[i]!.Background = active ? MakeRounded(theme.SurfaceSoft, 12f, null) : null;
            }
            if (_menuChecks[i] != null)
            {
                _menuChecks[i]!.Visibility = active ? ViewStates.Visible : ViewStates.Invisible;
                _menuChecks[i]!.SetColorFilter(theme.Accent);
            }
        }

        if (_btnModeLight != null)
        {
            bool lightSel = !theme.IsDark;
            _btnModeLight.Background = MakeRounded(lightSel ? theme.Accent : theme.SurfaceSoft, 999f, null);
            _btnModeLight.SetTextColor(lightSel ? Color.White : theme.TextSecondary);
        }
        if (_btnModeDark != null)
        {
            bool darkSel = theme.IsDark;
            _btnModeDark.Background = MakeRounded(darkSel ? theme.Accent : theme.SurfaceSoft, 999f, null);
            _btnModeDark.SetTextColor(darkSel ? Color.White : theme.TextSecondary);
        }
    }

    private GradientDrawable MakeRounded(Color fill, float radiusDp, Color? stroke)
    {
        var gd = new GradientDrawable();
        gd.SetShape(ShapeType.Rectangle);
        gd.SetColor(fill.ToArgb());
        gd.SetCornerRadius(radiusDp * _density);
        if (stroke.HasValue)
        {
            gd.SetStroke((int)Math.Max(1f, _density), Android.Content.Res.ColorStateList.ValueOf(stroke.Value));
        }
        return gd;
    }

    private LayerDrawable MakeShadowPill(Color fill, Color shadow, Color? stroke)
    {
        var shadowShape = new GradientDrawable();
        shadowShape.SetShape(ShapeType.Rectangle);
        shadowShape.SetColor(shadow.ToArgb());
        shadowShape.SetCornerRadius(999f * _density);

        var fillShape = MakeRounded(fill, 999f, stroke);
        var ld = new LayerDrawable([shadowShape, fillShape]);
        int shift = (int)Math.Max(2f, 3f * _density);
        ld.SetLayerInset(0, 0, shift, 0, 0);
        ld.SetLayerInset(1, 0, 0, 0, shift);
        return ld;
    }

    private static void BounceView(View? view)
    {
        if (view == null) return;
        view.Animate()?.Cancel();
        view.Animate()?.ScaleX(0.92f)?.ScaleY(0.92f)?.SetDuration(75)?.WithEndAction(new Java.Lang.Runnable(() =>
        {
            view.Animate()?.ScaleX(1f)?.ScaleY(1f)?.SetDuration(140)?.Start();
        }))?.Start();
    }

    protected override void OnResume()
    {
        base.OnResume();
        UpdateCountdownUi();
        if (_tickRunnable != null)
        {
            _handler?.RemoveCallbacks(_tickRunnable);
            _handler?.PostDelayed(_tickRunnable, 1000);
        }
        StartVisualAnimations();
    }

    public override void OnWindowFocusChanged(bool hasFocus)
    {
        base.OnWindowFocusChanged(hasFocus);
        if (hasFocus)
        {
            StartVisualAnimations();
        }
    }

    private void StartVisualAnimations()
    {
        _backdropView?.StartAnimation();
        _heroCookie?.StartRotation();
        _badgeTip?.StartRotation();
        _wavyProgress?.StartAnimation();
        foreach (var ring in _toneRings) ring?.StartRotation();
    }

    protected override void OnPause()
    {
        if (_tickRunnable != null)
        {
            _handler?.RemoveCallbacks(_tickRunnable);
        }
        StopVisualAnimations();
        base.OnPause();
    }

    protected override void OnStop()
    {
        StopVisualAnimations();
        base.OnStop();
    }

    private void StopVisualAnimations()
    {
        _backdropView?.StopAnimation();
        _heroCookie?.StopRotation();
        _badgeTip?.StopRotation();
        _wavyProgress?.StopAnimation();
        foreach (var ring in _toneRings) ring?.StopRotation();
    }

    private void UpdateCountdownUi()
    {
        var snapshot = CountdownHelper.GetSnapshot(DateTime.Now);

        if (_txtYearPill != null)
        {
            _txtYearPill.Text = snapshot.IsNewYearDay
                ? snapshot.CurrentYear.ToString()
                : snapshot.TargetYear.ToString();
        }

        if (_txtHeroDays != null)
        {
            _txtHeroDays.Text = snapshot.IsNewYearDay ? "УРА" : snapshot.Days.ToString();
        }

        if (_txtHeroLabel != null)
        {
            _txtHeroLabel.Text = snapshot.IsNewYearDay
                ? $"С Новым {snapshot.CurrentYear}!"
                : $"{CountdownHelper.PluralDays(snapshot.Days)} до {snapshot.TargetYear}";
        }

        if (_txtPillDays != null) _txtPillDays.Text = snapshot.IsNewYearDay ? "0" : snapshot.Days.ToString();
        if (_txtPillHours != null) _txtPillHours.Text = snapshot.IsNewYearDay ? "00" : snapshot.Hours.ToString("00");
        if (_txtPillMinutes != null) _txtPillMinutes.Text = snapshot.IsNewYearDay ? "00" : snapshot.Minutes.ToString("00");
        if (_txtPillSeconds != null) _txtPillSeconds.Text = snapshot.IsNewYearDay ? "00" : snapshot.Seconds.ToString("00");
        if (_txtPillDaysLbl != null) _txtPillDaysLbl.Text = CountdownHelper.PluralDays(snapshot.Days);
        if (_txtPillHoursLbl != null) _txtPillHoursLbl.Text = CountdownHelper.PluralHours(snapshot.Hours);
        if (_txtPillMinutesLbl != null) _txtPillMinutesLbl.Text = CountdownHelper.PluralMinutes(snapshot.Minutes);
        if (_txtPillSecondsLbl != null) _txtPillSecondsLbl.Text = CountdownHelper.PluralSeconds(snapshot.Seconds);

        if (_txtProgressPercent != null)
        {
            _txtProgressPercent.Text = $"{snapshot.ProgressPercent:0.0}%";
        }

        _wavyProgress?.SetProgress(snapshot.ProgressRatio);

        if (_txtTipBody != null)
        {
            _txtTipBody.Text = snapshot.CozyPhrase;
        }
    }

    private void PinWidget(Type providerType, string friendlyName)
    {
        if (OperatingSystem.IsAndroidVersionAtLeast(26))
        {
            var manager = AppWidgetManager.GetInstance(this);
            if (manager != null && manager.IsRequestPinAppWidgetSupported)
            {
                var provider = new ComponentName(this, Java.Lang.Class.FromType(providerType));
                bool requested = manager.RequestPinAppWidget(provider, null, null);
                if (requested)
                {
                    return;
                }
            }
        }

        Toast.MakeText(
            this,
            $"Зажмите рабочий стол → Виджеты → Новый год ({friendlyName})",
            ToastLength.Long)?.Show();
    }
}
