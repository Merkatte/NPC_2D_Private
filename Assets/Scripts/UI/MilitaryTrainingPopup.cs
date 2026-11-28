using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Page = MilitaryTrainingPages.Page;

public sealed class MilitaryTrainingPopup : PopBase
{
    [Header("Pages")]
    [SerializeField] private GameObject _rosterPanel;
    [SerializeField] private GameObject _detailPanel;
    [SerializeField] private GameObject _confirmPanel;
    [SerializeField] private GameObject _sessionPanel;
    [SerializeField] private LocalizeText _subtitleText;
    [SerializeField] private Button _closeButton;

    [Header("Roster")]
    [SerializeField] private ScrollRect _rosterScroll;
    [SerializeField] private MilitaryTrainingRosterRow _rowTemplate;
    [SerializeField] private LocalizeText _rosterCountText;
    [SerializeField] private LocalizeText _emptyText;
    [SerializeField] private Sprite _guardPortrait;
    [SerializeField] private Sprite _archerPortrait;

    [Header("Soldier")]
    [SerializeField] private Image _detailPortrait;
    [SerializeField] private LocalizeText _detailName;
    [SerializeField] private LocalizeText _detailState;
    [SerializeField] private LocalizeText _healthText;
    [SerializeField] private LocalizeText _damageText;
    [SerializeField] private LocalizeText _rangeText;
    [SerializeField] private LocalizeText _detailExperience;
    [SerializeField] private LocalizeText _detailRemaining;
    [SerializeField] private Image _detailFill;
    [SerializeField] private Button _backButton;
    [SerializeField] private Button _assignButton;
    [SerializeField] private LocalizeText _assignLabel;

    [Header("Confirmation")]
    [SerializeField] private LocalizeText _confirmName;
    [SerializeField] private LocalizeText _confirmLevels;
    [SerializeField] private LocalizeText _confirmExperience;
    [SerializeField] private LocalizeText _confirmCurrent;
    [SerializeField] private LocalizeText _confirmGain;
    [SerializeField] private LocalizeText _confirmDuration;
    [SerializeField] private Image _confirmFill;
    [SerializeField] private RectTransform _forecastSegment;
    [SerializeField] private Button _dismissButton;
    [SerializeField] private Button _startButton;

    [Header("Session")]
    [SerializeField] private LocalizeText _sessionName;
    [SerializeField] private LocalizeText _sessionState;
    [SerializeField] private LocalizeText _sessionExperience;
    [SerializeField] private LocalizeText _sessionRemaining;
    [SerializeField] private LocalizeText _sessionPercent;
    [SerializeField] private GameObject _sessionProgress;
    [SerializeField] private Image _sessionFill;
    [SerializeField] private Image _sessionPortrait;
    [SerializeField] private RawImage _sessionAnimation;
    [SerializeField] private Texture2D _guardTrainingSheet;
    [SerializeField] private Texture2D _archerTrainingSheet;
    [SerializeField] private Button _cancelButton;

    private readonly List<MilitaryTrainingCandidate> _candidates = new List<MilitaryTrainingCandidate>();
    private readonly List<MilitaryTrainingRosterRow> _rows = new List<MilitaryTrainingRosterRow>();
    private MilitaryTrainingCandidate _selected;
    private MilitaryTrainingFacility _source;
    private MilitaryTrainingPages _pages;
    private uint _displayedSession;
    private bool _displayedArrival;
    private bool _isBound;
    private bool _loggedConfiguration;
    private bool _restoreScroll;
    private float _savedScroll = 1f;
    private float _nextRefresh;

    internal override bool UsesUnscaledMotion => true;

    internal override bool TryBindSource(IClickPopupSource source)
    {
        if (!(source is MilitaryTrainingFacility facility) || !facility ||
            !facility.TryGetClickPopup(out _) || !HasConfiguration()) return false;
        bool initial = !_isBound || _source != facility;
        if (initial) ClearSource();
        _source = facility;
        _isBound = true;
        Refresh(initial);
        return true;
    }

    private void OnEnable()
    {
        if (!HasConfiguration()) return;
        _closeButton.onClick.AddListener(CloseFromHeader);
        _backButton.onClick.AddListener(BackToRoster);
        _assignButton.onClick.AddListener(OpenConfirmation);
        _dismissButton.onClick.AddListener(DismissConfirmation);
        _startButton.onClick.AddListener(StartTraining);
        _cancelButton.onClick.AddListener(StopTraining);
    }

