public interface IAttackAction
{
    bool CanExecuteAttack(EnemyController enemy);
    void ExecuteAttack(EnemyController enemy, float deltaTime);
}
