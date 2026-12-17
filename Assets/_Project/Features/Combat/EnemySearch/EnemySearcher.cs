using UnityEngine;

public class EnemySearcher : MonoBehaviour
{
    private IEnemySearchStrategy strategy;
    private bool reportedNoTarget;

    private void OnEnable() => reportedNoTarget = false;

    private void Awake()
    {
        strategy ??= GetComponentInChildren<IEnemySearchStrategy>();
        if (strategy == null)
            Debug.LogError("Enemy search strategy is missing.", this);
    }

    public void SetStrategy(IEnemySearchStrategy strategy)
    {
        this.strategy = strategy;
    }

    public GameObject FindNearest(Vector3 position, float radius)
    {
        if (strategy == null)
        {
            Debug.LogWarning($"[EnemySearcher]Enemy searcher is not edit", this);

            return null;
        }

        GameObject target = strategy.Find(position, radius);
        if (!target && !reportedNoTarget)
            Debug.LogWarning($"[EnemySearcher] No enemy found at {position}, radius={radius}.", this);
        else if (target && reportedNoTarget)
            Debug.Log($"[EnemySearcher] Target found: {target.name}.", target);

        reportedNoTarget = !target;
        return target;
    }
}
