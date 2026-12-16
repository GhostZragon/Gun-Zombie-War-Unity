using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(MeshRenderer))]
public sealed class VertexAnimationClipLength : MonoBehaviour
{
    private static readonly int clipLengthId = Shader.PropertyToID("_ClipLength");
    private static readonly int phaseOffsetId = Shader.PropertyToID("_PhaseOffset");

    [SerializeField] private AnimationClip sourceClip;
    [SerializeField, Min(0f)]
    [Tooltip("Loop duration in seconds. Zero uses the source clip duration.")]
    private float clipLengthSeconds;
    [SerializeField] private bool randomizePhaseOffset = true;
    [SerializeField, Range(0f, 1f)]
    [Tooltip("Offset in cycles when randomization is disabled.")]
    private float phaseOffset;

    private MeshRenderer meshRenderer;
    private MaterialPropertyBlock properties;
    private float? appliedLength;
    private float? randomPhaseOffset;
    private float? appliedPhaseOffset;

    private void OnEnable()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        properties ??= new MaterialPropertyBlock();
        ApplyClipLength();
        ApplyPhaseOffset();
    }

    private void LateUpdate()
    {
        ApplyClipLength();
        ApplyPhaseOffset();
    }

    private void OnDisable()
    {
        RestoreClipLength();
        RestoreMaterialValue(phaseOffsetId);
        appliedPhaseOffset = null;
    }

    private void RestoreClipLength()
    {
        if (!appliedLength.HasValue)
        {
            return;
        }

        RestoreMaterialValue(clipLengthId);
        appliedLength = null;
    }

    public void SetClipLength(float seconds)
    {
        clipLengthSeconds = Mathf.Max(0f, seconds);
        if (isActiveAndEnabled)
        {
            ApplyClipLength();
        }
    }

    public void SetSourceClip(AnimationClip clip)
    {
        sourceClip = clip;
        if (isActiveAndEnabled)
        {
            ApplyClipLength();
        }
    }

    private void ApplyClipLength()
    {
        var length = clipLengthSeconds;
        if (length <= 0f && sourceClip != null)
        {
            length = sourceClip.length;
        }

        if (length <= 0f)
        {
            RestoreClipLength();
            return;
        }

        if (appliedLength == length)
        {
            return;
        }

        WriteFloat(clipLengthId, length);
        appliedLength = length;
    }

    private void ApplyPhaseOffset()
    {
        var offset = phaseOffset;
        if (randomizePhaseOffset)
        {
            // Keep the same phase when the stress test reuses this renderer.
            randomPhaseOffset ??= Random.value;
            offset = randomPhaseOffset.Value;
        }

        if (appliedPhaseOffset == offset)
        {
            return;
        }

        WriteFloat(phaseOffsetId, offset);
        appliedPhaseOffset = offset;
    }

    private void RestoreMaterialValue(int propertyId)
    {
        var material = meshRenderer.sharedMaterial;
        var value = material != null && material.HasProperty(propertyId)
            ? material.GetFloat(propertyId)
            : 0f;
        WriteFloat(propertyId, value);
    }

    private void WriteFloat(int propertyId, float value)
    {
        meshRenderer.GetPropertyBlock(properties);
        properties.SetFloat(propertyId, value);
        meshRenderer.SetPropertyBlock(properties);
    }
}
