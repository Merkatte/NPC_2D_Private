using System.Collections.Generic;
using UnityEngine;

public class FarmerActionSelector : BaseNPCActionSelector
{
    [SerializeField] private DestinationDB _destinationDB;
    [SerializeField] private NPCDecisionTuning _decisionTuning;
    [SerializeField] private MoveMode _facilityMoveMode;
    [SerializeField] private TilemapNavigation _navigation;
    [SerializeField] private WanderActionCost _wanderCost;
    [SerializeField] private MonoBehaviour _randomSource;

    private IRandomSource _random;

    private bool _hasLoggedNavigationSetup;

    private DestinationDecider _decider;
    private FarmingActionCost _farmingActionCostInfo;
    private StatEffect _workCost;
    private bool _hasLoggedMissingFarmProvider;

    private void Awake() => _random = _randomSource as IRandomSource;

    protected override void Start()
    {
        _decider = new DestinationDecider();
        _decider.Init(_destinationDB, _decisionTuning);

        if (dataManager.TryGetActionCostInfo<FarmingActionCost>(ActionType.Farming, out var farmingCost))
        {
            _farmingActionCostInfo = farmingCost;
            _workCost = new StatEffect(
                hungerDelta: farmingCost.FarmingActionPerHunger,
                thirstDelta: farmingCost.FarmingActionPerThirst,
                fatigueDelta: farmingCost.FarmingActionPerFatigue);
        }
        else
        {
            Debug.LogError("FarmingActionCost not found; DestinationDecider will never offer Work.");
        }
    }

    /// <summary>
    /// Replaces the decider instance, e.g. when a top-level manager starts distributing
    /// one shared DestinationDecider across every job's selector.
    /// </summary>
    public void SetDecider(DestinationDecider decider)
    {
        _decider = decider;
    }

    protected override DestinationDecider HousingDecider => _decider;
    public override bool HasAvailableWork(NPCStat stat, NPCComponent component)
    {
        if (stat == null || stat.IsOnStrike || !component || !_farmingActionCostInfo || !_destinationDB ||
            (_facilityMoveMode == MoveMode.Navigation && (!_navigation || !_navigation.IsReady))) return false;
        if (TryGetHarvestDestination(component, out _, out _)) return true;
        if (!component.Cargo.IsEmpty)
            return DestinationDecider.TrySelectNearest(_destinationDB, BuildingType.Warehouse,
                ActionType.Deposit, component.Position, out _, out _, out _);
        return DestinationDecider.TrySelectNearest(_destinationDB, BuildingType.Farm,
            ActionType.Farming, component.Position, out _, out _, out _);
    }

    public override Queue<IAction> RequestNewActionQueue(NPCStat stat, NPCType npcType, NPCComponent component)
        => RequestResidentialWorkQueue(stat, npcType, component, null);

