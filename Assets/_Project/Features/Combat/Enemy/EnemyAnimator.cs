using UnityEngine;

public sealed class EnemyAnimator
{
    private readonly Animator animator;
    private static readonly int Moving = Animator.StringToHash("Moving");
    private static readonly int Attack = Animator.StringToHash("Attack");
    private static readonly int Hurt = Animator.StringToHash("Hurt");
    private bool hurtPending;

    public EnemyAnimator(Animator animator) => this.animator = animator;

    public void Reset()
    {
        hurtPending = false;
        if (animator) animator.Rebind();
    }

    public void SetMoving(bool moving)
    {
        if (animator) animator.SetBool(Moving, moving);
    }

    public void PlayAttack()
    {
        if (animator) animator.Play("Base Layer.Attack", 0, 0f);
    }

    public float AttackProgress
    {
        get
        {
            if (!animator) return 1f;
            var state = animator.GetCurrentAnimatorStateInfo(0);
            return state.shortNameHash == Attack ? state.normalizedTime : 1f;
        }
    }

    public void RequestHurt() => hurtPending = true;

    public bool TickHurt()
    {
        if (!animator) return false;
        if (!hurtPending) return animator.GetCurrentAnimatorStateInfo(0).shortNameHash == Hurt;
        hurtPending = false;
        animator.Play("Base Layer.Hurt", 0, 0f);
        return true;
    }

    public void PlayDeath()
    {
        if (!animator) return;
        SetMoving(false);
        int dead = Animator.StringToHash("Base Layer.Dead");
        if (animator.HasState(0, dead)) animator.Play(dead, 0, 0f);
        else animator.Play("Base Layer.Idle", 0, 0f);
    }
}