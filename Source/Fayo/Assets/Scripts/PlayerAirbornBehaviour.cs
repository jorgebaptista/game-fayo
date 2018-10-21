using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAirbornBehaviour : StateMachineBehaviour
{
    [SerializeField]
    [Tooltip("Can player move in air while this animation is playing?")]
    bool canMove;

    PlayerScript playerScript;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        playerScript = playerScript ?? animator.GetComponent<PlayerScript>();

        playerScript.ToggleCanMoveInAir(canMove);
    }
}
