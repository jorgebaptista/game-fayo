using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DashBugFixBehaviour : StateMachineBehaviour
{
    private PlayerScript playerScript;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo animatorStateInfo, int layerIndex)
    {
        playerScript = playerScript ?? animator.GetComponent<PlayerScript>();
    }

    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (stateInfo.normalizedTime > 0.98) playerScript.CanStopDash = true;
    }

    public override void OnStateExit(Animator animator, AnimatorStateInfo animatorStateInfo, int layerIndex)
    {
        playerScript.CanStopDash = false;
    }
}
