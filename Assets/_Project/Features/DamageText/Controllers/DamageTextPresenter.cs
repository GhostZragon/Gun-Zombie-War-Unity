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
        var service = damageTextService ?? DamageTextController.instance;
        if (service == null)
        {
            return;
        }

        var data = DamageTextData.FromWorld(spawnPoint.position, damage.ToString(), damageType);
        service.CreateDamageText(data);
    }
}
