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
        tapRequested = false;
        if (isActiveAndEnabled)
            BindWeapon();
        WeaponChanged?.Invoke(currentWeapon);
    }

    private void BindWeapon()
    {
        if (currentWeapon)
        {
            currentWeapon.OnShootEvent += HandleShootEvent;
            currentWeapon.OnReloadEvent += HandleReloadEvent;
        }

        if (weaponVisual)
            weaponVisual.Show(currentWeapon ? currentWeapon.Data : null);
    }

    private void HandleReloadEvent()
    {
        if (soldierVisual)
            soldierVisual.PlayReload();
    }

    private void HandleShootEvent(Vector3 origin, Vector3 end)
    {
        if (weaponVisual) weaponVisual.PlayShot(origin, end);
        soldierVisual.PlayShoot();
        // todo: handle audio
    }

    private void UnsubscribeWeapon()
    {
        if (currentWeapon)
        {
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
