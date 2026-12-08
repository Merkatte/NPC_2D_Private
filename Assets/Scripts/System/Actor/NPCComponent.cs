using UnityEngine;
using UnityEngine.Serialization;

public class NPCComponent : MonoBehaviour
{
    [System.Serializable]
    private struct RoleTool
    {
        [SerializeField] private NPCType _role;
        [SerializeField] private Sprite _sprite;
        [SerializeField] private Vector3 _localPositionOffset;
        [SerializeField] private float _localAngleOffset;
        [SerializeField] private Vector2 _gripOffset;
        public Vector3 LocalPositionOffset => _localPositionOffset;
        public float LocalAngleOffset => _localAngleOffset;
        public Vector2 GripOffset => _gripOffset;
        public NPCType Role => _role;
        public Sprite Sprite => _sprite;
    }

    private static readonly int SpeedParameterHash = Animator.StringToHash("Speed");
    private static readonly int IsInsideBuildingParameterHash = Animator.StringToHash("IsInsideBuilding");
    private static readonly int IsWorkingParameterHash = Animator.StringToHash("IsWorking");
    private static readonly int IsHammeringParameterHash = Animator.StringToHash("IsHammering");
    private static readonly int IdleStateHash = Animator.StringToHash("Idle");
    private static readonly int SpawnLandingStateHash = Animator.StringToHash("SpawnLanding");
    private const float SpawnLandingAuthoredFallDuration = 0.7f;
    private const float SpawnLandingAuthoredVisualHeight = 6f;
    private static readonly Vector3 FacingRight = new Vector3(-1, 1, 1);
    private static readonly Vector3 FacingLeft = new Vector3(1, 1, 1);

    [SerializeField] private Transform _transform;
    [SerializeField] private Animator _animator;
    [SerializeField] private GameObject _gameObject;
    [SerializeField] [FormerlySerializedAs("_guardPerception")] private CombatPerception _combatPerception;
    [SerializeField] private SpriteRenderer _toolRenderer;
    [SerializeField] private Transform _roleToolPose;
    [SerializeField] private Transform _toolVisual;
    [SerializeField] private RoleTool[] _roleTools = System.Array.Empty<RoleTool>();
    [SerializeField] private CarryVisualPresenter _carryPresenter;
    [SerializeField] private AnimationClip _spawnLandingClip;
    [SerializeField, Min(1)] private int _cargoCapacity = 10;

    // Farmer/Guard require a fully-parameterized Animator (Speed/IsInsideBuilding/IsWorking) and
    // CacheAnimatorParameters logs loudly if any is missing. Roles without art yet (e.g. Enemy)
    // leave _animator unassigned on purpose and set this false so spawning them doesn't spam errors.
    [SerializeField] private bool _requiresAnimator = true;

    private NPCStat _stat;
    private Sprite _defaultToolSprite;
    private Vector3 _defaultRoleToolPosition;
    private Quaternion _defaultRoleToolRotation;
    private Vector3 _defaultToolVisualPosition;
    private readonly CombatRuntimeState _combatRuntimeState = new CombatRuntimeState();
    private WorkerInventory _cargo;
    private bool _hasSpeedParameter;
    private bool _hasInsideBuildingParameter;
    private bool _hasIsWorkingParameter;
    private bool _hasIsHammeringParameter;
    private bool _movedThisFrame;

    public Vector3 Position => MoveRoot.position;

    // Null for roles that don't carry a combat sensor child. Callers must guard for null.
    public CombatPerception CombatPerception => _combatPerception;
    public CombatRuntimeState CombatRuntimeState => _combatRuntimeState;

    // Read-only view: callers transact through ICarriedInventory but cannot swap or clear it.
    public ICarriedInventory Cargo => _cargo;

    private Transform MoveRoot => _transform ? _transform : transform;

    void Awake()
    {
        _defaultToolSprite = _toolRenderer ? _toolRenderer.sprite : null;
        if (_roleToolPose)
        {
            _defaultRoleToolPosition = _roleToolPose.localPosition;
            _defaultRoleToolRotation = _roleToolPose.localRotation;
        }
        if (_toolVisual) _defaultToolVisualPosition = _toolVisual.localPosition;
        _cargo = new WorkerInventory(_cargoCapacity, SetCarryVisible);
        CacheAnimatorParameters();

        if (_carryPresenter)
        {
            _carryPresenter.ResetImmediate();
        }
    }

    void LateUpdate()
    {
        if (_animator && _hasSpeedParameter)
        {
            float speed = _movedThisFrame && _stat != null
                ? Mathf.Max(0f, _stat.GetMoveSpeed)
                : 0f;
            _animator.SetFloat(SpeedParameterHash, speed);
        }

        _movedThisFrame = false;
    }

    public void Init(NPCStat stat)
    {
        _stat = stat;
        ResetAnimationState();
    }

    /// <summary>
    /// Clears per-NPC runtime state before pool reuse or re-Init.
    /// </summary>
    public void ResetRuntimeState()
    {
        if (_toolRenderer)
        {
            _toolRenderer.sprite = _defaultToolSprite;
            SetToolVisible(false);
        }
        ApplyToolPose(default);
        _combatRuntimeState.ClearTarget();
        _cargo.Clear();

        // Clear() may have just kicked off a Hide motion via the carry callback below — snap it
        // back to Hidden immediately so pool reuse never plays a departing NPC's exit animation.
        if (_carryPresenter)
        {
            _carryPresenter.ResetImmediate();
        }

        _movedThisFrame = false;
        ResetAnimationState();
    }

