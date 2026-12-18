using UnityEngine;

[DisallowMultipleComponent]
public sealed class WeaponController : MonoBehaviour
{
    [Header("Weapon")]
    [SerializeField] private Weapon currentWeapon;
    [SerializeField] private WeaponVisual weaponVisual;
    [Header("Character")]
    [SerializeField] private InputReader inputReader;
    [SerializeField] private SoldierVisual soldierVisual;
    public Weapon CurrentWeapon => currentWeapon;
    public event System.Action<Weapon> WeaponChanged;

    private bool tapRequested;
    private Weapon lastEquipped;

    private void OnEnable()
    {
        if (!inputReader)
        {
            Debug.LogError("Assign InputReader.", this);
            enabled = false;
            return;
        }
        // TODO: Add reload
        inputReader.Attack += RequestShot;

        BindWeapon();
    }

    private void OnDisable()
    {
        if (inputReader)
            inputReader.Attack -= RequestShot;
        UnsubscribeWeapon();
        if (weaponVisual)
            weaponVisual.Clear();
        tapRequested = false;
    }

    public void SetWeapon(Weapon weapon)
    {
        if (ReferenceEquals(currentWeapon, weapon))
            return;

        UnsubscribeWeapon();
        currentWeapon = weapon;
        lastEquipped = null;
        tapRequested = false;
        if (isActiveAndEnabled)
            BindWeapon();
        WeaponChanged?.Invoke(currentWeapon);
    }

    private void BindWeapon()
    {
        if (currentWeapon)
        {
            currentWeapon.ShotFired += PlayShotSound;
            currentWeapon.OnShootEvent += HandleShootEvent;
            currentWeapon.OnReloadEvent += HandleReloadEvent;
            if (lastEquipped != currentWeapon)
            {
                lastEquipped = currentWeapon;
                if (currentWeapon.Data && AudioController.Instance)
                    AudioController.Instance.PlaySound3D(currentWeapon.Data.EquipSound, transform.position);
            }
        }

        if (weaponVisual)
            weaponVisual.Show(currentWeapon ? currentWeapon.Data : null);
    }

    private void PlayShotSound(Vector3 origin)
    {
        if (currentWeapon.Data && AudioController.Instance)
            AudioController.Instance.PlaySound3D(currentWeapon.Data.ShotSound, origin);
    }

    private void HandleReloadEvent()
    {
        if (currentWeapon.Data && AudioController.Instance)
            AudioController.Instance.PlaySound3D(currentWeapon.Data.ReloadSound, transform.position);
        if (soldierVisual)
            soldierVisual.PlayReload();
    }

    private void HandleShootEvent(Vector3 origin, Vector3 end)
    {
        if (weaponVisual) weaponVisual.PlayShot(origin, end);
        soldierVisual.PlayShoot();
    }

    private void UnsubscribeWeapon()
    {
        if (currentWeapon)
        {
            currentWeapon.ShotFired -= PlayShotSound;
            currentWeapon.OnShootEvent -= HandleShootEvent;
            currentWeapon.OnReloadEvent -= HandleReloadEvent;
        }
    }

    private void RequestShot() => tapRequested = true;

    public void Reload()
    {
        if (inputReader.IsEnabled && currentWeapon)
            currentWeapon.Reload();
    }

    private void LateUpdate()
    {
        if (!inputReader.IsEnabled)
        {
            tapRequested = false;
            return;
        }

        if (currentWeapon)
            currentWeapon.Tick(tapRequested || inputReader.IsAttacking,
                weaponVisual ? weaponVisual.Muzzle : null);
        else if (currentWeapon is not null)
            SetWeapon(null);

        tapRequested = false;
    }
}
