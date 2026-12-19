using UnityEngine;

public readonly struct DamageData
{
    public float Amount { get; }
    public DamageType DamageType { get; }
    public Vector3 Direction { get; }
    public float KnockbackDistance { get; }
    public Vector3 HitPoint { get; }

    internal DamageData(float amount, DamageType type, Vector3 direction, float knockbackDistance, Vector3 hitPoint)
    {
        Amount = amount;
        DamageType = type;
        Direction = direction.normalized;
        KnockbackDistance = Mathf.Max(0f, knockbackDistance);
        HitPoint = hitPoint;
    }
}

public static class DamageFactory
{
    // JUST BULLET HAVE HIT POINT
    public static DamageData Create(float amount, DamageType type = DamageType.Normal)
        => new DamageData(amount, type, Vector3.zero, 0f, Vector3.zero);

    public static DamageData FromBullet(float amount, Vector3 direction, Vector3 hitPoint, float knockbackDistance,
        DamageType type = DamageType.Bullet)
        => new DamageData(amount, type, direction, knockbackDistance, hitPoint);
    
    public static DamageData FromExplosion(float amount, Vector3 direction,Vector3 hitPoint, float knockbackDistance, DamageType type = DamageType.Explosion)
    => new DamageData(amount, type, direction, knockbackDistance, hitPoint);
}
