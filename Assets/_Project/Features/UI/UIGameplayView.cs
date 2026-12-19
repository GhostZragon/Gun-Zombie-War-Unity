using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

public class UIGameplayView : UIViewBase
{
    [SerializeField, Required] private PlayerHealthView healthView;
    [SerializeField, Required] private TMP_Text killText;
    [SerializeField, Required] private TMP_Text waveText;

    public PlayerHealthView HealthView => healthView;

    public void SetKills(int count) => killText.SetText("{0}", count);

    public void SetWave(int current, int total)
    {
        waveText.text = $"WAVE {current:00} / {total:00}";
    }
}
