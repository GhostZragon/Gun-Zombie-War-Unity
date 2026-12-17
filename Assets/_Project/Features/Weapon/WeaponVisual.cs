using UnityEngine;

[DisallowMultipleComponent]
public sealed class WeaponVisual : MonoBehaviour
{
    [SerializeField] private Transform holder;
    [SerializeField] private SoldierVisual soldierVisual;

    private GameObject currentModel;
    private WeaponRuntime runtime;

    public Transform Muzzle => runtime ? runtime.Muzzle : null;

    public void PlayShot(Vector3 origin, Vector3 end)
    {
        if (runtime)
        {
            runtime.PlayShot(origin, end);
        }
    }

    public void Show(WeaponData data)
    {
        if (currentModel)
        {
            currentModel.SetActive(false);
            Destroy(currentModel);
            currentModel = null;
            runtime = null;
        }

        if (soldierVisual)
            soldierVisual.SetWeaponAnimation(data ? data.AnimationOverride : null);

        if (data && data.VisualPrefab)
        {
            currentModel = Instantiate(data.VisualPrefab, holder);
            currentModel.TryGetComponent(out runtime);
        }
    }

    public void Clear() => Show(null);
}
