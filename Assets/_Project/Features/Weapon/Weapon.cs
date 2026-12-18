using System;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class Weapon : MonoBehaviour
{
    [SerializeField] private WeaponData weaponData;
    [SerializeField] private Transform originTransform;
    [SerializeField] private Transform directionTransform;
    [SerializeField] private LayerMask layerMask;
    [SerializeField] private ParticleSystem bulletImpactPrefab;
    public event System.Action StateChanged;

    private float cooldown;
    private float reloadRemaining;

    [SerializeField] private int currentAmmo;

    public WeaponData Data => weaponData;
    public int CurrentAmmo => currentAmmo;
    public bool IsReloading => reloadRemaining > 0f;

    public event Action<Vector3, Vector3> OnShootEvent;
    public event Action<Vector3> ShotFired;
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

    private Vector3 GetSpreadDirection(Vector3 direction, float spreadAngle)
    {
        float angle = UnityEngine.Random.Range(-spreadAngle, spreadAngle);

        return Quaternion.AngleAxis(angle, Vector3.up) * direction.normalized;
    }

    public void Tick(bool fireRequested, Transform muzzle = null)
    {
        // TODO: sync shooting with anmation for good feel
        if (!isActiveAndEnabled)
            return;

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

        Vector3 origin = muzzle ? muzzle.position : originTransform.position;
        Vector3 forward = Vector3.ProjectOnPlane(directionTransform.forward, Vector3.up).normalized;
        int bulletPerShot = Mathf.Max(1, Data.BulletsPerShot);
        bool playedImpact = false;

        for (int i = 0; i < bulletPerShot; i++)
        {
            Vector3 direction = GetSpreadDirection(forward, Data.SpreadAngle);
            Vector3 end = origin + direction * weaponData.AttackRange;
            // Enemy hitboxes are triggers.
            if (Physics.Raycast(origin, direction, out var hit, weaponData.AttackRange,
                    layerMask, QueryTriggerInteraction.Collide))
            {
                end = hit.point;
                var target = hit.collider.GetComponentInParent<IDamageable>();
                if (!playedImpact && AudioController.Instance)
                {
                    var impact = target is EnemyController ? SoundName.EnemyImpact : SoundName.BulletImpact;
                    AudioController.Instance.PlaySound3D(impact, hit.point);
                    playedImpact = true;
                }

                if (bulletImpactPrefab)
                    Instantiate(bulletImpactPrefab, hit.point, Quaternion.LookRotation(hit.normal));

                target?.TryDealDamage(DamageFactory.FromBullet(
                    weaponData.BaseDamage, direction, weaponData.KnockbackDistance));
            }

            OnShootEvent?.Invoke(origin, end);
        }

        ShotFired?.Invoke(origin);
        cooldown = weaponData.FireInterval;


        currentAmmo--;
        if (currentAmmo == 0)
            Reload();
        else
            StateChanged?.Invoke();
    }
}
