using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : BaseCharacter
{
    [SerializeField] private InputActionReference _moveActionReference;
    [SerializeField] private InputActionReference _attackActionReference;


    public Inventory Inventory = new(10);
    
    private MovementController _movementController;
    private AttackController _attackController;

    public override void Init(float maxHealth, float viewRadius, float moveSpeed, float damageValue, float attackRate)
    {
        Debug.Log("Initializing PlayerController with inventory and movement controller");
        base.Init(maxHealth, viewRadius, moveSpeed, damageValue, attackRate);
        InitMovementController();
        InitAttackController();
    }

    public void Update()
    {
        var moveInput = _moveActionReference.action.ReadValue<Vector2>();
        _movementController.SetMoveInput(moveInput);

        if (_attackActionReference.action.WasPressedThisFrame())
        {
            Attack();
        }

        HandleInventoryInput();
    }

    public void FixedUpdate()
    {
        Move();
    }

    public override void Attack()
    {
        _attackController.Attack();

    }

    public override void Move()
    {
        _movementController.Move();
    }

    public void OnEnable()
    {
        if (_movementController == null )
        {
            InitMovementController();
        }
        _moveActionReference.action.Enable();
        _attackActionReference.action.Enable();
    }

    public void OnDisable()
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
