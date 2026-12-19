using UnityEngine;
using UnityEngine.UI;

public sealed class WeaponControllerView : MonoBehaviour
{
    [SerializeField] private WeaponViewUI mainWeaponView;
    [SerializeField] private Image currentIcon;
    [SerializeField] private Image nextIcon;
    [SerializeField] private GameObject nextWeaponPanel;
    private WeaponController controller;

    public void Reload()
    {
        if (controller && GameTime.Scale > 0f)
            controller.Reload();
    }

    public void SwitchWeapon()
    {
        if (controller)
            controller.SwitchNextWeapon();
    }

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

        var next = controller.NextSlot;
        if (nextWeaponPanel)
            nextWeaponPanel.SetActive(next != null);
        SetIcon(currentIcon, controller.CurrentSlot);
        SetIcon(nextIcon, next);
    }

    private static void SetIcon(Image image, WeaponSlot slot)
    {
        if (!image)
            return;

        image.sprite = slot?.Data ? slot.Data.Icon : null;
        image.enabled = image.sprite != null;
    }
}
