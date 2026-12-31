using UnityEngine;

/// <summary>Connect the player exactly once when the scarf finishes extending.</summary>
public class PlayerScarfAttachBehaviour : StateMachineBehaviour
{
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.GetComponentInParent<PlayerScript>().AttachToBranch();
    }
}