    protected override Queue<IAction> RequestResidentialWorkQueue(NPCStat stat, NPCType npcType,
        NPCComponent component, HousingLifeSettings life)
    {
        if (!component)
            return new Queue<IAction>();

        if (_facilityMoveMode == MoveMode.Navigation && (!_navigation || !_navigation.IsReady))
        {
            if (!_hasLoggedNavigationSetup)
            {
                Debug.LogError("FarmerActionSelector: Navigation mode requires a ready TilemapNavigation.", this);
                _hasLoggedNavigationSetup = true;
            }
            return BuildFallbackIdleQueue(component, stat);
        }

        if (_decider == null || _decisionTuning == null || stat == null)
        {
            Debug.LogError("FarmerActionSelector is missing required setup (decider/tuning/stat); falling back to Idle.");
            return BuildFallbackIdleQueue(component, stat);
        }

        if (stat.IsOnStrike)
            return BuildLeisureQueue(_decider.Decide(stat, npcType, component.Position, _workCost,
                sleepRecoveryPerSecond: life?.InnFatigueRecoveryPerSecond ?? 0f), _decider,
                component, stat, _facilityMoveMode, _navigation, _wanderCost, _randomSource ? _random : null);

        // Logistics (deliver/harvest cargo) takes priority over ordinary Work/Eat/Drink/Sleep
        // decisions, but never over a critical need — matches the approved priority order.
        if (!_decider.HasCriticalNeed(stat))
        {
            if (TryBuildHarvestQueue(component, stat, out Queue<IAction> harvestQueue))
                return harvestQueue;

            if (!component.Cargo.IsEmpty)
            {
                if (TryBuildDepositQueue(component, stat, out Queue<IAction> depositQueue))
                    return depositQueue;

                return BuildFallbackIdleQueue(component, stat);
            }
        }

        NPCDecision decision = _decider.Decide(stat, npcType, component.Position, _workCost,
                sleepRecoveryPerSecond: life?.InnFatigueRecoveryPerSecond ?? 0f);
        if (decision.DestinationKey != BuildingType.None && !decision.HasLiveDestination)
            return BuildFallbackIdleQueue(component, stat);

        IInteractionProvider farmProvider = null;
        if (decision.Intent == NPCIntent.Work)
        {
            Vector3 workPosition = decision.DestinationPos;
            farmProvider = decision.Provider;
            bool hasProvider = farmProvider != null;
            bool hasWorkPosition = hasProvider && farmProvider.TryGetActionPosition(
                ActionType.Farming,
                decision.DestinationPos,
                out workPosition);

            if (!hasWorkPosition)
            {
                // Farm not registered at all in DestinationDB would be a real config error, but it
                // is effectively unreachable here: AddFarmerWorkCandidate already requires
                // TryGetDestinationPos(Farm) to succeed before the decider ever offers Work. What
                // actually reaches this branch is the farm being registered but not currently
                // interactable for Farming (empty crop, or already flipped to Harvesting) — a
                // normal state, so stay silent unless the registration itself is truly missing.
                if (!_destinationDB.TryGetDestinationPos(BuildingType.Farm, out _) && !_hasLoggedMissingFarmProvider)
                {
                    Debug.LogError("FarmerActionSelector: BuildingType.Farm is not registered in DestinationDB; falling back to Idle.");
                    _hasLoggedMissingFarmProvider = true;
                }

                decision = NPCDecision.Idle(component.Position);
                farmProvider = null;
            }
            else
            {
                decision = new NPCDecision(
                    decision.Intent,
                    decision.DestinationKey,
                    workPosition,
                    decision.RepeatCount,
                    decision.Request, decision.Destination, decision.Provider);
            }
        }

        ActionContext actionContext = BuildContext(decision, component, stat, farmProvider);
        List<IAction> rented = new List<IAction>();

        if (decision.DestinationKey != BuildingType.None)
        {
            if (!TryRentAction(ActionType.Move, BuildMoveContext(decision.DestinationPos, component, stat, decision.Intent == NPCIntent.Work), rented))
            {
                ReturnAll(rented);
                return new Queue<IAction>();
            }
        }

        ActionType actionType = ToActionType(decision.Intent);
        int repeatCount = Mathf.Max(1, decision.RepeatCount);
        for (int i = 0; i < repeatCount; ++i)
        {
            if (!TryRentAction(actionType, actionContext, rented))
            {
                ReturnAll(rented);
                return new Queue<IAction>();
            }
        }

        return new Queue<IAction>(rented);
    }

    /// <summary>
    /// One Harvest per queue build (not decision.RepeatCount): capacity boundaries are already
    /// handled by replanning after every attempt (HarvestAction RequestReplans the moment cargo
    /// stops accepting more), so there is nothing to gain from renting several at once.
    /// </summary>
    private bool TryBuildHarvestQueue(NPCComponent component, NPCStat stat, out Queue<IAction> queue)
    {
        queue = null;

        if (!TryGetHarvestDestination(component, out var provider, out Vector3 farmPos))
            return false;

        if (!provider.TryGetActionPosition(ActionType.Harvest, farmPos, out Vector3 workPos))
            return false;

        InteractionRequest request = new InteractionRequest(ActionType.Harvest, strength: 1f, cargo: component.Cargo);
        ActionContext context = new ActionContext(component, stat, workPos, _farmingActionCostInfo,
            provider: provider, request: request, requiresWorkAvailability: true);

        List<IAction> rented = new List<IAction>();
        if (!TryRentAction(ActionType.Move, BuildMoveContext(workPos, component, stat, true), rented) || !TryRentAction(ActionType.Harvest, context, rented))
        {
            ReturnAll(rented);
            return false;
        }

        queue = new Queue<IAction>(rented);
        return true;
    }

