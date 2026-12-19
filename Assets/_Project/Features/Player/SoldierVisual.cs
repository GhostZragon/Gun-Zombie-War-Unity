using UnityEngine;

[DisallowMultipleComponent]
public class SoldierVisual : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;

    [Header("Animation Settings")]
    [SerializeField, Min(0f)] private float movementDampTime = 0.1f;

    private static readonly int VelocityXHash = Animator.StringToHash("VelocityX");
    private static readonly int VelocityZHash = Animator.StringToHash("VelocityZ");

    private const string UpperLayerName = "Upper Layer";
    private static readonly int AimingHash = Animator.StringToHash("Aiming");
    private static readonly int AimHash = Animator.StringToHash("Upper Layer.Aim");
    private static readonly int HoldHash = Animator.StringToHash("Upper Layer.Hold");
    private static readonly int ShootHash = Animator.StringToHash("Upper Layer.Shoot");
    private static readonly int ReloadHash = Animator.StringToHash("Upper Layer.Reload");
    private static readonly int ThrowHash = Animator.StringToHash("Upper Layer.Throw");
    private static readonly int DeathHash = Animator.StringToHash("Base Layer.Death");

    public bool IsAimReady { get; private set; }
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
        SetAimReady(false);
        if (!animator)
            animator = GetComponentInChildren<Animator>();
        if (!animator) return;

        if (!defaultController)
            defaultController = animator.runtimeAnimatorController;

        RuntimeAnimatorController controller = animationOverride ? animationOverride : defaultController;
        if (animator.runtimeAnimatorController != controller)
            animator.runtimeAnimatorController = controller;

        if (!animator.isInitialized) return;
        int layer = animator.GetLayerIndex(UpperLayerName);
        if (layer >= 0 && animator.GetCurrentAnimatorStateInfo(layer).fullPathHash == AimHash) PlayUpperState(HoldHash);
    }

    public void SetMovement(Vector3 moveDirection)
    {
        if (deathAnimationStarted) return;

        var local = transform.InverseTransformDirection(moveDirection);

        var maxAxis = Mathf.Max(Mathf.Abs(local.x), Mathf.Abs(local.z));
        var scale = maxAxis > 0f ? 2f * moveDirection.magnitude / maxAxis : 0f;
        animator.SetFloat(VelocityXHash, local.x * scale, movementDampTime, Time.deltaTime);
        animator.SetFloat(VelocityZHash, local.z * scale, movementDampTime, Time.deltaTime);
    }

    public void SetAiming(bool value)
    {
        if (deathAnimationStarted) return;

        if (!value) SetAimReady(false);
        animator.SetBool(AimingHash, value);
    }

    public void SetAimReady(bool ready)
    {
        IsAimReady = ready && !deathAnimationStarted && animator.GetBool(AimingHash);
    }

    private void PlayUpperState(int stateHash)
    {
        if (!animator || deathAnimationStarted) return;

        int layer = animator.GetLayerIndex(UpperLayerName);
        if (layer >= 0) animator.CrossFadeInFixedTime(stateHash, 0.05f, layer, 0f);
    }

    public void PlayShoot() => PlayUpperState(ShootHash);

    public void CancelReload() => PlayUpperState(HoldHash);

    public void PlayReload()
    {
        SetAimReady(false);
        PlayUpperState(ReloadHash);
    }

    public void PlayThrow()
    {
        SetAimReady(false);
        PlayUpperState(ThrowHash);
    }

    public void PlayDeath()
    {
        if (deathAnimationStarted) return;

        deathAnimationStarted = true;
        SetAimReady(false);
        animator.SetFloat(VelocityXHash, 0f);
        animator.SetFloat(VelocityZHash, 0f);
        animator.SetBool(AimingHash, false);

        for (int i = 1; i < animator.layerCount; i++)
            animator.SetLayerWeight(i, 0f);

        animator.CrossFadeInFixedTime(DeathHash, 0.05f, 0, 0f);
    }

    private void Reset()
    {
        animator = GetComponentInChildren<Animator>();
    }
}
