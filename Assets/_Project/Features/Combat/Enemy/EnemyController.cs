using System;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class EnemyController : MonoBehaviour, IDamageable
{
    [SerializeField, Min(0f)] private float maxHealth = 10f;
    [SerializeField, Min(0f)] private float moveSpeed = 1f;
    [SerializeField] private Vector3 moveDirection;

    [SerializeField] private ParticleSystem bloodHitPrefab;

    private const float RetargetInterval = 1f;
    private Transform target;
    private float timeUntilRetarget;
    public Vector3 MoveDestination { get; private set; }

    private Vector3 spawnPosition;
    private float despawnDistanceSquared;

    public event Action<float, DamageType> OnApplyDamage;
    public event Action<EnemyController> OnKilled;

    public Vector3 MoveDirection => moveDirection;
    public float MoveSpeed => moveSpeed;
    public float CurrentHealth { get; private set; }
    public EnemyState CurrentState { get; private set; } = EnemyState.Moving;
    public IMoveAction MoveAction { get; set; } = new LinearMoveAction();
    public IAttackAction AttackAction { get; set; }
    public bool IsDead => CurrentState == EnemyState.Dead;
    public bool WasDefeated { get; private set; }

    private void OnEnable()
    {
        CurrentHealth = maxHealth;
        CurrentState = EnemyState.Moving;
        WasDefeated = false;
    }

    public void Init(Transform target, float despawnDistance = 0f)
    {
        this.target = target;
        timeUntilRetarget = RetargetInterval;
        RefreshDirection();
        spawnPosition = transform.position;
        despawnDistanceSquared = despawnDistance * despawnDistance;
    }

    private void RefreshDirection()
    {
        var position = transform.position;
        var destination = target ? target.position : position;
        destination.y = position.y;
        MoveDestination = destination;
        moveDirection = (destination - position).normalized;
        if (moveDirection != Vector3.zero)
            transform.rotation = Quaternion.LookRotation(moveDirection);
    }

    private void Update()
    {
        var deltaTime = GameTime.DeltaTime;
        if (IsDead || deltaTime <= 0f)
        {
            return;
        }

        timeUntilRetarget -= deltaTime;
        if (timeUntilRetarget <= 0f)
        {
            timeUntilRetarget += RetargetInterval;
            RefreshDirection();
        }

        switch (CurrentState)
        {
            case EnemyState.Idle:
                CurrentState = EnemyState.Moving;
                break;
            case EnemyState.Moving:
                if (AttackAction?.CanExecuteAttack(this) == true)
                {
                    CurrentState = EnemyState.Attack;
                }
                else
                {
                    MoveAction?.ExecuteMove(this, deltaTime);
                    if (transform.position == MoveDestination)
                        moveDirection = Vector3.zero;
                    if (despawnDistanceSquared > 0f &&
                        (transform.position - spawnPosition).sqrMagnitude >= despawnDistanceSquared)
                        Kill(false);
                }
                break;
            case EnemyState.Attack:
                if (AttackAction?.CanExecuteAttack(this) == true)
                {
                    AttackAction.ExecuteAttack(this, deltaTime);
                }
                else
                {
                    FinishAttack();
                }
                break;
        }
    }

    public void FinishAttack()
    {
        if (CurrentState == EnemyState.Attack)
        {
            CurrentState = EnemyState.Moving;
        }
    }

    public bool TryDealDamage(float damage, DamageType damageType = DamageType.Normal)
    {
        if (IsDead || CurrentHealth <= 0f)
        {
            return false;
        }

        CurrentHealth = Mathf.Max(0f, CurrentHealth - damage);
        try
        {
            if (damage > 0f && bloodHitPrefab && TryGetComponent(out Collider body))
                Instantiate(bloodHitPrefab, body.bounds.center, Quaternion.identity);

            OnApplyDamage?.Invoke(damage, damageType);
            // TODO: Apply on-hit effects from weapon data to surviving targets.
        }
        finally
        {
            if (CurrentHealth <= 0f)
            {
                Kill(true);
            }
        }

        return true;
    }

    public void Kill()
    {
        Kill(false);
    }

    private void Kill(bool wasDefeated)
    {
        if (IsDead)
        {
            return;
        }

        CurrentHealth = 0f;
        CurrentState = EnemyState.Dead;
        WasDefeated = wasDefeated;
        gameObject.SetActive(false);
        OnKilled?.Invoke(this);
    }

    public Vector3 GetVelocity()
    {
        return moveDirection * moveSpeed;
    }
}
