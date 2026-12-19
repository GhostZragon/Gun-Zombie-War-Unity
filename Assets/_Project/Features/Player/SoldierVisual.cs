using UnityEngine;

[DisallowMultipleComponent]
public class SoldierVisual : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;

    [Header("Animation Settings")]
    [SerializeField, Min(0f)] private float movementDampTime = 0.1f;

    private static readonly int SpeedHash =
        Animator.StringToHash("Speed");

    private static readonly int IsCombatHash =
        Animator.StringToHash("IsCombat");

    private static readonly int FireHash =
        Animator.StringToHash("Fire");

    private static readonly int ReloadHash = Animator.StringToHash("Upper Layer.Reload State");

    private static readonly int DieHash =
        Animator.StringToHash("Base Layer.Die");

    private static readonly string UpperLayerName = "Upper Layer";
    private bool deathAnimationStarted;
    private RuntimeAnimatorController defaultController;

    public Animator CharacterAnimator => animator;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    public void SetWeaponAnimation(AnimatorOverrideController animationOverride)
    {
        if (!animator)
            animator = GetComponentInChildren<Animator>();
        if (!animator) return;

        if (!defaultController)
            defaultController = animator.runtimeAnimatorController;

        RuntimeAnimatorController controller = animationOverride ? animationOverride : defaultController;
        if (animator.runtimeAnimatorController != controller)
            animator.runtimeAnimatorController = controller;
    }

    public void SetMovement(float speed)
    {
        if (deathAnimationStarted) return;

        animator.SetFloat(
            SpeedHash,
            Mathf.Clamp01(speed),
            movementDampTime,
            Time.deltaTime
        );
    }

    public void SetCombat(bool isCombat)
    {
        if (deathAnimationStarted) return;

        animator.SetBool(IsCombatHash, isCombat);
    }

    public void PlayShoot()
    {
        if (deathAnimationStarted) return;

        animator.SetTrigger(FireHash);
    }

    public void CancelReload()
    {
        if (!animator || deathAnimationStarted) return;

        int layer = animator.GetLayerIndex(UpperLayerName);
        if (layer >= 0)
            animator.CrossFadeInFixedTime("Upper Layer.Empty", 0.05f, layer, 0f);
    }

    public void PlayReload()
    {
        if (deathAnimationStarted) return;

        // Automatic reload can start in the same frame as the last shot.
        animator.ResetTrigger(FireHash);
        animator.CrossFadeInFixedTime(ReloadHash, 0.05f, animator.GetLayerIndex(UpperLayerName), 0f);
    }

    public void PlayDeath()
    {
        if (deathAnimationStarted) return;

        deathAnimationStarted = true;

        animator.ResetTrigger(FireHash);
        animator.SetFloat(SpeedHash, 0f);
        animator.SetBool(IsCombatHash, false);

        // disable shot anim
        for (int i = 1; i < animator.layerCount; i++)
        {
            animator.SetLayerWeight(i, 0f);
        }

        animator.CrossFadeInFixedTime(DieHash, 0.05f, 0, 0f);
    }

    private void Reset()
    {
        animator = GetComponentInChildren<Animator>();
    }
}
