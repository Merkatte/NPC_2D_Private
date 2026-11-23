using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

public sealed class SeedNurseryPopup : PopBase
{
    [SerializeField] private LocalizeText _statusText;
    [SerializeField] private Button _farmButton;
    [SerializeField] private Button _cropButton;
    [SerializeField] private Button _assignButton;
    [SerializeField] private Button _releaseButton;
    [SerializeField] private Button _closeButton;

    private readonly List<FarmWorkSite> _farms = new List<FarmWorkSite>();
    private SeedNurseryFacility _source;
    private FarmWorkSite _selectedFarm;
    private int _cropIndex;
    private float _nextRefresh;

    internal override bool TryBindSource(IClickPopupSource source)
    {
        if (!(source is SeedNurseryFacility nursery) || !nursery || !nursery.TryGetClickPopup(out _)) return false;
        if (!_statusText || !_farmButton || !_cropButton || !_assignButton || !_releaseButton || !_closeButton)
        {
            Debug.LogError($"SeedNurseryPopup '{name}' needs a status text and all five control buttons.", this);
            return false;
        }
        _source = nursery;
        _selectedFarm = nursery.Farm;
        _cropIndex = 0;
        for (int i = 0; i < nursery.Crops.Count; ++i)
            if (nursery.Crops[i] == nursery.NextCrop) _cropIndex = i;
        Refresh();
        return true;
    }

    private void OnEnable()
    {
        if (_farmButton) _farmButton.onClick.AddListener(NextFarm);
        if (_cropButton) _cropButton.onClick.AddListener(NextCrop);
        if (_assignButton) _assignButton.onClick.AddListener(Assign);
        if (_releaseButton) _releaseButton.onClick.AddListener(Release);
        if (_closeButton) _closeButton.onClick.AddListener(RequestClose);
    }

    private void OnDisable()
    {
        if (_farmButton) _farmButton.onClick.RemoveListener(NextFarm);
        if (_cropButton) _cropButton.onClick.RemoveListener(NextCrop);
        if (_assignButton) _assignButton.onClick.RemoveListener(Assign);
        if (_releaseButton) _releaseButton.onClick.RemoveListener(Release);
        if (_closeButton) _closeButton.onClick.RemoveListener(RequestClose);
        ClearSource();
    }

    protected override void OnBeforeClose() => ClearSource();

    private void ClearSource()
    {
        _source = null;
        _selectedFarm = null;
        _farms.Clear();
    }

    private void Update()
    {
        if (!ReferenceEquals(_source, null) && Time.unscaledTime >= _nextRefresh) Refresh();
    }

    private void NextFarm()
    {
        if (_farms.Count > 0)
            _selectedFarm = _farms[(_farms.IndexOf(_selectedFarm) + 1) % _farms.Count];
        Refresh();
    }

    private void NextCrop()
    {
        if (_source && _source.Crops.Count > 0) _cropIndex = (_cropIndex + 1) % _source.Crops.Count;
        Refresh();
    }

    private void Assign()
    {
        if (_source && _selectedFarm && _cropIndex < _source.Crops.Count)
            _source.TryAssign(_selectedFarm, _source.Crops[_cropIndex]);
        Refresh();
    }

    private void Release()
    {
        if (_source) _source.TryRelease();
        Refresh();
    }

    private void Refresh()
    {
        if (!_source || !_source.TryGetClickPopup(out _))
        {
            RequestClose();
            return;
        }
        _nextRefresh = Time.unscaledTime + 0.25f;
        _source.CollectFarms(_farms);
        if (!_farms.Contains(_selectedFarm)) _selectedFarm = _farms.Count > 0 ? _farms[0] : null;
        _farmButton.interactable = _farms.Count > 1;
        _cropButton.interactable = _selectedFarm && _source.Crops.Count > 1;
        _releaseButton.interactable = _source.Farm;
        if (!_selectedFarm || _source.Crops.Count == 0)
        {
            _statusText.SetFormattedKey(LocalizeKey.NurseryNoFarm);
            _assignButton.interactable = false;
            return;
        }

        FarmProductionDefinition crop = _source.Crops[_cropIndex];
        int cost = _source.GetSeedCost(_selectedFarm, crop);
        int stock = _source.GetSeedStock(crop);
        bool alreadyAssigned = _selectedFarm == _source.Farm && crop == _source.NextCrop && _selectedFarm.HasCrop;
        _assignButton.interactable = !alreadyAssigned && stock >= cost;
        string details = Format(LocalizeKey.NurserySeedCost, cost, stock);
        if (stock < cost) details += " · " + Format(LocalizeKey.NurserySeedShortage);
        if (_source.Farm)
        {
            details += "\n" + Format(LocalizeKey.NurseryManaged, FarmLabel(_source.Farm), _source.NextCrop.DisplayName);
            LocalizeKey state = !_source.Farm.HasCrop ? LocalizeKey.NurseryResume :
                _source.HasReservedSeeds ? LocalizeKey.NurseryReserved : LocalizeKey.NurseryRepeat;
            details += " · " + Format(state);
        }
        else details += "\n" + Format(LocalizeKey.NurseryUnassigned);

        string current = _selectedFarm.CurrentDefinition ? _selectedFarm.CurrentDefinition.DisplayName :
            Format(LocalizeKey.NurseryNone);
        _statusText.SetFormattedKey(LocalizeKey.NurseryStatus, FarmLabel(_selectedFarm), current, crop.DisplayName, details);
    }

    private string FarmLabel(FarmWorkSite farm)
    {
        Vector3 position = farm.transform.position;
        return Format(LocalizeKey.NurseryFarmLabel, _farms.IndexOf(farm) + 1,
            position.x.ToString("0.#", CultureInfo.InvariantCulture), position.y.ToString("0.#", CultureInfo.InvariantCulture));
    }

    private static string Format(LocalizeKey key, params object[] arguments)
    {
        LocalizeManager localization = LocalizeManager.Instance;
        string format = localization ? localization.GetText(key) : key.ToString();
        return string.Format(CultureInfo.InvariantCulture, format, arguments);
    }
}
