using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDieBehaviour : StateMachineBehaviour
{
    private bool done;
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (!done && stateInfo.normalizedTime > .98)
        {
            done = true;
            GameManager.instance.GameOver();
        }
    }
}
