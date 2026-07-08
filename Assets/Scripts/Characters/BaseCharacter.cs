using System;
using UnityEngine;

public abstract class BaseCharacter : MonoBehaviour
{
    protected ICharacterController characterController;
    [SerializeField] protected Animator _animator;
    [SerializeField] protected Rigidbody2D _rigidbody;
    [SerializeField] protected SpriteRenderer _spriteRenderer;

    public event Action<float, float> OnHealthChanged;
    public event Action OnDied;

    public float     MaxHealth { get; private set; }
    public float CurrentHealth { get; private set; }

    public float ViewRadius { get; private set; }
    public float MoveSpeed { get; private set; }
    public float DamageValue { get; private set; }

    public float AttackCooldown { get; private set; }

    public float LastAttackTime = -Mathf.Infinity;

    public virtual void Init(float maxHealth, float viewRadius, float moveSpeed, float damageValue, float attackRate)
    {
        MaxHealth = maxHealth;
        CurrentHealth = maxHealth;

        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);

        ViewRadius = viewRadius;
        MoveSpeed = moveSpeed;
        DamageValue = damageValue;
        AttackCooldown = attackRate;


    }

    public abstract void Move();
    public abstract void Attack();

    public bool CanAttack()
    {
        return Time.time >= LastAttackTime + AttackCooldown;
    }

    public void PerformAttack()
    {
        LastAttackTime = Time.time;
        Attack();
    }

    public virtual void TakeDamage(float damage)
    {
        if (damage <= 0) return;

        CurrentHealth -= damage;
        _animator.SetTrigger("Hit");
        
        CurrentHealth = Mathf.Clamp(CurrentHealth, 0, MaxHealth);
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);

        if (CurrentHealth <= 0)
        {
            Die();
        }
    }

    public virtual void Heal(float amount)
    {
        if (amount <= 0) return;

        CurrentHealth += amount;
        CurrentHealth = Mathf.Clamp(CurrentHealth, 0, MaxHealth);
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    protected virtual void Die()
    {
        OnDied?.Invoke();
        Time.timeScale = 0f;
        _animator.SetBool("isDeath", true);
    }
    
}
