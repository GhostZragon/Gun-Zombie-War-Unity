using DG.Tweening;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthView : MonoBehaviour
{
    [SerializeField] private Image healthFill;
    [SerializeField] private Image subHealthFill;
    [SerializeField] private TMP_Text healthText;

    [SerializeField] private float mainDuration = 0.25f;
    [SerializeField] private float trailDelay = 0.4f;
    [SerializeField] private float trailDuration = 0.5f;

    public void UpdateHealth(float current, float maximum)
    {
        if (healthText)
            healthText.SetText("{0} / {1}", Mathf.CeilToInt(current), Mathf.CeilToInt(maximum));
        UpdateHealth(current / maximum);
    }

    public void UpdateHealth(float percent)
    {
        percent = Mathf.Clamp01(percent);

        healthFill.DOKill();
        healthFill.DOFillAmount(percent, mainDuration).SetEase(Ease.OutCubic);

        if (subHealthFill != null)
        {
            subHealthFill.DOKill();

            if (percent > subHealthFill.fillAmount)
            {
                subHealthFill.DOFillAmount(percent, mainDuration).SetEase(Ease.OutCubic);
            }
            else
            {
                subHealthFill.DOFillAmount(percent, trailDuration)
                    .SetDelay(trailDelay)
                    .SetEase(Ease.InOutCubic);
            }
        }
    }

    [Button]
    private void RandomFill()
    {
        UpdateHealth(Random.Range(0f, 1f));
    }
}
