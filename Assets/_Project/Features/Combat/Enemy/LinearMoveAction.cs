using UnityEngine;

public sealed class LinearMoveAction : IMoveAction
{
    public void ExecuteMove(EnemyController enemy, float deltaTime)
    {
        var position = enemy.transform.position;
        enemy.transform.position = Vector3.MoveTowards(
            position, enemy.MoveDestination, enemy.MoveSpeed * deltaTime);
    }
}