    private void OnDisable()
    {
        if (_closeButton) _closeButton.onClick.RemoveListener(CloseFromHeader);
        if (_backButton) _backButton.onClick.RemoveListener(BackToRoster);
        if (_assignButton) _assignButton.onClick.RemoveListener(OpenConfirmation);
        if (_dismissButton) _dismissButton.onClick.RemoveListener(DismissConfirmation);
        if (_startButton) _startButton.onClick.RemoveListener(StartTraining);
        if (_cancelButton) _cancelButton.onClick.RemoveListener(StopTraining);
        ClearSource();
    }

    protected override void OnBeforeClose()
    {
        // Keep the rendered page visible during the outer exit motion. Input no longer owns a source.
        _isBound = false;
        _source = null;
    }

    private void ClearSource()
    {
        _isBound = false;
        _source = null;
        _selected = default;
        _candidates.Clear();
        _savedScroll = 1f;
        _restoreScroll = false;
        if (_pages != null && _pages.IsConfigured) _pages.Show(Page.None, false);
    }

    private void Update()
    {
        if (!_isBound) return;
        if (!_source || !_source.TryGetClickPopup(out _))
        {
            RequestClose();
            return;
        }

        if (_pages.Current == Page.Session && _source.TryGetSession(out MilitaryTrainingSession session))
        {
            bool changed = session.Version != _displayedSession || session.HasArrived != _displayedArrival;
            RenderSession(session, changed || Time.unscaledTime >= _nextRefresh);
        }
        else if (_pages.Current == Page.Session || Time.unscaledTime >= _nextRefresh)
            Refresh();
    }

    private void LateUpdate()
    {
        if (!_restoreScroll || !_isBound || _pages.Current != Page.Roster) return;
        LayoutRebuilder.ForceRebuildLayoutImmediate(_rosterScroll.content);
        _rosterScroll.StopMovement();
        _rosterScroll.verticalNormalizedPosition = _savedScroll;
        _restoreScroll = false;
    }

    private void Refresh(bool initial = false)
    {
        if (!_source || !_isBound) return;
        _nextRefresh = Time.unscaledTime + 0.2f;
        if (_source.TryGetSession(out MilitaryTrainingSession session))
        {
            Show(Page.Session);
            RenderSession(session, true);
            return;
        }

        _candidates.Clear();
        _source.CollectCandidates(_candidates);
        bool present = TryFind(_selected, out MilitaryTrainingCandidate current);
        if (initial && !present && _candidates.Count > 0)
            current = _candidates[0];
        _selected = current;

        if (present && (_pages.Current == Page.Detail || _pages.Current == Page.Confirm))
        {
            RenderDetail();
            if (_pages.Current == Page.Detail || RenderConfirmation()) return;
            Show(Page.Detail);
            return;
        }
        Show(Page.Roster);
        RenderRoster();
    }

    private void Show(Page page)
    {
        if (_pages.Current == page) return;
        if (_pages.Current == Page.Roster)
        {
            _savedScroll = _rosterScroll.verticalNormalizedPosition;
            _rosterScroll.StopMovement();
        }
        _pages.Show(page, isActiveAndEnabled);
        _restoreScroll = page == Page.Roster;
        LocalizeKey subtitle = page == Page.Roster ? LocalizeKey.TrainingRoster :
            page == Page.Session ? LocalizeKey.TrainingSession : LocalizeKey.TrainingDetail;
        _subtitleText.SetKey(subtitle);
    }

    private bool TryFind(MilitaryTrainingCandidate selected, out MilitaryTrainingCandidate current)
    {
        foreach (MilitaryTrainingCandidate candidate in _candidates)
            if (candidate.IsSameResident(selected))
            {
                current = candidate;
                return true;
            }
        current = default;
        return false;
    }

    private void RenderRoster()
    {
        int available = 0;
        for (int i = 0; i < _candidates.Count; ++i)
        {
            MilitaryTrainingCandidate candidate = _candidates[i];
            if (candidate.CanAssign) ++available;
            if (i == _rows.Count)
                _rows.Add(Instantiate(_rowTemplate, _rosterScroll.content, false));
            MilitaryTrainingRosterRow row = _rows[i];
            row.Bind(candidate, Portrait(candidate), candidate.IsSameResident(_selected), OpenDetail);
            row.gameObject.SetActive(true);
        }
        for (int i = _candidates.Count; i < _rows.Count; ++i)
            _rows[i].gameObject.SetActive(false);
        _emptyText.gameObject.SetActive(_candidates.Count == 0);
        _rosterCountText.SetFormattedKey(LocalizeKey.TrainingCount, available, _candidates.Count);
    }

