using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAirbornBehaviour : StateMachineBehaviour
{
    [SerializeField]
    [Tooltip("Is player airborne while this animation is playing?")]
    private bool airborne;

    private PlayerScript playerScript;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        playerScript = playerScript ?? animator.GetComponent<PlayerScript>();

        playerScript.ToggleAirborne(airborne);
    }
}
