using System.Collections.Generic;
using UnityEngine;

/// <summary>Owns one field assignment and seed stock paid for its next planting.</summary>
public sealed class SeedNurseryFacility : MonoBehaviour, IClickPopupSource
{
    private ResourceManager _resources;
    private CropCatalog _crops;
    private DestinationDB _destinations;
    private FarmWorkSite _farm;
    private FarmProductionDefinition _nextCrop;
    private int _reservedSeeds;

    public FarmWorkSite Farm => _farm;
    public FarmProductionDefinition NextCrop => _nextCrop;
    public bool HasReservedSeeds => _reservedSeeds > 0;
    public IReadOnlyList<FarmProductionDefinition> Crops => _crops.Definitions;

    internal void Configure(ResourceManager resources, CropCatalog crops, DestinationDB destinations)
    {
        _resources = resources;
        _crops = crops;
        _destinations = destinations;
    }

    public bool TryGetClickPopup(out PopupType popupType)
    {
        bool available = isActiveAndEnabled && _resources && _resources.isActiveAndEnabled && _crops && _destinations;
        popupType = available ? PopupType.SeedNursery : PopupType.None;
        return available;
    }

    public void CollectFarms(List<FarmWorkSite> farms)
    {
        farms.Clear();
        if (!TryGetClickPopup(out _)) return;
        foreach (DestinationInfo entry in _destinations.GetCandidates(BuildingType.Farm))
        {
            FarmWorkSite farm = GetFarm(entry);
            if (farm && !farms.Contains(farm)) farms.Add(farm);
        }
    }

    private FarmWorkSite GetFarm(DestinationInfo entry)
    {
        if (entry == null || !entry.DestinationLoc ||
            !_destinations.TryGetRegisteredInteractionProvider(entry, ActionType.Farming, out var provider))
            return null;
        FarmWorkSite farm = provider as FarmWorkSite;
        return farm && farm.isActiveAndEnabled && farm.TryInitialize(out _) ? farm : null;
    }

    private bool IsCandidate(FarmWorkSite farm)
    {
        if (!farm || !farm.CanManageWith(this)) return false;
        foreach (DestinationInfo entry in _destinations.GetCandidates(BuildingType.Farm))
            if (GetFarm(entry) == farm) return true;
        return false;
    }

    public int GetSeedStock(FarmProductionDefinition crop) => _resources.GetQuantity(crop.SeedItemId);

    // A reservation for this same seed can follow a new field; exchange only the difference.
    public int GetSeedCost(FarmWorkSite farm, FarmProductionDefinition crop)
    {
        int required = farm.CurrentDefinition == crop ? 0 : crop.SeedsPerPlant;
        int reusable = _nextCrop == crop ? _reservedSeeds : 0;
        return Mathf.Max(0, required - reusable);
    }

    public bool TryAssign(FarmWorkSite farm, FarmProductionDefinition crop)
    {
        if (Time.timeScale <= 0f || !TryGetClickPopup(out _) || !IsCandidate(farm) || !crop || !crop.IsValid ||
            !_crops.TryGetDefinition(crop.CropId, out var catalogCrop) || catalogCrop != crop)
            return false;
        if (_farm == farm && _nextCrop == crop && farm.HasCrop) return true;

        int required = farm.CurrentDefinition == crop ? 0 : crop.SeedsPerPlant;
        int reused = _nextCrop == crop ? Mathf.Min(required, _reservedSeeds) : 0;
        var debits = new Dictionary<int, int>();
        var credits = new Dictionary<int, int>();
        if (required > reused) debits.Add(crop.SeedItemId, required - reused);
        if (_reservedSeeds > reused) credits.Add(_nextCrop.SeedItemId, _reservedSeeds - reused);
        using (_resources.DeferNotifications())
        {
            if (!_resources.TryExchange(debits, credits)) return false;
            if (_farm) _farm.EndNurseryPlan(this);
            _farm = farm;
            _nextCrop = crop;
            _reservedSeeds = farm.HasCrop ? required : 0;
            farm.BeginNurseryPlan(this, _resources, crop);
            return true;
        }
    }

    public bool TryRelease() => Time.timeScale > 0f && Release();

    private bool Release()
    {
        if (!_farm && _reservedSeeds == 0) return true;
        if (!_resources) return false;
        using (_resources.DeferNotifications())
        {
            if (_reservedSeeds > 0 && !_resources.TryRefund(
                new Dictionary<int, int> { { _nextCrop.SeedItemId, _reservedSeeds } })) return false;
            if (_farm) _farm.EndNurseryPlan(this);
            _reservedSeeds = 0;
            _nextCrop = null;
            _farm = null;
            return true;
        }
    }

    internal void RemoveField(FarmWorkSite farm)
    {
        if (_farm == farm) Release();
    }

    internal FarmProductionDefinition ConsumeNextPlanting(FarmWorkSite farm, int retainedProduce)
    {
        if (_farm != farm || !_nextCrop) return null;
        if (_reservedSeeds == 0 && (farm.CurrentDefinition != _nextCrop || retainedProduce < _nextCrop.ProducePerPlant))
            return null;
        _reservedSeeds = 0;
        return _nextCrop;
    }

    private void OnDisable() => Release();
}
