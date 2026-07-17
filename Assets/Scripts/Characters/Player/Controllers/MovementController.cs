using UnityEngine;

public class MovementController
{
    private Rigidbody2D _rigidbody2d;
    private Animator _animator;
    private SpriteRenderer _spriteRenderer;

    private float _speed = 0;
    private Vector2 _moveInput;

    private float _lastMoveTime = -999f;
    private const float MoveStopDelay = 0.05f;

    public Vector2 FacingDirection { get; private set; } = Vector2.down;

    public MovementController(MovementControllerSettings settings)
    {
        _rigidbody2d = settings.Rigidbody;
        _animator = settings.Animator;
        _spriteRenderer = settings.SpriteRenderer;
        _speed = settings.Speed;
    }

    public void SetMoveInput(Vector2 moveInput)
    {
        _moveInput = moveInput;

        if (_moveInput.sqrMagnitude > 0.01f)
        {
            _lastMoveTime = Time.time;
            FacingDirection = _moveInput.normalized;
        }

        UpdateAnimation();
    }

    public void Move()
    {
        _rigidbody2d.MovePosition(_rigidbody2d.position + _moveInput.normalized * _speed * Time.fixedDeltaTime);
    }

    private void UpdateAnimation()
    {
        bool isMoving =
            _moveInput.sqrMagnitude > 0.01f ||
            Time.time - _lastMoveTime < MoveStopDelay;

        _animator.SetBool("isMove", isMoving);

        if (_moveInput.sqrMagnitude <= 0.01f)
            return;

        _animator.SetFloat("MoveInputX", _moveInput.x);
        _animator.SetFloat("MoveInputY", _moveInput.y);
    }
    
}

public class MovementControllerSettings
{
    public Rigidbody2D Rigidbody { get; set; }
    public Animator Animator { get; set; }
    public SpriteRenderer SpriteRenderer { get; set; }
    public float Speed { get; set; }
}