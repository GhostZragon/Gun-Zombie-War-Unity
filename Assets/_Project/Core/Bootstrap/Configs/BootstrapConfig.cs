using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(menuName = "Tower Defend/Bootstrap Config", fileName = "BootstrapConfig")]
public sealed class BootstrapConfig : ScriptableObject
{
    public const int DEFAULT_TARGET_FRAME_RATE = 60;

    [SerializeField, BoxGroup("Application"), MinValue(1), SuffixLabel("FPS", true)]
    private int targetFrameRate = DEFAULT_TARGET_FRAME_RATE;

    [SerializeField, BoxGroup("Loading"), AssetsOnly, Required]
    private SceneLoadingView loadingPrefab;

    public int TargetFrameRate => Mathf.Max(1, targetFrameRate);
    public SceneLoadingView LoadingPrefab => loadingPrefab;
}
