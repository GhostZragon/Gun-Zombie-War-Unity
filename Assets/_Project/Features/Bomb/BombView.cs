using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class BombView : MonoBehaviour
{
    [SerializeField] private BombController controller;
    [SerializeField] private Image cooldownFill;
    [SerializeField] private TMP_Text amountText;
    [SerializeField] private TMP_Text cooldownText;

    private int displayedSeconds = -1;

    public void Bind(BombController source)
    {
        if (controller == source) return;
        Disconnect();
        controller = source;
        if (isActiveAndEnabled) Connect();
    }

    private void OnEnable() => Connect();
    private void OnDisable() => Disconnect();

    private void Connect()
    {
        if (!controller) return;

        displayedSeconds = -1;
        controller.OnBombChanged += UpdateAmount;
        controller.OnCooldownChanged += UpdateCooldown;
        UpdateAmount(controller.CurrentBomb);
        UpdateCooldown(controller.RemainingTime);
    }

    private void Disconnect()
    {
        if (!controller) return;
        controller.OnBombChanged -= UpdateAmount;
        controller.OnCooldownChanged -= UpdateCooldown;
    }

    private void UpdateAmount(int amount) => amountText.SetText("{0}", amount);

    private void UpdateCooldown(float remainingTime)
    {
        cooldownFill.fillAmount = remainingTime / controller.Cooldown;

        int seconds = Mathf.CeilToInt(remainingTime);
        if (!cooldownText || seconds == displayedSeconds) return;

        displayedSeconds = seconds;
        cooldownText.gameObject.SetActive(seconds > 0);
        if (seconds > 0) cooldownText.SetText("{0}", seconds);
    }
}
