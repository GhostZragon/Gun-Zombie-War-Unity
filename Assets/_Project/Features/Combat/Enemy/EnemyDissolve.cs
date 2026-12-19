using DG.Tweening;
using UnityEngine;

public class EnemyDissolve : MonoBehaviour
{
    [SerializeField] private Renderer[] targets;
    [SerializeField] private Material dissolveMaterial;
    [SerializeField, Min(0f)] private float delay = 0.5f;
    [SerializeField, Min(0f)] private float duration = 1.5f;

    private static readonly int DissolveAmount = Shader.PropertyToID("_DissolveAmount");

    private static readonly int DissolveSeed = Shader.PropertyToID("_DissolveSeed");

    private Material[] originals;
    private MaterialPropertyBlock block;
    private bool isDissolving;

    public float Delay => delay;

    private void Awake()
    {
        block = new MaterialPropertyBlock();
        originals = new Material[targets.Length];

        for (int i = 0; i < targets.Length; i++)
        {
            if (targets[i])
                originals[i] = targets[i].sharedMaterial;
        }
    }

    public Tween CreateTween()
    {
        return DOVirtual.Float(0f, 1f, duration, Apply)
            .SetEase(Ease.Linear).OnStart(Begin);
    }

    private void Begin()
    {
        if (!dissolveMaterial) return;

        isDissolving = true;

        block.Clear();
        block.SetFloat(DissolveSeed, Random.Range(0, 4096));

        foreach (var target in targets)
        {
            if (!target) continue;

            target.sharedMaterial = dissolveMaterial;
        }

        Apply(0f);
    }

    private void Apply(float progress)
    {
        if (!isDissolving) return;

        block.SetFloat(DissolveAmount, progress);

        foreach (var target in targets)
        {
            if (!target) continue;

            target.SetPropertyBlock(block, 0);
        }
    }

    private void OnDisable()
    {
        if (!isDissolving) return;

        isDissolving = false;

        for (int i = 0; i < targets.Length; i++)
        {
            if (!targets[i]) continue;

            targets[i].SetPropertyBlock(null, 0);
            targets[i].sharedMaterial = originals[i];
        }
    }
}