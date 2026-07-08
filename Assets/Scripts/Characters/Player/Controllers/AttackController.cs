using UnityEngine;

public class AttackController
{
    private readonly Transform _owner;
    private readonly float _damage;
    private readonly float _attackRange;
    private readonly Animator _animator;
    private readonly LayerMask _targetMask;
    private readonly float _attackRate;

    private float _lastAttackTime;


    public AttackController(
        Transform owner,
        float damage,
        float attackRange,
        float attackRate,
        Animator animator,
        LayerMask targetMask)
    {
        _owner = owner;
        _damage = damage;
        _attackRange = attackRange;
        _attackRate = attackRate;
        _animator = animator;
        _targetMask = targetMask;
    }


    public void Attack()
    {
        if (Time.time < _lastAttackTime + _attackRate)
            return;

        _lastAttackTime = Time.time;

        if (_animator != null)
            _animator.SetTrigger("Attack");


        Collider2D[] hits = Physics2D.OverlapCircleAll(
            _owner.position,
            _attackRange,
            _targetMask
        );


        foreach (var hit in hits)
        {
            if (!hit.TryGetComponent<CharacterHitbox>(out var hitbox))
                continue;


            if (hitbox.Owner.transform == _owner)
                continue;


            hitbox.Owner.TakeDamage((int)_damage);
        }
    }
}