public readonly struct MilitaryTrainingCandidate
{
    internal DefenseActor Actor { get; }
    internal uint LifetimeVersion { get; }
    public string DisplayName { get; }
    public NPCType Profession { get; }
    public ProfessionProgress Progress { get; }
    public int Level => Progress.Level;
    public int TrainingLevelCap { get; }
    public ActionType? Action { get; }
    public float Health { get; }
    public float MaxHealth { get; }
    public float AttackPower { get; }
    public float AttackRange { get; }
    public bool HasCombatStats { get; }
    public bool CanAssign => Actor && Level < TrainingLevelCap;

    internal bool IsSameResident(MilitaryTrainingCandidate other)
        => Actor && Actor == other.Actor && LifetimeVersion == other.LifetimeVersion && Profession == other.Profession;

    internal MilitaryTrainingCandidate(DefenseActor actor, ProfessionProgress progress, int trainingLevelCap,
        IStatView stats, ActionType? action)
    {
        Actor = actor;
        LifetimeVersion = actor.Worker.LifetimeVersion;
        DisplayName = actor.ResidentLabel;
        Profession = actor.Role;
        Progress = progress;
        TrainingLevelCap = trainingLevelCap;
        Action = action;
        Health = stats.GetCurrentHealth;
        MaxHealth = stats.GetMaxHealth;
        var combat = stats as ICombatStatView;
        HasCombatStats = combat != null;
        AttackPower = combat?.AttackPower ?? 0f;
        AttackRange = combat?.AttackRange ?? 0f;
    }
}