    public void Move(Vector3 direction)
    {
        if (_stat == null)
        {
            return;
        }

        Vector3 displacement = direction * (_stat.GetMoveSpeed * Time.deltaTime);
        MoveRoot.position += displacement;
        _movedThisFrame |= displacement.sqrMagnitude > 0f;
    }

    public void Flip(bool isLeft)
    {
        _transform.localScale = isLeft ? FacingLeft : FacingRight;
    }

    public void SetInsideBuilding(bool isInsideBuilding)
    {
        if (_animator && _hasInsideBuildingParameter)
        {
            _animator.SetBool(IsInsideBuildingParameterHash, isInsideBuilding);
        }
    }

    public void SetWorking(bool isWorking)
    {
        if (_animator && _hasIsWorkingParameter)
        {
            _animator.SetBool(IsWorkingParameterHash, isWorking);
        }
    }

    public void ApplyRoleTool(NPCType role)
    {
        if (_animator && _hasIsHammeringParameter)
        {
            _animator.SetBool(IsHammeringParameterHash, role == NPCType.Builder);
        }
        ApplyToolPose(default);
        if (!_toolRenderer)
            return;
        // Unconfigured older prefabs retain their original Farmer tool.
        Sprite sprite = role == NPCType.Farmer ? _defaultToolSprite : null;
        foreach (RoleTool tool in _roleTools)
        {
            if (tool.Role != role)
                continue;
            sprite = tool.Sprite;
            ApplyToolPose(tool);
            break;
        }
        _toolRenderer.sprite = sprite;
        SetToolVisible(sprite != null);
    }

    private void ApplyToolPose(RoleTool tool)
    {
        // Static role offsets never write the Animator's Tool or combat's SwordMotion.
        if (_roleToolPose)
        {
            _roleToolPose.localPosition = _defaultRoleToolPosition + tool.LocalPositionOffset;
            _roleToolPose.localRotation = _defaultRoleToolRotation * Quaternion.Euler(0f, 0f, tool.LocalAngleOffset);
        }
        if (_toolVisual)
            _toolVisual.localPosition = _defaultToolVisualPosition - (Vector3)tool.GripOffset;
    }

    public void SetToolVisible(bool isVisible)
    {
        if (_toolRenderer)
        {
            _toolRenderer.gameObject.SetActive(isVisible);
        }
    }

    public float PlaySpawnLanding(float fallDuration, out float visualDropHeight)
    {
        visualDropHeight = 0f;
        if (!_animator || !_animator.isActiveAndEnabled || !_spawnLandingClip)
        {
            return 0f;
        }

        // The impact key is authored at 0.7 seconds; keep it aligned with the world drop.
        _animator.speed = SpawnLandingAuthoredFallDuration / Mathf.Max(fallDuration, 0.01f);
        _animator.Play(SpawnLandingStateHash, 0, 0f);
        _animator.Update(0f);
        visualDropHeight = SpawnLandingAuthoredVisualHeight;
        return _spawnLandingClip.length / _animator.speed;
    }

    public void EnableObject(bool isEnable)
    {
        _gameObject.SetActive(isEnable);
    }

    // The sole place _carryPresenter is driven — WorkerInventory decides *when* to show the
    // basket (empty/non-empty), NPCComponent (the presentation adapter) forwards that to the
    // presenter, which owns the actual Animator playback and repeat-call guard.
    private void SetCarryVisible(bool visible)
    {
        if (_carryPresenter)
        {
            _carryPresenter.SetVisible(visible);
        }
    }

    private void CacheAnimatorParameters()
    {
        if (!_animator)
        {
            if (_requiresAnimator)
            {
                Debug.LogError("NPCComponent is missing its Animator reference.", this);
            }
            return;
        }

        foreach (AnimatorControllerParameter parameter in _animator.parameters)
        {
            if (parameter.nameHash == SpeedParameterHash && parameter.type == AnimatorControllerParameterType.Float)
            {
                _hasSpeedParameter = true;
            }
            else if (parameter.nameHash == IsInsideBuildingParameterHash && parameter.type == AnimatorControllerParameterType.Bool)
            {
                _hasInsideBuildingParameter = true;
            }
            else if (parameter.nameHash == IsWorkingParameterHash && parameter.type == AnimatorControllerParameterType.Bool)
            {
                _hasIsWorkingParameter = true;
            }
            else if (parameter.nameHash == IsHammeringParameterHash && parameter.type == AnimatorControllerParameterType.Bool)
            {
                _hasIsHammeringParameter = true;
            }
        }

        if (!_requiresAnimator)
        {
            return;
        }

        if (!_hasSpeedParameter)
        {
            Debug.LogError("NPCComponent Animator is missing the Speed float parameter.", this);
        }

        if (!_hasInsideBuildingParameter)
        {
            Debug.LogError("NPCComponent Animator is missing the IsInsideBuilding bool parameter.", this);
        }

        if (!_hasIsWorkingParameter)
        {
            Debug.LogError("NPCComponent Animator is missing the IsWorking bool parameter.", this);
        }
    }

    private void ResetAnimationState()
    {
        if (!_animator)
        {
            return;
        }

        _animator.speed = 1f;

        if (_hasSpeedParameter)
        {
            _animator.SetFloat(SpeedParameterHash, 0f);
        }

        if (_hasInsideBuildingParameter)
        {
            _animator.SetBool(IsInsideBuildingParameterHash, false);
        }

        if (_hasIsWorkingParameter)
        {
            _animator.SetBool(IsWorkingParameterHash, false);
        }

        if (_hasIsHammeringParameter)
        {
            _animator.SetBool(IsHammeringParameterHash, false);
        }

        if (_animator.isActiveAndEnabled)
        {
            _animator.Play(IdleStateHash, 0, 0f);
        }
    }
}
