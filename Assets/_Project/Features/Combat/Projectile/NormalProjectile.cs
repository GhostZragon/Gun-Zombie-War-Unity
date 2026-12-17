using UnityEngine;

public class NormalProjectile : ProjectileBase
{
    [SerializeField, Min(0f)] private float knockbackDistance = 0.3f;

    protected override bool OnImpact(Collider other)
    {
        var target = other.GetComponentInParent<IDamageable>();
        return target != null && target.TryDealDamage(
            DamageFactory.FromBullet(Damage, MoveDirection, knockbackDistance));
    }
}
