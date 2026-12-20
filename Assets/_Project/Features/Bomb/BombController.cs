using System;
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

    [Header("Bomb Settings")]
    [SerializeField, Min(1)] private int maxBomb = 3;
    [SerializeField, Min(0.1f)] private float cooldown = 30f;

    public bool IsThrowing { get; private set; }
    public int CurrentBomb { get; private set; }
    public float RemainingTime { get; private set; }
    public float Cooldown => cooldown;
    public int MaxBomb => maxBomb;

    public event Action<int> OnBombChanged;
    public event Action<float> OnCooldownChanged;

    private SoldierVisual visual;
    private WeaponController weapon;
    private Vector3 destination;

    public void SetCooldown(float seconds)
    {
        cooldown = Mathf.Max(0.1f, seconds);
    }

    private void Awake()
    {
        visual = player.GetComponentInChildren<SoldierVisual>(true);
        weapon = player.GetComponent<WeaponController>();
        CurrentBomb = maxBomb;
        OnBombChanged?.Invoke(CurrentBomb);
    }

    private void OnEnable() => inputReader.Throw += ThrowBomb;

    private void OnDisable()
    {
        inputReader.Throw -= ThrowBomb;
        EndThrow();
    }

    private void Update()
    {
        if (CurrentBomb >= maxBomb || GameTime.DeltaTime <= 0f) return;

        RemainingTime -= GameTime.DeltaTime;
        while (RemainingTime <= 0f && CurrentBomb < maxBomb)
        {
            CurrentBomb++;
            RemainingTime = CurrentBomb < maxBomb ? RemainingTime + cooldown : 0f;
            OnBombChanged?.Invoke(CurrentBomb);
        }

        OnCooldownChanged?.Invoke(RemainingTime);
    }

    private void ConsumeBomb()
    {
        if (CurrentBomb == maxBomb)
            RemainingTime = cooldown;

        CurrentBomb--;
        OnBombChanged?.Invoke(CurrentBomb);
        OnCooldownChanged?.Invoke(RemainingTime);
    }

    private void ThrowBomb()
    {
        if (IsThrowing || !player || !visual || !inputReader.IsEnabled ||
            CurrentBomb <= 0 || weapon?.CurrentSlot?.IsReloading == true) return;

        var animator = visual.CharacterAnimator;
        if (!animator || !animator.isActiveAndEnabled) return;

        IsThrowing = true;
        visual.PlayThrow();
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
        if (!IsThrowing || CurrentBomb <= 0 || !isActiveAndEnabled || !player ||
            !inputReader.IsEnabled || GameTime.Scale <= 0f) return;

        var searcher = enemySpawner && enemySpawner.isActiveAndEnabled ? enemySpawner.Searcher : null;
        var target = searcher ? searcher.FindNearest(player.position, maxPlaceDistance) : null;
        destination = target ? target.transform.position : GetForwardLandingPoint();

        var animator = visual.CharacterAnimator;
        var hand = animator.isHuman ? animator.GetBoneTransform(HumanBodyBones.LeftHand) : null;
        Vector3 start = hand ? hand.position : player.position + Vector3.up * releaseHeight;
        var bomb = Instantiate(bombPrefab, start, Quaternion.identity);
        bomb.Launch(player.gameObject, destination);
        ConsumeBomb();
        if (AudioController.Instance)
            AudioController.Instance.PlaySound3D(SoundName.BombThrow, start);
    }
}
