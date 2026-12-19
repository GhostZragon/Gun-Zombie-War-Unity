using System;
using UnityEngine;

public class PlayerHealthController : MonoBehaviour
{
    [SerializeField, Min(1f)] private float maxHealth = 100f;
    [SerializeField] private PlayerHealthView view;

    public float CurrentHealth { get; private set; }
    public float MaxHealth => maxHealth;
    public bool IsDead => CurrentHealth <= 0f;

    public event Action<float> OnDamaged;
    public event Action OnDeath;

    private void Awake()
    {
        maxHealth = Mathf.Max(1f, maxHealth);
        SetHealth(maxHealth);
    }

    public void SetHealthView(PlayerHealthView playerHealthView)
    {
        this.view = playerHealthView;
        if (view)
            view.UpdateHealth(CurrentHealth, maxHealth);
    }

    public void TakeDamage(float damage)
    {
        if (IsDead || damage <= 0f) return;

        float previousHealth = CurrentHealth;
        SetHealth(CurrentHealth - damage);
        bool died = IsDead;
        OnDamaged?.Invoke(previousHealth - CurrentHealth);

        if (died)
            OnDeath?.Invoke();
    }

    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f) return;

        SetHealth(CurrentHealth + amount);
    }

    private void SetHealth(float value)
    {
        CurrentHealth = Mathf.Clamp(value, 0f, maxHealth);
        if (view)
            view.UpdateHealth(CurrentHealth, maxHealth);
    }
}
