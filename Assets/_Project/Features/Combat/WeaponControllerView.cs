using UnityEngine;

public sealed class WeaponControllerView : MonoBehaviour
{
    [SerializeField] private WeaponViewUI mainWeaponView;
    private WeaponController controller;

    public void Bind(WeaponController source)
    {
        Unbind();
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
        if (!controller)
            return;

        controller.StateChanged -= Refresh;
        controller.StateChanged += Refresh;
        Refresh();
    }

    private void Disconnect()
    {
        if (ReferenceEquals(controller, null))
            return;

        controller.StateChanged -= Refresh;
    }

    private void Refresh()
    {
        if (mainWeaponView)
            mainWeaponView.Refresh(controller.CurrentSlot);
    }
}
