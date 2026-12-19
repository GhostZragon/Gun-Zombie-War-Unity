using UnityEngine;

[DisallowMultipleComponent]
public sealed class WeaponController : MonoBehaviour
{
    [Header("Reference")]
    [SerializeField] private WeaponSlot[] weaponSlots = { new WeaponSlot(), new WeaponSlot() };
    [SerializeField, Min(0)] private int currentIndex;
    [SerializeField, Min(0f)] private float equipDuration = 0.3f;
    [SerializeField] private WeaponVisual weaponVisual;
    [SerializeField] private InputReader inputReader;
    [SerializeField] private SoldierVisual soldierVisual;

    [Header("Raycast")]
    [SerializeField] private Transform originTransform;
    [SerializeField] private Transform directionTransform;
    [SerializeField] private LayerMask layerMask;
    [SerializeField] private ParticleSystem bulletImpactPrefab;
    [SerializeField] private CameraShake cameraShake;
    private PlayerMovement movement;
    private WeaponSpread weaponSpread;
    private WeaponSlot equippedSlot;
    private WeaponData equippedData;

    public WeaponSlot CurrentSlot => currentIndex >= 0 && currentIndex < weaponSlots.Length
        ? weaponSlots[currentIndex] : null;
    public float MoveSpeedMultiplier
    {
        get
        {
            var slot = CurrentSlot;
            if (!isActiveAndEnabled || !inputReader || !inputReader.IsEnabled ||
                !slot?.Data || equipRemaining > 0f || slot.IsReloading || slot.CurrentAmmo <= 0)
                return 1f;

            // Keep movement steady between shots while the trigger is held.
            return FireRequested ? slot.Data.FiringMoveSpeedMultiplier : 1f;
        }
    }

    private BombController bombController;
    private bool IsThrowing => bombController && bombController.IsThrowing;
    private bool FireRequested => !IsThrowing &&
        (tapRequested || inputReader.IsAttacking);
    public event System.Action StateChanged;

    private bool tapRequested;
    private float equipRemaining;

    private void Awake()
    {
        bombController = GetComponent<BombController>();
        movement = GetComponent<PlayerMovement>();
        foreach (var slot in weaponSlots)
            if (slot?.Data)
                slot.CurrentAmmo = slot.Data.BaseAmmo;

        StateChanged?.Invoke();
    }

    private void OnEnable()
    {
        if (!inputReader)
        {
            Debug.LogError("Assign InputReader.", this);
            enabled = false;
            return;
        }

        inputReader.Attack += RequestShot;
        inputReader.NextWeapon += SwitchNextWeapon;
        inputReader.PreviousWeapon += SwitchPreviousWeapon;
        SyncWeapon();
    }
    // TODO: Add switch button ui
    public void SwitchNextWeapon() => SwitchRelative(1);
    private void SwitchPreviousWeapon() => SwitchRelative(-1);

    private void SwitchRelative(int step)
    {
        int count = weaponSlots.Length;
        int index = currentIndex >= 0 && currentIndex < count ? currentIndex : (step > 0 ? -1 : 0);
        for (int i = 0; i < count; i++)
        {
            index = (index + step + count) % count;
            if (!weaponSlots[index]?.Data)
                continue;

            SwitchWeapon(index);
            return;
        }
    }

    public void SwitchWeapon(int index)
    {
        if (!isActiveAndEnabled || !inputReader.IsEnabled || GameTime.Scale <= 0f ||
            equipRemaining > 0f || index == currentIndex ||
            index < 0 || index >= weaponSlots.Length || !weaponSlots[index]?.Data)
            return;

        var previous = CurrentSlot;
        if (previous != null && previous.IsReloading)
        {
            previous.ReloadRemaining = 0f;
            if (soldierVisual)
                soldierVisual.CancelReload();
        }

        tapRequested = false;
        currentIndex = index;
        equipRemaining = equipDuration;
        SyncWeapon();
    }

    private void SyncWeapon()
    {
        var slot = CurrentSlot;
        var data = slot?.Data;
        bool changed = slot != equippedSlot || data != equippedData;

        if (changed)
        {
            equippedSlot = slot;
            equippedData = data;
            weaponSpread = data ? data.CreateSpread() : null;
            if (data && AudioController.Instance)
                AudioController.Instance.PlaySound3D(data.EquipSound, transform.position);
        }

        if (weaponVisual)
            weaponVisual.Show(data);
        if (changed)
            StateChanged?.Invoke();
    }

