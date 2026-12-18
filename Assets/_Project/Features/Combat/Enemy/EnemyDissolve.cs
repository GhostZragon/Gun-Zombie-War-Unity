using DG.Tweening;
using UnityEngine;

public class EnemyDissolve : MonoBehaviour
{
    [SerializeField] private Material dissolveMaterial;
    [SerializeField, Min(0f)] private float delay = 0.5f;
    [SerializeField, Min(0f)] private float duration = 0.8f;

    private static readonly int DissolveAmount = Shader.PropertyToID("_DissolveAmount");
    private static readonly int DissolveSeed = Shader.PropertyToID("_DissolveSeed");
    private MaterialPropertyBlock block;
    private SkinnedMeshRenderer mesh;
    private Material original;
    private Tween tween;

    private void Awake()
    {
        block = new();
        mesh = GetComponentInChildren<SkinnedMeshRenderer>(true);
    }

    public void Play(TweenCallback onComplete)
    {
        if (!mesh || !dissolveMaterial || duration <= 0f)
        {
            tween = DOVirtual.DelayedCall(delay, onComplete, false);
            return;
        }

        original = mesh.sharedMaterial;
        tween = DOVirtual.Float(0f, 1f, duration, Apply)
            .SetDelay(delay)
            .SetEase(Ease.Linear)
            .OnStart(Begin)
            .OnComplete(onComplete);
    }

    private void Begin()
    {
        block.SetFloat(DissolveSeed, Random.Range(0, 4096));
        mesh.sharedMaterial = dissolveMaterial;
    }

    private void Apply(float progress)
    {
        block.SetFloat(DissolveAmount, progress);
        mesh.SetPropertyBlock(block, 0);
    }

    private void OnDisable()
    {
        tween?.Kill();
        tween = null;
        if (!mesh || !original) return;

        mesh.SetPropertyBlock(null, 0);
        mesh.sharedMaterial = original;
        original = null;
    }
}