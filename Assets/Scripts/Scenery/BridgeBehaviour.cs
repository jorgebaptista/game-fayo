using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BridgeBehaviour : StateMachineBehaviour
{
    private bool done;

    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (!done && stateInfo.normalizedTime >= 1f)
        {
            done = true;
            Camera.main.GetComponent<CameraScript>().ShakeCamera(.24f, .30f);
        }
    }
}
