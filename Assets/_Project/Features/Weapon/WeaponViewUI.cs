using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class WeaponViewUI : MonoBehaviour
{
    [Header("Equipped weapon")]
    [SerializeField] private Button reloadButton;
    [SerializeField] private Image currentIcon;
    [SerializeField] private TMP_Text gunNameText;
    [SerializeField] private TMP_Text currentAmmoText;
    [SerializeField] private TMP_Text maxAmmoText;
    [SerializeField] private Image reloadProgress;

    [Header("Next weapon")]
    [SerializeField] private Button switchButton;
    [SerializeField] private Image nextIcon;

    [Header("Low ammo")]
    [SerializeField, Range(0.01f, 1f)] private float lowAmmoThreshold = 0.3f;
    [SerializeField] private Color lowAmmoColor = Color.red;

    public Button ReloadButton => reloadButton;
    public Button SwitchButton => switchButton;

    private Color? normalAmmoColor;
    private WeaponSlot displayedSlot;
    private int displayedAmmo;
    private Tween ammoTween;

    public void Refresh(WeaponSlot current, WeaponSlot next)
    {
        SetIcon(nextIcon, next);
        switchButton.gameObject.SetActive(next?.Data != null);
        if (!current?.Data)
        {
            reloadButton.gameObject.SetActive(false);
            displayedSlot = null;
            return;
        }

        reloadButton.gameObject.SetActive(true);
        SetIcon(currentIcon, current);
        gunNameText.text = current.Data.DisplayName;
        maxAmmoText.SetText("{0}", current.Data.BaseAmmo);
        currentAmmoText.SetText("{0}", current.CurrentAmmo);

        float ratio = (float)current.CurrentAmmo / Mathf.Max(1, current.Data.BaseAmmo);
        float warning = Mathf.InverseLerp(lowAmmoThreshold, 0f, ratio);
        normalAmmoColor ??= currentAmmoText.color;
        currentAmmoText.color = Color.Lerp(normalAmmoColor.Value, lowAmmoColor, warning);

        if (current != displayedSlot)
            ResetAmmoAnimation();
        else if (displayedAmmo != current.CurrentAmmo)
            PlayAmmoAnimation();

        displayedSlot = current;
        displayedAmmo = current.CurrentAmmo;
        reloadProgress.gameObject.SetActive(current.IsReloading);
        currentIcon.gameObject.SetActive(!current.IsReloading);
        UpdateReloadProgress();
    }

    public void Clear()
    {
        displayedSlot = null;
        ResetAmmoAnimation();
        reloadButton.gameObject.SetActive(false);
        switchButton.gameObject.SetActive(false);
    }

    private static void SetIcon(Image image, WeaponSlot slot)
    {
        image.sprite = slot?.Data ? slot.Data.Icon : null;
        image.enabled = image.sprite != null;
    }

    private void LateUpdate()
    {
        if (displayedSlot?.IsReloading == true)
            UpdateReloadProgress();
    }

    private void UpdateReloadProgress()
    {
        if (displayedSlot.IsReloading)
            reloadProgress.fillAmount = 1f - Mathf.Clamp01(displayedSlot.ReloadRemaining / displayedSlot.Data.ReloadTime);
    }

    private void PlayAmmoAnimation()
    {
        ResetAmmoAnimation();
        ammoTween = currentAmmoText.rectTransform.DOPunchScale(Vector3.one * 0.15f, 0.15f, 1, 0f);
    }

    private void ResetAmmoAnimation()
    {
        ammoTween?.Kill();
        ammoTween = null;
        currentAmmoText.rectTransform.localScale = Vector3.one;
    }

    private void OnDisable() => ResetAmmoAnimation();
}
