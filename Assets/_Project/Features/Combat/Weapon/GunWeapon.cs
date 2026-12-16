using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Serialization;

public class GunWeapon : MonoBehaviour
{
    [FormerlySerializedAs("bulletPrefab")]
    [SerializeField] private GameObject projectilePrefab;
    [FormerlySerializedAs("spawnBulletTransform")]
    [SerializeField] private Transform projectileSpawn;
    [SerializeField, Min(0.1f)] private float shootTime = 1;
    [SerializeField] private float projectileSpeed = 8f;
    [SerializeField] private EnemySearcher enemySearcher;

    private ObjectPool<ProjectileBase> projectilePool;
    private float timeUntilAttack;

    private void Update()
    {
        timeUntilAttack -= GameTime.DeltaTime;
        if (timeUntilAttack > 0f)
        {
            return;
        }

        timeUntilAttack += shootTime;
        Attack();
    }

    public void Attack()
    {
        if (projectileSpawn == null || projectilePrefab == null ||
            !projectilePrefab.TryGetComponent(out ProjectileBase projectileTemplate))
        {
            return;
        }

        Vector3 direction = transform.forward;
        Vector3 spawnPosition = projectileSpawn.position;

        if (enemySearcher != null)
        {
            var nearestEnemy = enemySearcher.FindNearest(transform.position, 500f);
            if (nearestEnemy == null)
            {
                return;
            }

            float distanceBetween = Vector3.Distance(spawnPosition, nearestEnemy.transform.position);
            float travelTime = distanceBetween / projectileSpeed;

            Vector3 enemyVelocity = nearestEnemy.GetComponent<EnemyController>().GetVelocity();
            Vector3 offset = enemyVelocity * travelTime;
            Vector3 predicate = nearestEnemy.transform.position + offset;

            Vector3 enemyDirection = predicate - spawnPosition;

            enemyDirection.y = 0;
            direction = enemyDirection.normalized;
        }

        projectilePool ??= new ObjectPool<ProjectileBase>(
            createFunc: () => CreateProjectile(projectileTemplate),
            actionOnRelease: projectile => projectile.transform.SetParent(transform, false),
            maxSize: int.MaxValue);

        var projectile = projectilePool.Get();
        projectile.transform.SetParent(null, false);
        projectile.transform.SetPositionAndRotation(spawnPosition, Quaternion.identity);
        projectile.Init(direction, projectileSpeed, ReturnProjectile);
        projectile.gameObject.SetActive(true);
    }

    private ProjectileBase CreateProjectile(ProjectileBase projectileTemplate)
    {
        var projectile = Instantiate(projectileTemplate, transform);
        projectile.gameObject.SetActive(false);
        return projectile;
    }

    private void ReturnProjectile(ProjectileBase projectile)
    {
        if (this != null)
        {
            projectilePool.Release(projectile);
        }
    }
}