    private void OnDisable()
    {
        if (inputReader)
        {
            inputReader.Attack -= RequestShot;
            inputReader.NextWeapon -= SwitchNextWeapon;
            inputReader.PreviousWeapon -= SwitchPreviousWeapon;
        }
        if (weaponVisual)
            weaponVisual.Clear();
        tapRequested = false;
    }

    private void RequestShot() => tapRequested = true;

    public void Reload()
    {
        var slot = CurrentSlot;

        if (!isActiveAndEnabled || !inputReader.IsEnabled || !slot?.Data ||
            IsThrowing || equipRemaining > 0f ||
            slot.IsReloading || slot.CurrentAmmo >= slot.Data.BaseAmmo)
            return;

        slot.ReloadRemaining = slot.Data.ReloadTime;
        if (!slot.IsReloading)
            slot.CurrentAmmo = slot.Data.BaseAmmo;
        if (AudioController.Instance)
            AudioController.Instance.PlaySound3D(slot.Data.ReloadSound, transform.position);
        if (soldierVisual)
            soldierVisual.PlayReload();
        StateChanged?.Invoke();
    }

    private void LateUpdate()
    {
        weaponSpread?.SetMovementFactor(movement ? movement.MovementFactor : 0f);
        weaponSpread?.Tick(Time.deltaTime);
        FiringHandle();
    }

    private void FiringHandle()
    {
        bool fireRequested = FireRequested;
        tapRequested = false;
        var slot = CurrentSlot;
        float dt = GameTime.DeltaTime;
        if (!inputReader.IsEnabled || !slot?.Data || dt <= 0f)
            return;

        foreach (var weapon in weaponSlots)
            if (weapon != null && weapon.Cooldown > 0f)
                weapon.Cooldown = Mathf.Max(0f, weapon.Cooldown - dt);

        equipRemaining = Mathf.Max(0f, equipRemaining - dt);
        if (equipRemaining > 0f)
            return;

        // Returning to an empty magazine restarts the cancelled reload.
        if (!slot.IsReloading && slot.CurrentAmmo == 0)
        {
            Reload();
            return;
        }

        if (slot.IsReloading)
        {
            slot.ReloadRemaining = Mathf.Max(0f, slot.ReloadRemaining - dt);
            if (slot.IsReloading)
                return;

            slot.CurrentAmmo = slot.Data.BaseAmmo;
            StateChanged?.Invoke();
        }

        if (fireRequested && slot.Cooldown <= 0f && slot.CurrentAmmo > 0)
            Shoot(slot);
    }

    private void Shoot(WeaponSlot slot)
    {
        var data = slot.Data;
        var muzzle = weaponVisual ? weaponVisual.Muzzle : null;
        Vector3 origin = muzzle ? muzzle.position : originTransform.position;
        Vector3 forward = Vector3.ProjectOnPlane(directionTransform.forward, Vector3.up).normalized;
        int bulletPerShot = Mathf.Max(1, data.BulletsPerShot);
        bool playedImpact = false;

        for (int i = 0; i < bulletPerShot; i++)
        {
            Vector3 shootDir = weaponSpread.HandleSpread(forward, i, bulletPerShot);
            Vector3 end = origin + shootDir * data.AttackRange;
            Debug.Log($"[WeaponController]: ori direction {forward} {shootDir}");

            // Enemy hitboxes are triggers.
            if (Physics.Raycast(origin, shootDir, out var hit, data.AttackRange,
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

                if (bulletImpactPrefab && target is not EnemyController)
                    Instantiate(bulletImpactPrefab, hit.point, Quaternion.LookRotation(hit.normal));

                target?.TryDealDamage(DamageFactory.FromBullet(
                    data.BaseDamage, shootDir, data.KnockbackDistance));
            }

            if (weaponVisual)
                weaponVisual.PlayShot(origin, end);
        }

        if (cameraShake && data.ShakeIntensity > 0f)
            cameraShake.Shake(data.ShakeIntensity);

        weaponSpread.OnFire();

        if (soldierVisual)
            soldierVisual.PlayShoot();
        if (AudioController.Instance)
            AudioController.Instance.PlaySound3D(data.ShotSound, origin);

        slot.Cooldown = data.FireInterval;
        slot.CurrentAmmo--;
        if (slot.CurrentAmmo == 0)
            Reload();
        else
            StateChanged?.Invoke();
    }
}