    private bool CanUse(Page page)
        => _isBound && _source && _pages.Current == page && !_pages.IsTransitioning;

    private void CloseFromHeader()
    {
        if (_isBound && !_pages.BlocksHeader) RequestClose();
    }

    private void OpenDetail(MilitaryTrainingCandidate selected)
    {
        if (!CanUse(Page.Roster)) return;
        _selected = selected;
        Refresh();
        if (_pages.Current != Page.Roster || !_selected.IsSameResident(selected)) return;
        Show(Page.Detail);
        RenderDetail();
    }

    private void BackToRoster()
    {
        if (!CanUse(Page.Detail)) return;
        Show(Page.Roster);
        Refresh();
    }

    private void OpenConfirmation()
    {
        if (!CanUse(Page.Detail)) return;
        Refresh();
        if (_pages.Current == Page.Detail && RenderConfirmation()) Show(Page.Confirm);
    }

    private void DismissConfirmation()
    {
        if (!CanUse(Page.Confirm)) return;
        Show(Page.Detail);
        Refresh();
    }

    private void StartTraining()
    {
        if (!CanUse(Page.Confirm)) return;
        Refresh();
        if (_pages.Current != Page.Confirm) return;
        _startButton.interactable = false;
        if (!_source.TryAssign(_selected)) Show(Page.Roster);
        Refresh();
    }

    private void StopTraining()
    {
        if (!CanUse(Page.Session)) return;
        _source.CancelTraining(_displayedSession);
        Refresh();
    }

    private Sprite Portrait(MilitaryTrainingCandidate candidate)
        => candidate.Profession == NPCType.Archer ? _archerPortrait : _guardPortrait;

    private void RenderDetail()
    {
        MilitaryTrainingRosterRow.SetName(_detailName, _selected);
        _detailPortrait.sprite = Portrait(_selected);
        _detailState.SetFormattedKey(LocalizeKey.TrainingLevelState, _selected.Level,
            MilitaryTrainingRosterRow.GetActionKey(_selected.Action));
        _healthText.SetFormattedKey(LocalizeKey.TrainingPair, _selected.Health, _selected.MaxHealth);
        _damageText.SetFormattedKey(LocalizeKey.TrainingNumber, _selected.HasCombatStats ? (object)_selected.AttackPower : "—");
        _rangeText.SetFormattedKey(LocalizeKey.TrainingNumber, _selected.HasCombatStats ? (object)_selected.AttackRange : "—");
        MilitaryTrainingRosterRow.SetExperience(_detailExperience, _selected.Progress);
        if (_selected.Progress.IsAtCap)
            _detailRemaining.SetKey(LocalizeKey.UI_NPCProfession_CapReached);
        else
            _detailRemaining.SetFormattedKey(LocalizeKey.TrainingNextLevelRemaining,
                Mathf.Max(0f, _selected.Progress.RequiredExperience - _selected.Progress.Experience));
        _detailFill.fillAmount = MilitaryTrainingRosterRow.ExperienceFraction(_selected.Progress);
        _assignButton.interactable = _selected.CanAssign;
        if (_selected.CanAssign) _assignLabel.SetKey(LocalizeKey.TrainingOpenConfirm);
        else _assignLabel.SetFormattedKey(LocalizeKey.TrainingCapDetail, _selected.TrainingLevelCap);
    }

    private bool RenderConfirmation()
    {
        if (!_source.TryGetForecast(_selected, out int expectedLevel, out float gain, out float seconds))
            return false;
        ProfessionProgress current = _selected.Progress;
        MilitaryTrainingRosterRow.SetName(_confirmName, _selected);
        _confirmLevels.SetFormattedKey(LocalizeKey.TrainingLevelChange, current.Level, expectedLevel);
        _confirmExperience.SetFormattedKey(LocalizeKey.TrainingExperienceChange, current.Experience, current.Experience + gain);
        _confirmCurrent.SetFormattedKey(LocalizeKey.TrainingCurrent, current.Experience);
        _confirmGain.SetFormattedKey(LocalizeKey.TrainingGain, gain);
        _confirmDuration.SetFormattedKey(LocalizeKey.TrainingSeconds, Mathf.CeilToInt(seconds));
        float start = MilitaryTrainingRosterRow.ExperienceFraction(current);
        float end = Mathf.Clamp01((current.Experience + gain) / current.RequiredExperience);
        _confirmFill.fillAmount = start;
        _forecastSegment.anchorMin = new Vector2(start, 0f);
        _forecastSegment.anchorMax = new Vector2(end, 1f);
        _startButton.interactable = true;
        return true;
    }

