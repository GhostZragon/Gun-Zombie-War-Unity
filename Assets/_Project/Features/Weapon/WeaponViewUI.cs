using TMPro;
using UnityEngine;
using UnityEngine.UI;


public sealed class WeaponViewUI : MonoBehaviour
{
    [Header("Weapon Info")]
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text currentAmmoText;
    [SerializeField] private TMP_Text maxAmmoText;
    [SerializeField] private GameObject reloadIndicator;

    [Header("Low Ammo")]
    [SerializeField, Range(0.01f, 1f)] private float lowAmmoThreshold = 0.3f;
    [SerializeField] private Color lowAmmoColor = Color.red;

    private Color normalAmmoColor;
    private Weapon boundWeapon;

    public void Bind(Weapon weapon)
    {
        if (!weapon || !weapon.Data)
        {
            Unbind();
            return;
        }

        if (!ReferenceEquals(boundWeapon, null))
            boundWeapon.StateChanged -= Refresh;
        else
            normalAmmoColor = currentAmmoText.color;

        boundWeapon = weapon;
        boundWeapon.StateChanged += Refresh;
        icon.sprite = weapon.Data.Icon;
        icon.enabled = icon.sprite != null;
        maxAmmoText.SetText("{0}", weapon.Data.BaseAmmo);
        Refresh();
    }

    private void Refresh()
    {
        var weapon = boundWeapon;
        if (!weapon || !weapon.Data)
            return;

        currentAmmoText.SetText("{0}", weapon.CurrentAmmo);
        float ratio = (float)weapon.CurrentAmmo / Mathf.Max(1, weapon.Data.BaseAmmo);
        float warning = Mathf.InverseLerp(lowAmmoThreshold, 0f, ratio);
        currentAmmoText.color = Color.Lerp(normalAmmoColor, lowAmmoColor, warning);
        reloadIndicator.SetActive(weapon.IsReloading);
    }

    private void OnDestroy()
    {
        if (!ReferenceEquals(boundWeapon, null))
            boundWeapon.StateChanged -= Refresh;
    }

    public void Unbind()
    {
        if (!ReferenceEquals(boundWeapon, null))
        {
            boundWeapon.StateChanged -= Refresh;
            boundWeapon = null;
            currentAmmoText.color = normalAmmoColor;
        }
        icon.sprite = null;
        icon.enabled = false;
        currentAmmoText.text = string.Empty;
        maxAmmoText.text = string.Empty;
        reloadIndicator.SetActive(false);
    }
}
