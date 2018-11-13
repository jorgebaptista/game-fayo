using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDeathBehaviour : StateMachineBehaviour
{
    private EnemyScript enemyScript;

    private bool done = false;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        enemyScript = enemyScript ?? animator.GetComponent<EnemyScript>();
    }

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo animatorStateInfo, int layerIndex)
    {
        if (animatorStateInfo.normalizedTime > 0.99 && !done)
        {
            enemyScript.StartFade();
            done = true;
        }
    }
}