    private void RenderSession(MilitaryTrainingSession session, bool updateText)
    {
        MilitaryTrainingCandidate trainee = session.Trainee;
        float total = session.ElapsedSeconds + session.RemainingSeconds;
        float fraction = total > 0f ? Mathf.Clamp01(session.ElapsedSeconds / total) : 0f;
        if (session.HasArrived)
        {
            _sessionFill.fillAmount = fraction;
            // Atlas rows are authored top-down. The facility's paid training clock freezes while paused.
            int frame = Mathf.FloorToInt(session.ElapsedSeconds / 0.16f) % 16;
            _sessionAnimation.uvRect = new Rect((frame % 4) * 0.25f, (3 - frame / 4) * 0.25f, 0.25f, 0.25f);
        }
        if (!updateText) return;
        _nextRefresh = Time.unscaledTime + 0.12f;
        _selected = trainee;
        _displayedSession = session.Version;
        _displayedArrival = session.HasArrived;
        _sessionProgress.SetActive(session.HasArrived);
        _sessionPortrait.gameObject.SetActive(!session.HasArrived);
        _sessionAnimation.gameObject.SetActive(session.HasArrived);
        _sessionPortrait.sprite = Portrait(trainee);
        _sessionAnimation.texture = trainee.Profession == NPCType.Archer ? _archerTrainingSheet : _guardTrainingSheet;
        MilitaryTrainingRosterRow.SetName(_sessionName, trainee);
        _sessionState.SetFormattedKey(LocalizeKey.TrainingLevelState, trainee.Level,
            session.HasArrived ? LocalizeKey.TrainingPracticing : LocalizeKey.TrainingApproaching);
        MilitaryTrainingRosterRow.SetExperience(_sessionExperience, trainee.Progress);
        if (session.HasArrived)
        {
            _sessionRemaining.SetFormattedKey(LocalizeKey.TrainingSeconds, Mathf.CeilToInt(session.RemainingSeconds));
            _sessionPercent.SetFormattedKey(LocalizeKey.TrainingPercent, Mathf.RoundToInt(fraction * 100f));
        }
        else
            _sessionRemaining.SetKey(LocalizeKey.TrainingWaitingArrival);
    }

    private bool HasConfiguration()
    {
        if (_pages != null && _pages.IsConfigured) return true;
        bool ready = _rosterPanel && _detailPanel && _confirmPanel && _sessionPanel && _subtitleText &&
            _closeButton && _rosterScroll && _rosterScroll.content && _rowTemplate && _rowTemplate.IsConfigured &&
            _rosterCountText && _emptyText && _guardPortrait && _archerPortrait && _detailPortrait && _detailName &&
            _detailState && _healthText && _damageText && _rangeText && _detailExperience && _detailRemaining && _detailFill &&
            _backButton && _assignButton && _assignLabel && _confirmName && _confirmLevels && _confirmExperience &&
            _confirmCurrent && _confirmGain && _confirmDuration && _confirmFill && _forecastSegment && _dismissButton &&
            _startButton && _sessionName && _sessionState && _sessionExperience && _sessionRemaining && _sessionPercent &&
            _sessionProgress && _sessionFill && _sessionPortrait && _sessionAnimation && _guardTrainingSheet &&
            _archerTrainingSheet && _cancelButton;
        if (ready)
        {
            _pages = new MilitaryTrainingPages(_rosterPanel, _detailPanel, _confirmPanel, _sessionPanel);
            if (_pages.IsConfigured) return true;
        }
        if (!_loggedConfiguration)
            Debug.LogError($"MilitaryTrainingPopup '{name}' requires its four page CanvasGroups, roster template, text, buttons and training artwork.", this);
        _loggedConfiguration = true;
        return false;
    }
}
