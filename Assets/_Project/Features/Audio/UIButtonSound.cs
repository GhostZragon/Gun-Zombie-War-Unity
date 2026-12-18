using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
[DisallowMultipleComponent]
public sealed class UIButtonSound : MonoBehaviour
{
    private Button button;

    private void Awake() => button = GetComponent<Button>();
    private void OnEnable() => button.onClick.AddListener(PlayClick);
    private void OnDisable() => button.onClick.RemoveListener(PlayClick);

    private void PlayClick()
    {
        if (AudioController.Instance)
            AudioController.Instance.PlaySound(SoundName.UI_ButtonClick);
    }
}
