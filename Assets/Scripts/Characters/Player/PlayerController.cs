using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : BaseCharacter
{
    [SerializeField] private InputActionReference _moveActionReference;
    [SerializeField] private InputActionReference _attackActionReference;

    [Header("Temperature")]
    [SerializeField] private float _maxTemperature = 100f;
    [SerializeField] private float _minTemperature = 0f;
    [SerializeField] private float _initialTemperature = 100f;
    [SerializeField] private float _morningWarmingRate = 1.0f;
    [SerializeField] private float _dayWarmingRate = 1.5f;
    [SerializeField] private float _eveningCoolingRate = 1f;
    [SerializeField] private float _nightCoolingRate = 2.3f;
    [SerializeField] private float _freezeDamagePerSecond = 1f;


    public Inventory Inventory = new(10);

    public event Action<float> OnTemperatureChanged;

    private MovementController _movementController;
    private AttackController _attackController;
    private TemperatureController _temperatureController;
    private BuildingPlacementController _buildingPlacementController;

    public BuildingPlacementController BuildingPlacementController => _buildingPlacementController;

    public override void Init(float maxHealth, float viewRadius, float moveSpeed, float damageValue, float attackRate)
    {
        Debug.Log("Initializing PlayerController with inventory and movement controller");
        base.Init(maxHealth, viewRadius, moveSpeed, damageValue, attackRate);
        InitMovementController();
        InitAttackController();
        InitTemperatureController();
        InitBuildingPlacementController();
    }

    private void Update()
    {
        var moveInput = _moveActionReference.action.ReadValue<Vector2>();
        _movementController.SetMoveInput(moveInput);

        if (_attackActionReference.action.WasPressedThisFrame())
        {
            Attack();
        }

        HandleInventoryInput();

        _buildingPlacementController.Tick();

        _temperatureController.Tick(Time.deltaTime);
        if (_temperatureController.IsFreezing)
        {
            TakeDamage(_temperatureController.FreezeDamagePerSecond * Time.deltaTime);
        }
    }

    private void FixedUpdate()
    {
        Move();
    }

    public void SetDayPart(DayPart part)
    {
        _temperatureController.SetDayPart(part);
    }

    public void AddHeat(float amount)
    {
        _temperatureController.AddHeat(amount);
    }


    public override void Attack()
    {
        _attackController.Attack();

    }

    public override void Move()
    {
        _movementController.Move();
    }

    private void OnEnable()
    {
        if (_movementController == null )
        {
            InitMovementController();
        }
        if (_buildingPlacementController == null)
        {
            InitBuildingPlacementController();
        }
        _moveActionReference.action.Enable();
        _attackActionReference.action.Enable();
    }

    private void OnDisable()
    {
        if (_movementController == null) return;
        _moveActionReference.action.Disable();
        _attackActionReference.action.Disable();
    }

    private void InitMovementController()
    {
        var settings = new MovementControllerSettings
        {
            Rigidbody = _rigidbody,
            Animator = _animator,
            SpriteRenderer = _spriteRenderer,
            Speed = MoveSpeed
        };
            
        _movementController = new MovementController(settings);
    }

    private void InitBuildingPlacementController()
    {
        _buildingPlacementController = new BuildingPlacementController(transform, () => _movementController.FacingDirection);
    }

    private void InitAttackController()
    {
        _attackController = new AttackController(
            transform,
            DamageValue,
            1.5f,
            AttackCooldown,
            _animator,
            LayerMask.GetMask("Hitbox")
        );
    }

    private void InitTemperatureController()
    {
        var settings = new TemperatureControllerSettings
        {
            MaxTemperature = _maxTemperature,
            MinTemperature = _minTemperature,
            InitialTemperature = _initialTemperature,
            MorningWarmingRate = _morningWarmingRate,
            DayWarmingRate = _dayWarmingRate,
            EveningCoolingRate = _eveningCoolingRate,
            NightCoolingRate = _nightCoolingRate,
            FreezeDamagePerSecond = _freezeDamagePerSecond
        };

        _temperatureController = new TemperatureController(settings);
        _temperatureController.OnTemperatureChanged += HandleTemperatureChanged;
    }

    private void HandleTemperatureChanged(float temperature)
    {
        OnTemperatureChanged?.Invoke(temperature);
    }

    // Для тестов
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 1.2f);
    }

    private void HandleInventoryInput()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
            UseInventorySlot(0);

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
            UseInventorySlot(1);

        if (Keyboard.current.digit3Key.wasPressedThisFrame)
            UseInventorySlot(2);

        if (Keyboard.current.digit4Key.wasPressedThisFrame)
            UseInventorySlot(3);

        if (Keyboard.current.digit5Key.wasPressedThisFrame)
            UseInventorySlot(4);

        if (Keyboard.current.digit6Key.wasPressedThisFrame)
            UseInventorySlot(5);

        if (Keyboard.current.digit7Key.wasPressedThisFrame)
            UseInventorySlot(6);

        if (Keyboard.current.digit8Key.wasPressedThisFrame)
            UseInventorySlot(7);

        if (Keyboard.current.digit9Key.wasPressedThisFrame)
            UseInventorySlot(8);
    }

    private void UseInventorySlot(int index)
    {
        Inventory.UseItem(index, this);
    }
}
