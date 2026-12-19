using UnityEngine;

public class AimStateBehaviour : StateMachineBehaviour
{
    private SoldierVisual visual;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        visual = animator.GetComponentInParent<SoldierVisual>();
    }

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (visual && !visual.IsAimReady && !animator.IsInTransition(layerIndex)) visual.SetAimReady(true);
    }
}
