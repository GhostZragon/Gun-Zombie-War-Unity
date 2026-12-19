using UnityEngine;

[System.Serializable]
public sealed class WeaponSlot
{
    [SerializeField] private WeaponData data;

    public WeaponData Data => data;
    public int CurrentAmmo { get; internal set; }
    public float Cooldown { get; internal set; }
    public float ReloadRemaining { get; internal set; }
    public bool IsReloading => ReloadRemaining > 0f;
}
