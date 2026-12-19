using UnityEngine;

[CreateAssetMenu(fileName = "WeaponData", menuName = "Game/Weapon Data")]
public class WeaponData : ScriptableObject
{
    [SerializeField] private string displayName;
    [Header("Ammo")]
    [SerializeField, Min(1)] private int baseAmmo = 30;
    [SerializeField, Min(0f)] private float reloadTime = 2f;

    [Header("Combat")]
    [SerializeField, Min(0f)] private float baseDamage = 10f;
    [SerializeField, Min(0.01f)] private float fireRate = 5f;
    [SerializeField, Min(0f)] private float attackRange = 20f;
    [SerializeField, Min(0f)] private float knockbackDistance = 0.3f;
    [SerializeField, Min(0f)] private float recoil = 1f;
    [SerializeField, Min(0f)] private float shakeIntensity = 0.1f;

    [Header("Movement Settings")]
    [SerializeField, Range(0f, 1f)] private float firingMoveSpeedMultiplier = 0.7f;

    [Header("Projectile")]
    [SerializeField, Min(0.01f)] private float bulletSpeed = 20f;
    [Header("Spread Settings")]
    [UnityEngine.Serialization.FormerlySerializedAs("spreadAngle")]
    [SerializeField, Range(0f, 180f)] private float baseSpread = 1f;
    [SerializeField, Range(0f, 180f)] private float maxSpread = 10f;
    [SerializeField, Min(0f)] private float spreadPerShot = 1.5f;
    [SerializeField, Min(0f)] private float spreadRecoverySpeed = 8f;
    [SerializeField, Min(0f)] private float movementSpreadMultiplier = 2f;

    [Header("Shot")]
    [SerializeField, Min(1)] private int bulletsPerShot = 1;

    [Header("Visual")]
    [SerializeField] private Sprite icon;
    [SerializeField] private GameObject visualPrefab;
    [SerializeField] private AnimatorOverrideController animationOverride;

    [Header("Audio")]
    [SerializeField] private SoundAsset shotSound;
    [SerializeField] private SoundAsset reloadSound;
    [SerializeField] private SoundAsset equipSound;

    public SoundAsset ShotSound => shotSound;
    public SoundAsset ReloadSound => reloadSound;
    public SoundAsset EquipSound => equipSound;

    public string DisplayName => displayName;
    public int BaseAmmo => baseAmmo;
    public float ReloadTime => reloadTime;

    public float BaseDamage => baseDamage;
    public float FireRate => fireRate;
    public float AttackRange => attackRange;
    public float KnockbackDistance => knockbackDistance;
    public float Recoil => recoil;
    public float ShakeIntensity => shakeIntensity;
    public float FiringMoveSpeedMultiplier => firingMoveSpeedMultiplier;

    public float BulletSpeed => bulletSpeed;
    public float MovementSpreadMultiplier => movementSpreadMultiplier;

    public WeaponSpread CreateSpread() =>
        new WeaponSpread(baseSpread, Mathf.Max(baseSpread, maxSpread), spreadPerShot, spreadRecoverySpeed,
            MovementSpreadMultiplier);

    public int BulletsPerShot => bulletsPerShot;

    public Sprite Icon => icon;
    public GameObject VisualPrefab => visualPrefab;
    public AnimatorOverrideController AnimationOverride => animationOverride;

    public float FireInterval => 1f / fireRate;
}