using Sirenix.OdinInspector;
using UnityEngine;
public class UIGameplayView : UIViewBase
{
    [SerializeField, Required] private PlayerHealthView healthView;
    public PlayerHealthView HealthView => healthView;
}
