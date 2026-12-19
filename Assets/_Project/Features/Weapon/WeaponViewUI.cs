using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

public sealed class WeaponViewUI : MonoBehaviour
{

    [Header("Weapon Info")]
    [SerializeField] private TMP_Text gunNameText;
    [SerializeField] private TMP_Text currentAmmoText;
    [SerializeField] private TMP_Text maxAmmoText;
    [SerializeField] private GameObject reloadIndicator;

    [Header("Low Ammo")]
    [SerializeField, Range(0.01f, 1f)] private float lowAmmoThreshold = 0.3f;
    [SerializeField] private Color lowAmmoColor = Color.red;

    private Color normalAmmoColor;
    private int? displayedAmmo;
    private bool initialized;

    public void Refresh(WeaponSlot slot)
    {
        if (!slot?.Data)
        {
            Clear();
            return;
        }

        if (!initialized)
        {
            normalAmmoColor = currentAmmoText.color;
            initialized = true;
        }

        gunNameText.text = slot.Data.DisplayName;
        maxAmmoText.SetText("{0}", slot.Data.BaseAmmo);
        currentAmmoText.SetText("{0}", slot.CurrentAmmo);
        float ratio = (float)slot.CurrentAmmo / Mathf.Max(1, slot.Data.BaseAmmo);
        float warning = Mathf.InverseLerp(lowAmmoThreshold, 0f, ratio);
        currentAmmoText.color = Color.Lerp(normalAmmoColor, lowAmmoColor, warning);
        reloadIndicator.SetActive(slot.IsReloading);

        if (displayedAmmo.HasValue && displayedAmmo != slot.CurrentAmmo)
            PlayAmmoAnim(currentAmmoText);
        displayedAmmo = slot.CurrentAmmo;
    }

    public void Clear()
    {
        displayedAmmo = null;
        if (initialized)
            currentAmmoText.color = normalAmmoColor;
        gunNameText.text = string.Empty;
        currentAmmoText.text = string.Empty;
        maxAmmoText.text = string.Empty;
        reloadIndicator.SetActive(false);
    }

    private void PlayAmmoAnim(TMP_Text ammoText)
    {
        ammoText.rectTransform.DOKill();
        ammoText.rectTransform.localScale = Vector3.one;

        ammoText.rectTransform.DOPunchScale(
            Vector3.one * 0.15f,
            0.15f,
            vibrato: 1,
            elasticity: 0f
        );
    }

    private void OnDisable()
    {
        currentAmmoText.rectTransform.DOKill();
        currentAmmoText.rectTransform.localScale = Vector3.one;
    }
}
