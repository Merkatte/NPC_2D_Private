using System;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class MilitaryTrainingFacility : MonoBehaviour, IClickPopupSource
{
    [SerializeField] private MilitaryTrainingSettings _settings;
    [SerializeField] private Transform _trainingPoint;

    private DefenseBattlefield _battlefield;
    private MilitaryTrainingCandidate _trainee;
    private bool _hasArrived;
    private double _elapsedSeconds;
    private float _awardedExperience;
    private uint _sessionVersion;

    internal Vector3 TrainingPosition => _trainingPoint.position;
    internal int TrainingLevelCap => _settings.TrainingLevelCap;

    public void Configure(DefenseBattlefield battlefield)
    {
        if (_battlefield != battlefield) CancelTraining();
        _battlefield = battlefield;
        if (!battlefield)
            Debug.LogError($"MilitaryTrainingFacility '{name}' requires a battlefield.", this);
    }

    private void Awake()
    {
        if (_settings && _trainingPoint) return;
        Debug.LogError($"MilitaryTrainingFacility '{name}' requires _settings and _trainingPoint.", this);
        enabled = false;
    }

    public bool TryGetClickPopup(out PopupType popupType)
    {
        bool available = isActiveAndEnabled && _battlefield && _settings && _trainingPoint;
        popupType = available ? PopupType.MilitaryTraining : PopupType.None;
        return available;
    }

    public void CollectCandidates(List<MilitaryTrainingCandidate> candidates)
    {
        if (candidates == null || !TryGetClickPopup(out _) || _trainee.Actor) return;
        IReadOnlyList<DefenseActor> actors = _battlefield.Actors;
        for (int i = 0; i < actors.Count; i++)
            if (TryGetCandidate(actors[i], out MilitaryTrainingCandidate candidate))
                candidates.Add(candidate);
    }

    private bool TryGetCandidate(DefenseActor actor, out MilitaryTrainingCandidate candidate)
    {
        candidate = default;
        return actor && !actor.TrainingFacility && TryReadSoldier(actor, out candidate);
    }

    private bool TryReadSoldier(DefenseActor actor, out MilitaryTrainingCandidate candidate)
    {
        candidate = default;
        if (!actor || actor.Battlefield != _battlefield || !actor.isActiveAndEnabled ||
            !actor.IsSoldier || !actor.CanAct || !actor.Worker ||
            !actor.Worker.TryGetCurrentState(out IStatView stats, out ActionType? action)) return false;
        NPCProfessionGrowth growth = actor.Worker.ProfessionGrowth;
        if (growth == null || !growth.TryGetProgress(actor.Role, out ProfessionProgress progress)) return false;
        candidate = new MilitaryTrainingCandidate(actor, progress, Math.Min(progress.LevelCap, TrainingLevelCap),
            stats, action);
        return true;
    }

    internal bool TryGetForecast(MilitaryTrainingCandidate selected, out int expectedLevel, out float gain,
        out float durationSeconds)
    {
        expectedLevel = 0;
        gain = durationSeconds = 0f;
        if (!TryGetClickPopup(out _) || _trainee.Actor ||
            !TryGetCandidate(selected.Actor, out MilitaryTrainingCandidate current) ||
            !current.IsSameResident(selected) || !current.CanAssign ||
            !current.Actor.Worker.ProfessionGrowth.TryPreviewTraining(current.Profession,
                _settings.ProficiencyGain, TrainingLevelCap, out expectedLevel, out double actualGain)) return false;
        gain = (float)actualGain;
        durationSeconds = (float)(actualGain / _settings.ProficiencyGain * _settings.DurationSeconds);
        return actualGain > 0d;
    }

    public bool TryAssign(MilitaryTrainingCandidate candidate)
    {
        DefenseActor actor = candidate.Actor;
        if (!TryGetClickPopup(out _) || _trainee.Actor ||
            !TryGetCandidate(actor, out MilitaryTrainingCandidate current) || !current.CanAssign ||
            !current.IsSameResident(candidate))
            return false;

        _trainee = current;
        ++_sessionVersion;
        actor.AssignTrainingFacility(this);
        return true;
    }

    public bool TryGetSession(out MilitaryTrainingCandidate trainee, out bool arrived, out float remainingSeconds)
    {
        bool found = TryGetSession(out MilitaryTrainingSession session);
        trainee = session.Trainee;
        arrived = session.HasArrived;
        remainingSeconds = session.RemainingSeconds;
        return found;
    }

    public bool TryGetSession(out MilitaryTrainingSession session)
    {
        session = default;
        if (!TryGetClickPopup(out _) || !TryReadSoldier(_trainee.Actor, out MilitaryTrainingCandidate current) ||
            !current.IsSameResident(_trainee) || current.Actor.TrainingFacility != this) return false;

        double budget = Math.Max(0d, (double)_settings.ProficiencyGain - _awardedExperience);
        if (!current.Actor.Worker.ProfessionGrowth.TryPreviewTraining(current.Profession, budget,
            TrainingLevelCap, out _, out double remainingGain)) return false;
        double remaining = Math.Min(Math.Max(0d, _settings.DurationSeconds - _elapsedSeconds),
            remainingGain / _settings.ProficiencyGain * _settings.DurationSeconds);
        session = new MilitaryTrainingSession(_sessionVersion, current, _hasArrived, (float)_elapsedSeconds, (float)remaining);
        return true;
    }

    internal bool CanTrain(DefenseActor actor)
    {
        if (!TryGetClickPopup(out _) || !actor || actor != _trainee.Actor || !actor.CanAct ||
            !actor.Worker || actor.Worker.LifetimeVersion != _trainee.LifetimeVersion) return false;
        NPCProfessionGrowth growth = actor.Worker.ProfessionGrowth;
        return growth != null && growth.TryGetProgress(_trainee.Profession, out ProfessionProgress progress) &&
            !progress.IsAtCap && progress.Level < _settings.TrainingLevelCap;
    }

    internal bool TryArrive(DefenseActor actor)
    {
        if (!CanTrain(actor)) return false;
        _hasArrived = true;
        return true;
    }

    internal bool TryAdvanceTraining(DefenseActor actor, float seconds, out double experience, out bool finished)
    {
        experience = 0d;
        finished = false;
        if (!_hasArrived || !CanTrain(actor) || Time.timeScale <= 0f ||
            seconds <= 0f || float.IsNaN(seconds) || float.IsInfinity(seconds)) return false;

        _elapsedSeconds = Math.Min(_settings.DurationSeconds, _elapsedSeconds + seconds);
        // Difference of cumulative amounts preserves the full session payout across frame sizes.
        float earned = (float)(_settings.ProficiencyGain * _elapsedSeconds / _settings.DurationSeconds);
        experience = (double)earned - _awardedExperience;
        _awardedExperience = earned;
        finished = _elapsedSeconds >= _settings.DurationSeconds;
        return true;
    }

    internal void CompleteTraining(DefenseActor actor)
    {
        if (!_hasArrived || actor != _trainee.Actor) return;
        string traineeLabel = _trainee.DisplayName;
        Release(actor);
        _battlefield.NotifyTrainingCompleted(traineeLabel);
    }

    internal void Release(DefenseActor actor)
    {
        if (actor != _trainee.Actor) return;
        _trainee = default;
        _hasArrived = false;
        _elapsedSeconds = 0d;
        _awardedExperience = 0f;
        if (actor) actor.ReleaseTrainingFacility(this);
    }

    public void CancelTraining()
    {
        if (_trainee.Actor) _trainee.Actor.CancelTrainingAssignment();
    }

    internal void CancelTraining(uint expectedVersion)
    {
        if (_sessionVersion == expectedVersion) CancelTraining();
    }

    private void OnDisable() => CancelTraining();
}
