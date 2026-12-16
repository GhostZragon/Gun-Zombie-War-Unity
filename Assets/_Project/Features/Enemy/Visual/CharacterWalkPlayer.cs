using UnityEngine;

[DisallowMultipleComponent]
public sealed class CharacterWalkPlayer : MonoBehaviour
{
    private const int BASE_LAYER = 0;
    private static readonly int walkStateHash = Animator.StringToHash("Base Layer.Walk");

    private Animator[] animators;

    public void PlayWalk(float normalizedTime = 0f)
    {
        animators ??= GetComponentsInChildren<Animator>(false);

        foreach (var animator in animators)
        {
            if (!animator.isActiveAndEnabled || animator.runtimeAnimatorController == null ||
                !animator.HasState(BASE_LAYER, walkStateHash))
            {
                continue;
            }

            var state = animator.IsInTransition(BASE_LAYER)
                ? animator.GetNextAnimatorStateInfo(BASE_LAYER)
                : animator.GetCurrentAnimatorStateInfo(BASE_LAYER);

            if (state.fullPathHash == walkStateHash)
            {
                continue;
            }

            animator.Play(walkStateHash, BASE_LAYER, Mathf.Clamp01(normalizedTime));
        }
    }
}
