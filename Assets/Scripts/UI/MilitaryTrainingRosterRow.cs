using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class MilitaryTrainingRosterRow : MonoBehaviour, IPointerDownHandler, IPointerClickHandler, ISubmitHandler
{
    [SerializeField] private Button _button;
    [SerializeField] private GameObject _highlight;
    [SerializeField] private Image _portrait;
    [SerializeField] private Image _fill;
    [SerializeField] private LocalizeText _nameText;
    [SerializeField] private LocalizeText _stateText;
    [SerializeField] private LocalizeText _levelText;
    [SerializeField] private LocalizeText _experienceText;
    [SerializeField] private GameObject _gauge;

    private MilitaryTrainingCandidate _candidate;
    private MilitaryTrainingCandidate _pressed;
    private int? _pressedPointer;
    private Action<MilitaryTrainingCandidate> _select;

    internal bool IsConfigured => _button && _highlight && _portrait && _fill && _nameText &&
        _stateText && _levelText && _experienceText && _gauge;

    internal void Bind(MilitaryTrainingCandidate candidate, Sprite portrait, bool selected,
        Action<MilitaryTrainingCandidate> select)
    {
        if (!_candidate.IsSameResident(candidate)) _pressedPointer = null;
        _candidate = candidate;
        _select = select;
        _portrait.sprite = portrait;
        _highlight.SetActive(selected);
        SetName(_nameText, candidate);
        _levelText.SetFormattedKey(LocalizeKey.TrainingLevel, candidate.Level);
        _stateText.SetKey(candidate.CanAssign ? GetActionKey(candidate.Action) : LocalizeKey.TrainingCapReached);
        _gauge.SetActive(candidate.CanAssign);
        if (candidate.CanAssign)
        {
            SetExperience(_experienceText, candidate.Progress);
            _fill.fillAmount = ExperienceFraction(candidate.Progress);
        }
        else
            _experienceText.SetKey(LocalizeKey.TrainingUnavailable);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left || !CanActivate()) return;
        _pressedPointer = eventData.pointerId;
        _pressed = _candidate;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left || _pressedPointer != eventData.pointerId) return;
        _pressedPointer = null;
        if (!eventData.dragging && CanActivate() && _pressed.IsSameResident(_candidate))
            _select?.Invoke(_candidate);
    }

    public void OnSubmit(BaseEventData eventData)
    {
        if (CanActivate()) _select?.Invoke(_candidate);
    }

    private bool CanActivate() => _button.isActiveAndEnabled && _button.IsInteractable();

    private void OnDisable() => _pressedPointer = null;

    internal static void SetName(LocalizeText text, MilitaryTrainingCandidate candidate)
    {
        LocalizeKey role = candidate.Profession == NPCType.Archer
            ? LocalizeKey.UI_NPCProfession_Archer : LocalizeKey.UI_NPCProfession_Guard;
        text.SetFormattedKey(LocalizeKey.TrainingName, role, candidate.DisplayName);
    }

    internal static void SetExperience(LocalizeText text, ProfessionProgress progress)
        => text.SetFormattedKey(LocalizeKey.TrainingPair, progress.Experience, progress.RequiredExperience);

    internal static float ExperienceFraction(ProfessionProgress progress)
        => progress.IsAtCap ? 1f : Mathf.Clamp01(progress.Experience / progress.RequiredExperience);

    internal static LocalizeKey GetActionKey(ActionType? action)
    {
        switch (action)
        {
            case ActionType.Guard:
            case ActionType.Wander: return LocalizeKey.TrainingPatrol;
            case ActionType.DefenseStation: return LocalizeKey.TrainingWatch;
            case ActionType.Move: return LocalizeKey.TrainingMoving;
            case ActionType.Attack:
            case ActionType.DefenseAttack: return LocalizeKey.TrainingCombat;
            case ActionType.Flee: return LocalizeKey.TrainingFleeing;
            case ActionType.Sleep:
            case ActionType.HomeStay: return LocalizeKey.TrainingResting;
            case ActionType.Eat: return LocalizeKey.TrainingEating;
            case ActionType.Drink: return LocalizeKey.TrainingDrinking;
            case ActionType.Maintain: return LocalizeKey.TrainingMaintaining;
            case ActionType.MilitaryTraining: return LocalizeKey.TrainingPracticing;
            case null:
            case ActionType.Idle: return LocalizeKey.TrainingIdle;
            default: return LocalizeKey.TrainingWorking;
        }
    }
}