    private bool TryGetHarvestDestination(NPCComponent component, out IInteractionProvider provider, out Vector3 farmPos)
    {
        provider = null;
        farmPos = default;
        ICarriedInventory cargo = component.Cargo;
        if (cargo.IsFull || !DestinationDecider.TrySelectNearest(_destinationDB, BuildingType.Farm,
            ActionType.Harvest, component.Position, out _, out provider, out farmPos)) return false;
        // Deposit a partly filled stack before going to harvest a different output.
        return cargo.IsEmpty || !(provider is FarmWorkSite farm) ||
            (farm.CurrentDefinition && cargo.GetQuantity(farm.CurrentDefinition.OutputItemId) > 0);
    }

    private bool TryBuildDepositQueue(NPCComponent component, NPCStat stat, out Queue<IAction> queue)
    {
        queue = null;

        if (!DestinationDecider.TrySelectNearest(_destinationDB, BuildingType.Warehouse, ActionType.Deposit, component.Position,
            out _, out var provider, out Vector3 warehousePos))
            return false;

        if (!provider.TryGetActionPosition(ActionType.Deposit, warehousePos, out Vector3 depositPos))
            return false;

        InteractionRequest request = new InteractionRequest(ActionType.Deposit, cargo: component.Cargo);
        ActionContext context = new ActionContext(component, stat, depositPos, provider: provider, request: request, requiresWorkAvailability: true);

        List<IAction> rented = new List<IAction>();
        if (!TryRentAction(ActionType.Move, BuildMoveContext(depositPos, component, stat, true), rented) || !TryRentAction(ActionType.Deposit, context, rented))
        {
            ReturnAll(rented);
            return false;
        }

        queue = new Queue<IAction>(rented);
        return true;
    }


    private ActionContext BuildContext(NPCDecision decision, NPCComponent component, NPCStat stat, IInteractionProvider farmProvider)
    {
        switch (decision.Intent)
        {
            case NPCIntent.Work:
            {
                // 1f is a seam for a future Farmer skill/proficiency system.
                InteractionRequest request = new InteractionRequest(ActionType.Farming, strength: 1f);
                return new ActionContext(component, stat, decision.DestinationPos, _farmingActionCostInfo,
                    provider: farmProvider, request: request, requiresWorkAvailability: true);
            }

            case NPCIntent.Eat:
            case NPCIntent.Drink:
            {
                ActionType actionType = decision.Request.HasValue ? decision.Request.Value.Type : ToActionType(decision.Intent);
                IInteractionProvider provider = decision.Provider;
                return new ActionContext(component, stat, decision.DestinationPos, provider: provider,
                    request: decision.Request);
            }

            case NPCIntent.Sleep:
                return new ActionContext(component, stat, decision.DestinationPos);

            default:
                return new ActionContext(component, stat);
        }
    }

    private ActionContext BuildMoveContext(Vector3 destination, NPCComponent component, NPCStat stat, bool requiresWorkAvailability)
    {
        MoveRequest request = _facilityMoveMode == MoveMode.Navigation
            ? MoveRequest.Navigated(destination)
            : MoveRequest.Fixed(destination);
        return new ActionContext(component, stat, destination, moveRequest: request, navigation: _navigation, requiresWorkAvailability: requiresWorkAvailability);
    }

    private static ActionType ToActionType(NPCIntent intent)
    {
        switch (intent)
        {
            case NPCIntent.Work:
                return ActionType.Farming;
            case NPCIntent.Drink:
                return ActionType.Drink;
            case NPCIntent.Eat:
                return ActionType.Eat;
            case NPCIntent.Sleep:
                return ActionType.Sleep;
            default:
                return ActionType.Idle;
        }
    }
}
