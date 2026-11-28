public readonly struct MilitaryTrainingSession
{
    internal uint Version { get; }
    public MilitaryTrainingCandidate Trainee { get; }
    public bool HasArrived { get; }
    public float ElapsedSeconds { get; }
    public float RemainingSeconds { get; }

    internal MilitaryTrainingSession(uint version, MilitaryTrainingCandidate trainee, bool hasArrived,
        float elapsedSeconds, float remainingSeconds)
    {
        Version = version;
        Trainee = trainee;
        HasArrived = hasArrived;
        ElapsedSeconds = elapsedSeconds;
        RemainingSeconds = remainingSeconds;
    }
}
