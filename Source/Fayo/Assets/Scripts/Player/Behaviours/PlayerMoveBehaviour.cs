using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMoveBehaviour : StateMachineBehaviour
{
    [SerializeField]
    [Tooltip("Is this starting animation?")]
    bool init;
    [SerializeField]
    [Tooltip("Can player move while this animation is playing?")]
    bool canMove;

    PlayerScript playerScript;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        playerScript = playerScript ?? animator.GetComponent<PlayerScript>();

        if (!init) playerScript.ToggleMove(canMove);
    }

    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (init) playerScript.ToggleMove(true);
        else playerScript.ToggleMove(false);
    }
}