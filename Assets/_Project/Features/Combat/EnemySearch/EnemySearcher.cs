using UnityEngine;

public class EnemySearcher : MonoBehaviour
{
    private IEnemySearchStrategy strategy;

    private void Awake()
    {
        strategy = GetComponentInChildren<IEnemySearchStrategy>();
    }

    public EnemySearcher(IEnemySearchStrategy strategy)
    {
        this.strategy = strategy;
    }

    public void SetStrategy(IEnemySearchStrategy strategy)
    {
        this.strategy = strategy;
    }

    public GameObject FindNearest(Vector3 position, float radius)
    {
        if (strategy == null)
        {
            Debug.LogError("Enemy Search is not set");
            return null;
        }
        var target = strategy.Find(position, radius);

        if (target == null)
        {
            Debug.LogWarning("Search cannot finded enemy");
        }

        return target;
    }
}
