using System;
using UnityEngine;
using Random = UnityEngine.Random;

[DisallowMultipleComponent]
[RequireComponent(typeof(MeshRenderer), typeof(VertexAnimationClipLength))]
public sealed class CharacterTestVertexAnimation : MonoBehaviour
{
    public enum AnimationType
    {
        Walk,
        Idle,
        Attack,
        Dead
    }

    [Serializable]
    private struct AnimationEntry
    {
        [SerializeField] private Material material;
        [SerializeField] private AnimationClip clip;

        public Material Material => material;
        public AnimationClip Clip => clip;
    }
    [SerializeField] private bool isRandomStartAnimation = false;
    [SerializeField] private AnimationType startingAnimation;
    [SerializeField] private AnimationEntry walk;
    [SerializeField] private AnimationEntry idle;
    [SerializeField] private AnimationEntry attack;
    [SerializeField] private AnimationEntry dead;

    private void Start()
    {
        if (isRandomStartAnimation)
        {
            startingAnimation = (AnimationType)Random.Range(0, 4);
        }
        Play(startingAnimation);
    }

    public void Play(AnimationType animationType)
    {
        var entry = animationType switch
        {
            AnimationType.Walk => walk,
            AnimationType.Idle => idle,
            AnimationType.Attack => attack,
            AnimationType.Dead => dead,
            _ => default
        };

        if (entry.Material == null || entry.Clip == null)
        {
            Debug.LogWarning($"Assign a VAT material and clip for {animationType}.", this);
            return;
        }

        GetComponent<MeshRenderer>().sharedMaterial = entry.Material;
        GetComponent<VertexAnimationClipLength>().SetSourceClip(entry.Clip);
    }
}
