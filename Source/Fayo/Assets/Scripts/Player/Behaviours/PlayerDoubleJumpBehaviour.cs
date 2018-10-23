using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDoubleJumpBehaviour : StateMachineBehaviour
{
    [SerializeField]
    [Tooltip("Can player double jump after this animation starts?")]
    bool canDoubleJump;

    PlayerScript playerScript;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        playerScript = playerScript ?? animator.GetComponent<PlayerScript>();

        playerScript.ToggleCanDoubleJump(canDoubleJump);
    }
}
