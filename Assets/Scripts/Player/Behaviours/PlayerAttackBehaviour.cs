using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttackBehaviour : StateMachineBehaviour
{
    private PlayerScript playerScript;

    [SerializeField]
    [Tooltip("Is this to enable collider?")]
    private bool canAttack;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        playerScript = playerScript ?? animator.GetComponent<PlayerScript>();

        if (canAttack) playerScript.ToggleAttack(true);
    }

    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // A recovery state may exit after the next windup has already locked movement.
        if (canAttack) playerScript.ToggleAttack(false);
    }
}
