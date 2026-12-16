using UnityEngine;

public class LinearEnemySearch : MonoBehaviour, IEnemySearchStrategy
{
    [SerializeField] private GameObject enemyContainer;
    public GameObject Find(Vector3 position, float radius)
    {
        float minDistance = float.MaxValue;
        GameObject target = null;
        float validDistance = radius / 2;

        for (int i = enemyContainer.transform.childCount - 1; i >= 0; i--)
        {
            var checkTransform = enemyContainer.transform.GetChild(i);
            if (!checkTransform.gameObject.activeInHierarchy)
            {
                continue;
            }

            float distance = Vector3.Distance(position, checkTransform.position);
            if (distance < minDistance && distance <= validDistance)
            {
                target = checkTransform.gameObject;
                minDistance = distance;
            }
        }

        return target;
    }
}
