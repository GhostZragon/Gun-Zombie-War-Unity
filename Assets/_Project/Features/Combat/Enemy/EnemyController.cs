using System;
using UnityEngine;
using UnityEngine.AI;

[DisallowMultipleComponent]
public sealed class EnemyController : MonoBehaviour, IDamageable
{
    [SerializeField] private EnemyData data;
    [SerializeField] private ParticleSystem bloodHitPrefab;
    [SerializeField] private Animator animator;
    // TODO: Handle by manager
    public Transform target;
    public Transform[] waypoints;

    [SerializeField, Min(0.01f)] private float knockbackDuration = 0.12f;
    private HitReactionState hitReaction;

    private Collider body;
    private NavMeshAgent agent;
    private Vector3 spawnPosition;
    private float despawnDistanceSquared;
    [SerializeField, Min(0.1f)] private float stepDistance = 0.95f;
    private float stepProgress;
    private Vector3 lastStepPosition;

    public EnemyData Data => data;
    public PlayerHealthController TargetHealth { get; private set; }
    public StateMachine Machine { get; } = new StateMachine();
    public IEnemyMover Mover { get; private set; }
    [SerializeField, Range(0f, 1f)] private float hitTime = 0.3f;
    public float HitTime => hitTime;
    public EnemyAnimator Visuals { get; private set; }
    public PatrolState Patrol { get; private set; }
    public ChaseState Chase { get; private set; }
    public AttackState Attack { get; private set; }
    public EnemyShaderController ShaderController { get; private set; }
    public RagdollController Ragdoll { get; private set; }
    public DeadState Dead { get; private set; }
    public float CurrentHealth { get; private set; }
    public bool IsDead => Machine.Current == Dead;
    public bool WasDefeated { get; private set; }

    public event Action<float, DamageType> OnApplyDamage;
    public event Action<EnemyController> OnKilled;

    private void Awake()
    {
        body = GetComponent<Collider>();
        agent = GetComponent<NavMeshAgent>();
        Mover = GetComponent<IEnemyMover>();
        if (Mover == null)
            Mover = agent ? new NavMeshEnemyMover(agent) : new LinearEnemyMover(transform);
        Visuals = new EnemyAnimator(animator);
        Patrol = new PatrolState(this);
        Chase = new ChaseState(this);
        Attack = new AttackState(this);
        hitReaction = new HitReactionState(this);
        Dead = new DeadState(this);
        ShaderController = GetComponent<EnemyShaderController>();
        Ragdoll = GetComponentInChildren<RagdollController>();
    }

    private void OnEnable()
    {
        if (!data)
        {
            Debug.LogError("EnemyData is missing", this);
            enabled = false;
            return;
        }
        CurrentHealth = data.BaseHp;
        WasDefeated = false;
        lastStepPosition = transform.position;
        stepProgress = 0f;
        if (body) body.enabled = true;
        if (agent) agent.enabled = true;
        TargetHealth = target ? target.GetComponentInParent<PlayerHealthController>() : null;
        Visuals.Reset();
        Mover.Init(data.BaseMoveSpeed);
        Patrol.Reset();
        Machine.ChangeState(Patrol);
    }

    public void Init(Transform target, float despawnDistance = 0f)
    {
        Ragdoll?.ResetRagdoll();
        this.target = target;
        TargetHealth = target ? target.GetComponentInParent<PlayerHealthController>() : null;
        spawnPosition = transform.position;
        despawnDistanceSquared = despawnDistance * despawnDistance;
    }

    private void Update()
    {
        if (!IsDead && despawnDistanceSquared > 0f &&
            (transform.position - spawnPosition).sqrMagnitude >= despawnDistanceSquared)
        {
            Kill();
            return;
        }

        Machine.Tick();
        TickFootsteps();
        if (!IsDead) Visuals.SetMoving(Mover.Velocity.sqrMagnitude > 0.001f);
    }

    private void TickFootsteps()
    {
        Vector3 travel = transform.position - lastStepPosition;
        lastStepPosition = transform.position;
        if (GameTime.DeltaTime <= 0f || (Machine.Current != Patrol && Machine.Current != Chase))
            return;
        travel.y = 0f;
        float stride = Mathf.Max(0.1f, stepDistance);
        if (travel.sqrMagnitude > stride * stride) return;
        stepProgress += travel.magnitude;
        if (stepProgress < stride) return;
        stepProgress -= stride;

        if (DistanceToTarget() <= 8f && AudioController.Instance)
            AudioController.Instance.PlayEnemyFootstep(transform.position);
    }

    public float DistanceToTarget()
    {
        if (!target || (TargetHealth && TargetHealth.IsDead))
        {
            return float.PositiveInfinity;
        }
        Vector3 offset = target.position - transform.position;

        if (agent != null && Mathf.Abs(offset.y) > agent.height)
        {
            return float.PositiveInfinity;
        }
        offset.y = 0f;
        return offset.magnitude;
    }

    public bool CanAttack()
    {
        return TargetHealth != null && data.BaseAttackSpeed > 0f 
            && DistanceToTarget() <= data.BaseAttackRange 
            && (!agent || !agent.isOnNavMesh || !agent.Raycast(target.position, out _));
    }

    public void TakeDamage(float amount) => TryDealDamage(DamageFactory.Create(amount));

    public bool TryDealDamage(DamageData damage)
    {
        if (IsDead || CurrentHealth <= 0f || damage.Amount <= 0f)
        {
            Debug.Log("Enemy is dead, cannot deal damage", gameObject);
            return false;
        }
        CurrentHealth = Mathf.Max(0f, CurrentHealth - damage.Amount);
        if (bloodHitPrefab != null && body != null)
        {
            var spray = damage.Direction + Vector3.up * 0.35f;
            var rotation = Vector3.Cross(spray, Vector3.up).sqrMagnitude > 0.0001f
                ? Quaternion.LookRotation(spray)
                : Quaternion.Euler(-90f, 0f, 0f);
            Instantiate(bloodHitPrefab, body.bounds.center, rotation);
        }

        if (CurrentHealth <= 0f)
        {
            Vector3 lastVelocity = GetVelocity();
            WasDefeated = true;
            Machine.ChangeState(Dead);
            // disable moving and collider
            if (body) body.enabled = false;
            if (agent) agent.enabled = false;

            PlayDeath(lastVelocity, damage);
        }
        else
        {
            // TODO: Route explosion hits to a ragdoll state with get-up recovery.
            hitReaction.React(damage, knockbackDuration);
        }
        OnApplyDamage?.Invoke(damage.Amount, damage.DamageType);
        return true;
    }

    private void PlayDeath(Vector3 velocity, DamageData damage)
    {
        Vector3 impulse = damage.Direction.normalized * 15f + Vector3.up * 4f;

        Ragdoll.EnableRagdoll(velocity);
        DamageType damageType = damage.DamageType;
        switch (damageType)
        {
            case DamageType.Normal:
            case DamageType.Bullet:
            case DamageType.Critical:
                Ragdoll.AddImpact(damage.HitPoint, impulse);
                break;
            case DamageType.Explosion:
                Ragdoll.AddExplosion(damage.HitPoint, 15,5f);
                break;
            default:
                break;
        }
    }

    public void Kill()
    {
        if (IsDead) return;
        CurrentHealth = 0f;
        Machine.ChangeState(Dead);
        Despawn();
    }

    internal void Despawn()
    {
        gameObject.SetActive(false);
        if (OnKilled != null) OnKilled(this);
        else Destroy(gameObject);
    }

    public Vector3 GetVelocity() => Mover.Velocity;
}
