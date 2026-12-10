using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Isolated visual prototype: no temple rules, resource transactions or production dependencies.
public sealed class TempleTransitionDemo : MonoBehaviour
{
    private enum ViewState { Village, Entering, Sky, Leaving }

    [SerializeField, Min(0.2f)] private float _transitionDuration = 1.8f;
    [SerializeField] private RectTransform _villageVisuals;
    [SerializeField] private CanvasGroup _villageGroup;
    [SerializeField] private CanvasGroup _villageHud;
    [SerializeField] private RectTransform _skyVisuals;
    [SerializeField] private CanvasGroup _skyGroup;
    [SerializeField] private CanvasGroup _skyHud;
    [SerializeField] private Image _background;
    [SerializeField] private CanvasGroup _prayerGlow;
    [SerializeField] private RectTransform[] _particles;
    [SerializeField] private RectTransform[] _constellationRegions;
    [SerializeField] private CanvasGroup[] _constellationGlows;
    [SerializeField] private Button _templeButton;
    [SerializeField] private Button _returnButton;
    [SerializeField] private Text[] _labels;

    private readonly Color _villageColor = new Color32(151, 185, 193, 255);
    private readonly Color _nightColor = new Color32(15, 24, 48, 255);
    private ViewState _state;
    private Vector2 _villageOrigin;
    private Vector2 _skyOrigin;
    private Vector2 _lookOffset;
    private float _progress;
    private bool _isReady;
    private Font _ownedFont;

    private void Awake()
    {
        OnValidate();
        if (!_villageVisuals || !_villageGroup || !_villageHud || !_skyVisuals || !_skyGroup ||
            !_skyHud || !_background || !_prayerGlow || !_templeButton || !_returnButton ||
            !HasReferences(_particles) || !HasReferences(_constellationRegions) ||
            !HasReferences(_constellationGlows) || !HasReferences(_labels) ||
            _constellationRegions.Length != _constellationGlows.Length)
        {
            Debug.LogError("TempleTransitionDemo: required scene references are missing.", this);
            enabled = false;
            return;
        }
        _villageOrigin = _villageVisuals.anchoredPosition;
        _skyOrigin = _skyVisuals.anchoredPosition;
        ConfigureKoreanFont();
        _isReady = true;
        ResetVillage();
    }

    private static bool HasReferences<T>(T[] references) where T : Object
    {
        if (references == null || references.Length == 0) return false;
        foreach (T reference in references)
            if (!reference) return false;
        return true;
    }

    private void OnValidate()
    {
        if (float.IsNaN(_transitionDuration) || float.IsInfinity(_transitionDuration))
            _transitionDuration = 1.8f;
        _transitionDuration = Mathf.Max(0.2f, _transitionDuration);
    }

    private void OnEnable()
    {
        if (!_isReady) return;
        _templeButton.onClick.AddListener(EnterSky);
        _returnButton.onClick.AddListener(ReturnToVillage);
    }

    private void OnDisable()
    {
        if (!_isReady) return;
        _templeButton.onClick.RemoveListener(EnterSky);
        _returnButton.onClick.RemoveListener(ReturnToVillage);
        ResetVillage();
    }

    private void OnDestroy()
    {
        if (_ownedFont) Destroy(_ownedFont);
    }

    private void EnterSky()
    {
        if (_state != ViewState.Village) return;
        _state = ViewState.Entering;
        SetInputState();
    }

    private void ReturnToVillage()
    {
        if (_state != ViewState.Sky) return;
        _state = ViewState.Leaving;
        ClearHover();
        SetInputState();
    }

    private void Update()
    {
        if (!_isReady) return;
        if (_state == ViewState.Entering || _state == ViewState.Leaving)
        {
            float target = _state == ViewState.Entering ? 1f : 0f;
            _progress = Mathf.MoveTowards(_progress, target, Time.unscaledDeltaTime / _transitionDuration);
            _lookOffset = Vector2.Lerp(_lookOffset, Vector2.zero, 1f - Mathf.Exp(-9f * Time.unscaledDeltaTime));
            ApplyTransition();
            if (_progress == target)
            {
                if (target == 0f) ResetVillage();
                else
                {
                    _state = ViewState.Sky;
                    SetInputState();
                }
            }
        }
        else if (_state == ViewState.Sky)
        {
            UpdateSkyLook();
        }
    }

    private void ResetVillage()
    {
        _state = ViewState.Village;
        _progress = 0f;
        _lookOffset = Vector2.zero;
        ClearHover();
        ApplyTransition();
        SetInputState();
    }

