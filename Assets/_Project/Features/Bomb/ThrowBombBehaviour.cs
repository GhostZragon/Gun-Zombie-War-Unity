using UnityEngine;

public sealed class ThrowBombBehaviour : StateMachineBehaviour
{
    [SerializeField, Range(0f, 0.9f)] private float releaseTime = 0.44f;

    private BombController controller;
    private bool hasReleased;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        controller = animator.GetComponentInParent<BombController>();
        hasReleased = false;
    }

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (hasReleased || stateInfo.normalizedTime < releaseTime) return;

        hasReleased = true;
        if (controller) controller.ReleaseBomb();
    }

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (controller) controller.EndThrow();
    }
}