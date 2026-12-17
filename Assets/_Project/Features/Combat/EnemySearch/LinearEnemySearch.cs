using UnityEngine;

public class LinearEnemySearch : MonoBehaviour, IEnemySearchStrategy
{
    [SerializeField] private GameObject enemyContainer;
    [SerializeField] private EnemySpawner enemySpawner;

    public GameObject Find(Vector3 position, float radius)
    {
        Transform holder = enemySpawner ? enemySpawner.EnemyHolder : enemyContainer ? enemyContainer.transform : null;
        if (!holder || radius <= 0f) return null;

        float nearestSquared = radius * radius;
        GameObject nearest = null;
        for (int i = holder.childCount - 1; i >= 0; i--)
        {
            Transform candidate = holder.GetChild(i);
            if (!candidate.gameObject.activeInHierarchy) continue;

            float distanceSquared = (candidate.position - position).sqrMagnitude;
            if (distanceSquared > nearestSquared) continue;

            if (candidate.TryGetComponent(out EnemyController enemy) && enemy.IsDead) continue;
            nearestSquared = distanceSquared;
            nearest = candidate.gameObject;
        }

        return nearest;
    }
}
