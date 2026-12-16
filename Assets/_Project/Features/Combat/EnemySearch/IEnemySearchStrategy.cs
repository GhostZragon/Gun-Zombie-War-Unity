using UnityEngine;

public interface IEnemySearchStrategy
{
    GameObject Find(Vector3 position, float radius);
}
