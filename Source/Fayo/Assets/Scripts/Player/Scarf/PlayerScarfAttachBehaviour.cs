using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerScarfAttachBehaviour : StateMachineBehaviour
{
    private bool done;

    private ScarfScript scarfScript;

    public override void OnStateMachineEnter(Animator animator, int stateMachinePathHash)
    {
        done = false;

        scarfScript = scarfScript ?? animator.GetComponent<ScarfScript>();
    }

    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (!done && stateInfo.normalizedTime < 0.95)
        {
            done = true;

            animator.GetComponent<ScarfScript>().AttachToBranch();
        }
    }
}
