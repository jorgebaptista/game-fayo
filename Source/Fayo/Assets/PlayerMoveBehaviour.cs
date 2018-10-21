using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMoveBehaviour : StateMachineBehaviour
{
    [SerializeField]
    [Tooltip("Is this the initial animation?")]
    bool init;

    PlayerScript playerScript;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        playerScript = playerScript ?? animator.GetComponent<PlayerScript>();

        if (!init) playerScript.ToggleMove(false);
    }

    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (init) playerScript.ToggleMove(true);
    }
}