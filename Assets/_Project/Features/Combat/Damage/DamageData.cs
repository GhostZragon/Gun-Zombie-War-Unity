using UnityEngine;

public readonly struct DamageData
{
    public float Amount { get; }
    public DamageType Type { get; }
    public Vector3 Direction { get; }
    public float KnockbackDistance { get; }

    internal DamageData(float amount, DamageType type, Vector3 direction, float knockbackDistance)
    {
        Amount = amount;
        Type = type;
        Direction = direction.normalized;
        KnockbackDistance = Mathf.Max(0f, knockbackDistance);
    }
}

public static class DamageFactory
{
    public static DamageData Create(float amount, DamageType type = DamageType.Normal)
        => new DamageData(amount, type, Vector3.zero, 0f);

    public static DamageData FromBullet(float amount, Vector3 direction, float knockbackDistance,
        DamageType type = DamageType.Normal)
        => new DamageData(amount, type, direction, knockbackDistance);
    public static DamageData FromExplosion(float amount, Vector3 direction, float knockbackDistance, DamageType type = DamageType.Normal)
    => new DamageData(amount, type, direction, knockbackDistance);
}
