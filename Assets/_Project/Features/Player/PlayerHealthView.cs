using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthView : MonoBehaviour
{
    [SerializeField] private Image healthFill;

    public void UpdateHealth(float percent)
    {
        healthFill.fillAmount = percent;
    }
}
