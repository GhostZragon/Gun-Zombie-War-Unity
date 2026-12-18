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

    [Header("Projectile")]
    [SerializeField, Min(0.01f)] private float bulletSpeed = 20f;
    [SerializeField, Range(0f, 180f)] private float spreadAngle = 0f;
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

    public float BulletSpeed => bulletSpeed;
    public float SpreadAngle => spreadAngle;
    public int BulletsPerShot => bulletsPerShot;

    public Sprite Icon => icon;
    public GameObject VisualPrefab => visualPrefab;
    public AnimatorOverrideController AnimationOverride => animationOverride;

    public float FireInterval => 1f / fireRate;
}