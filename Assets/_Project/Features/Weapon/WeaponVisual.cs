using UnityEngine;

[DisallowMultipleComponent]
public sealed class WeaponVisual : MonoBehaviour
{
    [SerializeField] private Transform holder;
    [SerializeField] private SoldierVisual soldierVisual;

    private GameObject currentModel;

    public void Show(WeaponData data)
    {
        if (currentModel)
        {
            currentModel.SetActive(false);
            Destroy(currentModel);
            currentModel = null;
        }

        if (soldierVisual)
            soldierVisual.SetWeaponAnimation(data ? data.AnimationOverride : null);

        if (data && data.VisualPrefab)
            currentModel = Instantiate(data.VisualPrefab, holder);
    }

    public void Clear() => Show(null);
}
