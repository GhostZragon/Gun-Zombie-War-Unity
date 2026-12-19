using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;

public sealed class PatrolState : IState
{
    private readonly EnemyController e;
    private int index;
    public PatrolState(EnemyController enemy) => e = enemy;
    public void Enter() => e.Mover.Stop();
    public void Exit() => e.Mover.Stop();
    public void Reset() => index = 0;

    public void Tick()
    {
        if (e.DistanceToTarget() <= e.Data.DetectRange)
        {
            e.Machine.ChangeState(e.Chase);
            return;
        }
        // TODO: create way point manager in maps
        var points = e.waypoints;
        if (points == null || points.Length == 0) return;
        index %= points.Length;
        if (points[index])
        {
            e.Mover.MoveTo(points[index].position);
            if (!e.Mover.HasArrived) return;
        }
        e.Mover.Stop();
        index = (index + 1) % points.Length;
    }
}

public sealed class ChaseState : IState
{
    private readonly EnemyController e;
    public ChaseState(EnemyController enemy) => e = enemy;
    public void Enter() { }
    public void Exit() => e.Mover.Stop();

    public void Tick()
    {
        if (e.DistanceToTarget() > e.Data.DetectRange * 1.5f)
            e.Machine.ChangeState(e.Patrol);
        else if (e.CanAttack())
            e.Machine.ChangeState(e.Attack);
        else
            e.Mover.MoveTo(e.target.position);
    }
}

public sealed class AttackState : IState
{
    private readonly EnemyController e;
    private float timer;
    private bool swinging;
    private bool hitChecked;

    public AttackState(EnemyController enemy) => e = enemy;
    public void Exit() { }

    public void Enter()
    {
        e.Mover.Stop();
        timer = 0f;
        swinging = false;
    }

    public void Tick()
    {
        timer -= Time.deltaTime;
        if (swinging)
        {
            float progress = e.Visuals.AttackProgress;
            if (!hitChecked && progress >= e.HitTime)
            {
                hitChecked = true;
                if (e.CanAttack())
                {
                    if (AudioController.Instance)
                        AudioController.Instance.PlaySound3D(SoundName.EnemyAttack, e.transform.position);
                    e.TargetHealth.TakeDamage(e.Data.BaseAttack);
                }
            }
            swinging = progress < 1f;
            return;
        }
        if (!e.CanAttack())
        {
            e.Machine.ChangeState(e.Chase);
            return;
        }
        if (timer > 0f) return;

        Vector3 direction = e.target.position - e.transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.0001f)
            e.transform.rotation = Quaternion.LookRotation(direction);
        timer = 1f / e.Data.BaseAttackSpeed;
        swinging = true;
        hitChecked = false;
        e.Visuals.PlayAttack();
    }
}

public sealed class HitReactionState : IState
{
    private readonly EnemyController e;
    private Vector3 velocity;
    private float remaining;

    public HitReactionState(EnemyController enemy) => e = enemy;

    public void React(DamageData damage, float duration)
    {
        Vector3 direction = Vector3.ProjectOnPlane(damage.Direction, Vector3.up).normalized;
        float distance = damage.KnockbackDistance * (1f - e.Data.KnockbackResistance);
        if (distance > 0f && direction != Vector3.zero)
        {
            // A new push replaces the previous one, including simultaneous shotgun hits.
            remaining = Mathf.Max(0.01f, duration);
            velocity = direction * (distance / remaining);
        }

        if (e.Machine.Current != this)
            e.Machine.ChangeState(this);
        e.Visuals.RequestHurt();
        e.ShaderController.PlayFlash();
    }

    public void Enter()
    {
        e.Mover.Stop();
        e.Visuals.SetMoving(false);
    }

    public void Tick()
    {
        bool hurt = e.Visuals.TickHurt();
        if (remaining > 0f)
        {
            float step = Mathf.Min(GameTime.DeltaTime, remaining);
            e.Mover.MoveBy(velocity * step);
            remaining -= step;
        }

        if (hurt || remaining > 0f) return;
        if (e.DistanceToTarget() <= e.Data.DetectRange)
            e.Machine.ChangeState(e.Chase);
        else
            e.Machine.ChangeState(e.Patrol);
    }

    public void Exit() => remaining = 0f;
}

public sealed class DeadState : IState
{
    private readonly EnemyController e;

    public DeadState(EnemyController enemy) => e = enemy;
    private DG.Tweening.Sequence sequence;
    public void Enter()
    {
        e.Mover.Stop();

        if (!e.WasDefeated) return;
        Vector3 velocity = e.GetVelocity();
        //e.Ragdoll.EnableRagdoll(velocity);
        //e.Visuals.PlayDeath();

        if (AudioController.Instance)
        {
            AudioController.Instance.PlaySound3D(SoundName.EnemyHit, e.transform.position);
        }

        e.ShaderController.PlayFlash();
        e.ShaderController.PlayDissolve(e.Despawn);
    }

    public void Tick() { }
    public void Exit() { }
}
