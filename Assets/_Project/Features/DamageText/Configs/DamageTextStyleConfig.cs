using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(menuName = "Configs/Damage Text Style")]
public class DamageTextStyleConfig : ScriptableObject
{
    [FormerlySerializedAs("defaultStyle")]
    [SerializeField] private DamageTextStyle normalStyle = new(Color.white);
    [SerializeField] private DamageTextStyle criticalStyle = new(new Color(1f, 0.7f, 0.2f));

    public DamageTextStyle GetStyle(DamageType type)
    {
        return type switch
        {
            DamageType.Critical => criticalStyle,
            _ => normalStyle
        };
    }
}
