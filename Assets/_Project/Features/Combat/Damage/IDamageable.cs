public interface IDamageable
{
    bool TryDealDamage(float damage, DamageType damageType = DamageType.Normal);
}
