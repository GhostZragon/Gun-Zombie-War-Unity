using UnityEngine;

public class DamageTextPresenter : MonoBehaviour
{
    [SerializeField] private EnemyController enemy;
    [SerializeField] private Transform spawnPoint;

    private IDamageTextService damageTextService;

    public void Init(IDamageTextService damageTextService)
    {
        this.damageTextService = damageTextService;
    }

    private void OnEnable()
    {
        enemy.OnApplyDamage += DamageAppliedHandler;
    }

    private void OnDisable()
    {
        enemy.OnApplyDamage -= DamageAppliedHandler;
    }

    private void DamageAppliedHandler(float damage, DamageType damageType)
    {
        var data = DamageTextData.FromWorld(spawnPoint.position, damage.ToString(), damageType);
        if (damageTextService != null)
        {
            damageTextService.CreateDamageText(data);
            return;
        }

        GlobalEvent.Publish(new ShowDamageTextEvent(data));
    }
}
