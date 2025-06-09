using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSwingStartBehaviour : StateMachineBehaviour
{
    private PlayerScript playerScript;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo animatorStateInfo, int layerIndex)
    {
        playerScript = playerScript ?? animator.GetComponent<PlayerScript>();
    }

    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        //forgive me god and dignity
        playerScript.ToggleMove(false);
    }

    public override void OnStateExit(Animator animator, AnimatorStateInfo animatorStateInfo, int layerIndex)
    {
        playerScript.IsThrowingSwing = false;
    }
}
