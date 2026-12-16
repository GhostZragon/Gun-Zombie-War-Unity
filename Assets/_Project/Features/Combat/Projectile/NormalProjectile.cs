using UnityEngine;

public class NormalProjectile : ProjectileBase
{
    protected override bool OnImpact(Collider other)
    {
        return other.TryGetComponent(out IDamageable target) && target.TryDealDamage(Damage, DamageType.Normal);
    }
}
