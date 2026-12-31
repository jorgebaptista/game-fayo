using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BridgeScript : MonoBehaviour
{
    [SerializeField]
    private Animator bridgeAnimator;
    private Transform player;
    private Collider2D target;
    private InteractionHint hint;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        target = GetComponent<Collider2D>();
        hint = new InteractionHint(transform);
    }

    private void LateUpdate()
    {
        var bounds = target.bounds;
        bool near = !bridgeAnimator.enabled && bounds.SqrDistance(player.position) < 4f;
        hint.Update(near ? "Left Ctrl   Strike" : null, bounds.center + Vector3.up * 2.4f, 0.8f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerAttack"))
        {
            bridgeAnimator.enabled = true;
        }
    }
}
