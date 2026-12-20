using UnityEngine;

public sealed class WeaponControllerView : MonoBehaviour
{
    [SerializeField] private WeaponViewUI mainWeaponView;
    private WeaponController controller;

    public void Bind(WeaponController source)
    {
        Disconnect();
        controller = source;
        if (isActiveAndEnabled)
            Connect();
    }

    public void Unbind()
    {
        Disconnect();
        controller = null;
        if (mainWeaponView)
            mainWeaponView.Clear();
    }

    private void OnEnable() => Connect();
    private void OnDisable() => Disconnect();

    private void Connect()
    {
        if (!controller || !mainWeaponView)
            return;

        controller.StateChanged += Refresh;
        mainWeaponView.ReloadButton.onClick.AddListener(Reload);
        mainWeaponView.SwitchButton.onClick.AddListener(SwitchWeapon);
        Refresh();
    }

    private void Disconnect()
    {
        if (!ReferenceEquals(controller, null))
            controller.StateChanged -= Refresh;

        if (!mainWeaponView)
            return;

        mainWeaponView.ReloadButton.onClick.RemoveListener(Reload);
        mainWeaponView.SwitchButton.onClick.RemoveListener(SwitchWeapon);
    }

    private void Reload()
    {
        if (controller && GameTime.Scale > 0f)
            controller.Reload();
    }

    private void SwitchWeapon()
    {
        if (controller)
            controller.SwitchNextWeapon();
    }

    private void Refresh()
    {
        mainWeaponView.Refresh(controller.CurrentSlot, controller.NextSlot);
    }
}
