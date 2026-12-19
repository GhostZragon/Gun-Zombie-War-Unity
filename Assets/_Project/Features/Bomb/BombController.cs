using UnityEngine;

public sealed class BombController : MonoBehaviour
{
    [SerializeField] private InputReader inputReader;
    [SerializeField] private Transform player;
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private Bomb bombPrefab;
    [SerializeField, Min(0f)] private float maxPlaceDistance = 8f;

    [SerializeField, Min(0f)] private float releaseHeight = 1.3f;
    [SerializeField] private LayerMask groundLayerMask;

    private static readonly int ThrowTrigger = Animator.StringToHash("Throw");
    private static readonly int FireTrigger = Animator.StringToHash("Fire");

    public bool IsThrowing { get; private set; }

    private SoldierVisual visual;
    private WeaponController weapon;
    private Vector3 destination;

    private void Awake()
    {
        visual = player.GetComponentInChildren<SoldierVisual>(true);
        weapon = player.GetComponent<WeaponController>();
    }

    private void OnEnable() => inputReader.Throw += ThrowBomb;

    private void OnDisable()
    {
        inputReader.Throw -= ThrowBomb;
        if (IsThrowing && visual && visual.CharacterAnimator)
            visual.CharacterAnimator.ResetTrigger(ThrowTrigger);
        EndThrow();
    }

    private void ThrowBomb()
    {
        if (IsThrowing || !player || !visual || !inputReader.IsEnabled ||
            GameTime.Scale <= 0f || weapon?.CurrentSlot?.IsReloading == true) return;

        var animator = visual.CharacterAnimator;
        if (!animator || !animator.isActiveAndEnabled) return;

        var searcher = enemySpawner && enemySpawner.isActiveAndEnabled ? enemySpawner.Searcher : null;
        var target = searcher ? searcher.FindNearest(player.position, maxPlaceDistance) : null;
        destination = target ? target.transform.position : GetForwardLandingPoint();

        IsThrowing = true;
        animator.ResetTrigger(FireTrigger);
        animator.SetTrigger(ThrowTrigger);
    }

    private Vector3 GetForwardLandingPoint()
    {
        Vector3 point = player.position + visual.transform.forward * maxPlaceDistance;

        return Physics.Raycast(point + Vector3.up * 3f, Vector3.down, out var hit, 10f,
          groundLayerMask, QueryTriggerInteraction.Ignore) ? hit.point : point;
    }

    public void EndThrow() => IsThrowing = false;

    public void ReleaseBomb()
    {
        if (!IsThrowing || !isActiveAndEnabled || !player || !inputReader.IsEnabled || GameTime.Scale <= 0f) return;

        var animator = visual.CharacterAnimator;
        var hand = animator.isHuman ? animator.GetBoneTransform(HumanBodyBones.LeftHand) : null;
        Vector3 start = hand ? hand.position : player.position + Vector3.up * releaseHeight;
        var bomb = Instantiate(bombPrefab, start, Quaternion.identity);
        bomb.Launch(player.gameObject, destination);
        if (AudioController.Instance)
            AudioController.Instance.PlaySound3D(SoundName.BombThrow, start);
    }
}
