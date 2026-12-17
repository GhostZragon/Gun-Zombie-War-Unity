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

    public event Action OnPlayerDied;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        health = GetComponent<PlayerHealthController>();
        health.OnDeath += HandleDeath;
        health.OnDamaged += HandleDamage;

    }

    private void HandleDamage(float obj)
    {
        if (hitParticlePrefab)
        {
            Instantiate(hitParticlePrefab,transform.position + Vector3.up, Quaternion.identity);
        }
    }

    private void OnDestroy()
    {
        health.OnDeath -= HandleDeath;
    }

    private void Start()
    {
        EnableControls();
    }
    private void OnEnable()
    {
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
        if (inputReader)
            inputReader.SetInputEnable(false);
    }

    private void HandleDeath()
    {
        inputReader.SetInputEnable(false);
        if (soldierVisual)
            soldierVisual.PlayDeath();

        OnPlayerDied?.Invoke();
    }

    private void Update()
    {
        float dt = GameTime.DeltaTime;
        if (health.IsDead || dt <= 0f)
            return;

        Vector2 input = Vector2.ClampMagnitude(inputReader.Direction, 1f);
        movement.Tick(input, dt);

        if (soldierVisual)
            soldierVisual.SetMovement(input.magnitude);
    }
}
