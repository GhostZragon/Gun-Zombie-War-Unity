using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public sealed class SceneLoadingView : UIViewBase
{
    [FormerlySerializedAs("progressSlider")]
    [FormerlySerializedAs("SliderProgress")]
    [SerializeField, BoxGroup("Loading References"), Required]
    private Slider sliderProgress;

    public void Show(float progress)
    {
        sliderProgress.value = Mathf.Clamp01(progress);
        base.Show();
    }
}
