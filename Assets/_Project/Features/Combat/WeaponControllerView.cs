using UnityEngine;

public sealed class WeaponControllerView : MonoBehaviour
{
    [SerializeField] private WeaponViewUI mainWeaponView;
    [SerializeField] private WeaponViewUI subWeaponView;

    private WeaponController controller;

    public void Bind(WeaponController source)
    {
        if (controller == source)
            return;
        Unbind();
        controller = source;
       Connect();
            
    }

    public void Unbind()
    {
        Disconnect();
        controller = null;
    }

    private void OnEnable() => Connect();
    private void OnDisable() => Disconnect();

    private void Connect()
    {
        if (!controller)
            return;

        controller.WeaponChanged += OnWeaponChanged;
        OnWeaponChanged(controller.CurrentWeapon);
    }

    private void Disconnect()
    {
        if (!ReferenceEquals(controller, null))
            controller.WeaponChanged -= OnWeaponChanged;

        if (mainWeaponView)
            mainWeaponView.Unbind();
    }

    private void OnWeaponChanged(Weapon weapon)
    {
        if (mainWeaponView)
            mainWeaponView.Bind(weapon);
    }
}