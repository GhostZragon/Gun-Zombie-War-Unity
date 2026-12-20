using System;
using UnityEngine;
[DisallowMultipleComponent]
[RequireComponent(typeof(PlayerMovement), typeof(PlayerHealthController))]
public sealed class PlayerController : MonoBehaviour
{
    [SerializeField] private InputReader inputReader;
    [SerializeField] private SoldierVisual soldierVisual;
    [SerializeField] private ParticleSystem hitParticlePrefab;

    private PlayerMovement movement;
    private PlayerHealthController health;
    private WeaponController weaponController;

    public event Action OnPlayerDied;

    private WeaponControllerView weaponUI;
    private BombView bombUI;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        health = GetComponent<PlayerHealthController>();
        weaponController = GetComponent<WeaponController>();

        health.OnDeath += HandleDeath;
        health.OnDamaged += HandleDamage;

        var gameplayView = UIManager.instance.Get<UIGameplayView>();
        if (gameplayView != null)
        {
            weaponUI = gameplayView.GetComponent<WeaponControllerView>();
            bombUI = gameplayView.GetComponentInChildren<BombView>(true);
            health.SetHealthView(gameplayView.HealthView);
        }
    }

    private void HandleDamage(float obj)
    {
        if (hitParticlePrefab)
        {
            Instantiate(hitParticlePrefab, transform.position + Vector3.one * 0.8f, Quaternion.identity);
        }
    }

    private void OnDestroy()
    {
        health.OnDeath -= HandleDeath;
        health.OnDamaged -= HandleDamage;
    }

    private void Start()
    {
        EnableControls();
    }
    private void OnEnable()
    {
        if (weaponUI)
            weaponUI.Bind(weaponController);
        if (bombUI)
            bombUI.Bind(GetComponent<BombController>());
        EnableControls();
    }

    private void EnableControls()
    {
        if (health.IsDead) return;

        movement.ResetVerticalSpeed();
        inputReader.SetInputEnable(true);
    }

    private void OnDisable()
    {
        if (weaponUI)
            weaponUI.Unbind();
        if (bombUI)
            bombUI.Bind(null);
        if (inputReader)
            inputReader.SetInputEnable(false);
    }

    private void HandleDeath()
    {
        inputReader.SetInputEnable(false);
        if (soldierVisual)
            soldierVisual.PlayDeath();

        OnPlayerDied?.Invoke();
        GlobalEvent.Publish(new PlayerDiedEvent());
    }

    private void Update()
    {
        float dt = GameTime.DeltaTime;
        if (health.IsDead || dt <= 0f)
            return;

        Vector2 input = Vector2.ClampMagnitude(inputReader.Direction, 1f);
        float speedMultiplier = weaponController ? weaponController.MoveSpeedMultiplier : 1f;
        movement.Tick(input, dt, speedMultiplier);

        if (soldierVisual)
            soldierVisual.SetMovement(movement.AnimationVelocity);
    }
}