    private void SetInputState()
    {
        bool isVillage = _state == ViewState.Village;
        bool isSky = _state == ViewState.Sky;
        _templeButton.interactable = isVillage;
        _returnButton.interactable = isSky;
        _villageGroup.blocksRaycasts = isVillage;
        _villageHud.blocksRaycasts = isVillage;
        _skyGroup.blocksRaycasts = false;
        _skyHud.blocksRaycasts = isSky;
    }

    private void ApplyTransition()
    {
        float travel = Mathf.SmoothStep(0f, 1f, _progress);
        _background.color = Color.Lerp(_villageColor, _nightColor, travel);
        _villageVisuals.anchoredPosition = _villageOrigin + Vector2.down * Mathf.Round(travel * 820f);
        _skyVisuals.anchoredPosition = _skyOrigin + Vector2.up * Mathf.Round((1f - travel) * 650f) + PixelRound(_lookOffset);
        _villageGroup.alpha = 1f - FadeRange(0.3f, 0.8f, _progress);
        _villageHud.alpha = 1f - FadeRange(0f, 0.25f, _progress);
        _skyGroup.alpha = FadeRange(0.18f, 0.85f, _progress);
        _skyHud.alpha = FadeRange(0.85f, 1f, _progress);
        _prayerGlow.alpha = FadeRange(0f, 0.15f, _progress) * (1f - FadeRange(0.65f, 0.95f, _progress));
        for (int i = 0; i < _particles.Length; i++)
        {
            float rise = Mathf.Repeat(_progress * 1.6f + i * 0.137f, 1f);
            _particles[i].anchoredPosition = PixelRound(new Vector2((i % 5 - 2) * 24f + (i % 2) * 8f, -76f + rise * 420f));
        }
    }

    private static float FadeRange(float start, float end, float value)
    {
        return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(start, end, value));
    }

    private static Vector2 PixelRound(Vector2 value)
    {
        return new Vector2(Mathf.Round(value.x / 2f) * 2f, Mathf.Round(value.y / 2f) * 2f);
    }

    private void UpdateSkyLook()
    {
        Vector2 target = Vector2.zero;
        bool hasPointer = Application.isFocused && Mouse.current != null;
        Vector2 pointer = hasPointer ? Mouse.current.position.ReadValue() : Vector2.zero;
        RectTransform viewport = (RectTransform)_skyVisuals.parent;
        if (hasPointer && RectTransformUtility.ScreenPointToLocalPointInRectangle(viewport, pointer, null, out Vector2 local))
        {
            Vector2 half = viewport.rect.size * 0.5f;
            target = new Vector2(-EdgeResponse(local.x / Mathf.Max(1f, half.x)) * 44f,
                -EdgeResponse(local.y / Mathf.Max(1f, half.y)) * 26f);
        }
        // Bounded asymptotic response; no spring overshoot or accumulated scrolling.
        _lookOffset = Vector2.Lerp(_lookOffset, target, 1f - Mathf.Exp(-3f * Time.unscaledDeltaTime));
        _skyVisuals.anchoredPosition = _skyOrigin + PixelRound(_lookOffset);
        for (int i = 0; i < _constellationRegions.Length; i++)
        {
            bool isHovered = hasPointer && RectTransformUtility.RectangleContainsScreenPoint(_constellationRegions[i], pointer);
            _constellationGlows[i].alpha = Mathf.MoveTowards(_constellationGlows[i].alpha,
                isHovered ? 1f : 0f, Time.unscaledDeltaTime * 7f);
        }
    }

    private static float EdgeResponse(float position)
    {
        float distance = Mathf.Clamp01((Mathf.Abs(position) - 0.65f) / 0.35f);
        return Mathf.Sign(position) * (1f - Mathf.Exp(-2.5f * distance));
    }

    private void ClearHover()
    {
        foreach (CanvasGroup glow in _constellationGlows) glow.alpha = 0f;
    }

    private void ConfigureKoreanFont()
    {
        // The project's bundled TMP font has no Hangul. Keep this fallback local to the demo.
        string[] installed = Font.GetOSInstalledFontNames();
        string[] candidates = { "Apple SD Gothic Neo", "Malgun Gothic", "맑은 고딕", "Noto Sans CJK KR", "NanumGothic", "Arial Unicode MS" };
        foreach (string candidate in candidates)
        {
            if (System.Array.IndexOf(installed, candidate) < 0) continue;
            _ownedFont = Font.CreateDynamicFontFromOSFont(candidate, 24);
            if (!_ownedFont) continue;
            foreach (Text label in _labels) label.font = _ownedFont;
            return;
        }
        Debug.LogWarning("TempleTransitionDemo: no supported Korean system font found; labels use the existing built-in fallback.", this);
    }
}
