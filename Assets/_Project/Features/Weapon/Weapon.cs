using System;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class Weapon : MonoBehaviour
{
    [SerializeField] private WeaponData weaponData;
    [SerializeField] private Transform originTransform;
    [SerializeField] private Transform directionTransform;
    [SerializeField] private LayerMask layerMask;
    public event System.Action StateChanged;

    private float cooldown;
    private float reloadRemaining;

    [SerializeField] private int currentAmmo;

    public WeaponData Data => weaponData;
    public int CurrentAmmo => currentAmmo;
    public bool IsReloading => reloadRemaining > 0f;

    public event Action OnShootEvent;
    public event Action OnReloadEvent;

    private void Awake()
    {
        if (!weaponData)
        {
            Debug.LogError("Weapon is missing a reference.", this);
            enabled = false;
            return;
        }

        currentAmmo = weaponData.BaseAmmo;
        StateChanged?.Invoke();
    }

    public void Reload()
    {
        if (!isActiveAndEnabled || IsReloading || currentAmmo >= weaponData.BaseAmmo)
            return;

        reloadRemaining = weaponData.ReloadTime;
        OnReloadEvent?.Invoke();
        if (!IsReloading)
            currentAmmo = weaponData.BaseAmmo;

        StateChanged?.Invoke();
    }

    public void Tick(bool fireRequested)
    {
        if (!isActiveAndEnabled)
            return;

        Vector3 origin = originTransform.position;
        Vector3 direction = directionTransform.forward;

        Debug.DrawLine(origin, origin + direction * weaponData.AttackRange, Color.cyan, 0f, false);

        float dt = GameTime.DeltaTime;
        if (dt <= 0f)
            return;

        cooldown = Mathf.Max(0f, cooldown - dt);
        if (IsReloading)
        {
            reloadRemaining -= dt;
            if (IsReloading)
                return;

            currentAmmo = weaponData.BaseAmmo;
            StateChanged?.Invoke();
        }

        if (!fireRequested || cooldown > 0f || currentAmmo <= 0)
            return;

        cooldown = weaponData.FireInterval;
        // Enemy hitboxes are triggers.
        if (Physics.Raycast(origin, direction, out var hit, weaponData.AttackRange,
                layerMask, QueryTriggerInteraction.Collide))
        {
            var target = hit.collider.GetComponentInParent<IDamageable>();
            target?.TryDealDamage(weaponData.BaseDamage, DamageType.Normal);
        }

        OnShootEvent?.Invoke();

        currentAmmo--;
        if (currentAmmo == 0)
            Reload();
        else
            StateChanged?.Invoke();
    }
}