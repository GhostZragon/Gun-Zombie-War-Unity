using DG.Tweening;
using UnityEngine;

public class EnemyFlashHurt : MonoBehaviour
{
    [SerializeField] private Renderer target;
    [SerializeField] private float duration = 0.1f;

    private static readonly int FlashID = Shader.PropertyToID("_FlashAmount");

    private MaterialPropertyBlock block;
    private Tween tween;

    private void Awake()
    {
        block = new MaterialPropertyBlock();
    }

    public void Play()
    {
        tween?.Kill();
        SetFlash(1f);
        tween = DOVirtual.Float(1f, 0f, duration, SetFlash).SetEase(Ease.OutQuad);
    }

    private void SetFlash(float value)
    {
        target.GetPropertyBlock(block);
        block.SetFloat(FlashID, value);
        target.SetPropertyBlock(block);
    }

    private void OnDisable()
    {
        tween?.Kill();
        SetFlash(0f);
    }
}
