using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(menuName = "Configs/Enemy Data")]
public sealed class EnemyData : ScriptableObject
{
    [SerializeField] private string enemyId = "None";
    [SerializeField] private string displayName = "None";

    [SerializeField, BoxGroup("Base Stats"), MinValue(0f)]
    private float baseHp = 10f;

    [SerializeField, BoxGroup("Base Stats"), MinValue(0f)]
    private float baseAttack = 1f;

    [SerializeField, BoxGroup("Base Stats"), MinValue(0f)]
    private float baseDefense = 1f;

    [SerializeField, BoxGroup("Base Stats"), MinValue(0f)]
    private float baseAttackRange = 10f;

    [SerializeField, BoxGroup("Base Stats"), MinValue(0f)]
    private float baseAttackSpeed = 1f;

    [SerializeField, BoxGroup("Base Stats"), MinValue(0f)]
    private float baseMoveSpeed = 1f;

    [SerializeField, BoxGroup("Base Stats"), MinValue(0f)]
    private float detectRange = 20f;

    [SerializeField, BoxGroup("Base Stats"), Range(0f, 1f)]
    [Tooltip("Fraction of knockback distance resisted. 1 prevents all displacement.")]
    private float knockbackResistance;

    public float KnockbackResistance => Mathf.Clamp01(knockbackResistance);
    public float DetectRange => detectRange;
    public string EnemyId => enemyId;
    public string DisplayName => displayName;
    public float BaseHp => baseHp;
    public float BaseAttack => baseAttack;
    public float BaseDefense => baseDefense;
    public float BaseAttackRange => baseAttackRange;
    public float BaseAttackSpeed => baseAttackSpeed;
    public float BaseMoveSpeed => baseMoveSpeed;
}
