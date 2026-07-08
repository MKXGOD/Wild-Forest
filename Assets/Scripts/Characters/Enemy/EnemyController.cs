using Unity.Mathematics;
using UnityEngine;

public class EnemyController : BaseCharacter
{
    private Transform target;
    private const float AttackDistance = 1f;
    private bool canSeeTarget;

    private AttackController _attackController;

    public void SetTarget(Transform target)
    {
        this.target = target;
    }

    public override void Init(
        float maxHealth,
        float viewRadius,
        float moveSpeed,
        float damageValue,
        float attackRate)
    {
        base.Init(
            maxHealth,
            viewRadius,
            moveSpeed,
            damageValue,
            attackRate
        );

        InitAttackController();
    }

    private void Update()
    {
        if (target == null)
            return;

        float distance = Vector2.Distance(
            transform.position,
            target.position);

        canSeeTarget = distance <= ViewRadius;

        if (distance <= AttackDistance && CanAttack())
        {
            PerformAttack();
        }
    }

    private void FixedUpdate()
    {
        Move();
    }

    public override void Move()
    {
        if (target == null)
            return;

        float distance = Vector2.Distance(
            transform.position,
            target.position);

        if (!canSeeTarget)
            return;

        if (distance <= AttackDistance)
            return;

        Vector2 direction =
            ((Vector2)target.position - _rigidbody.position).normalized;

        _rigidbody.MovePosition(
            _rigidbody.position +
            direction * MoveSpeed * Time.fixedDeltaTime);
    }

    public override void Attack()
    {
        _attackController.Attack();
    }

    private void InitAttackController()
    {
        _attackController = new AttackController(
            transform,
            DamageValue,
            AttackDistance,
            AttackCooldown,
            _animator,
            LayerMask.GetMask("Hitbox")
        );
    }
}