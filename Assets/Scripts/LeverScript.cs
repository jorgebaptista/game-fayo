using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeverScript : MonoBehaviour
{
    private Animator myAnimator;
    private PlayerScript player;
    private BoxCollider2D push;
    private Collider2D target;
    private InteractionHint hint;
    private float openedUntil;

    [SerializeField]
    private GameObject crystalBlock;

    private void Awake()
    {
        myAnimator = GetComponent<Animator>();
        target = GetComponent<Collider2D>();
    }

    private void Start()
    {
        player = FindFirstObjectByType<PlayerScript>();
        push = GameObject.FindGameObjectWithTag("Lever Trigger").GetComponent<BoxCollider2D>();
        hint = new InteractionHint(transform);
    }

    private void LateUpdate()
    {
        string message = null;
        if (Time.time < openedUntil) message = "Door open below";
        else if (target.enabled && player.IsOnLeverRoom) message = PushHint();
        hint.Update(message, transform.position + Vector3.up * 1.6f, target.enabled ? 4f : 0f,
            message == "Push" ? FayoInput.Action.Grab : FayoInput.Action.None);
    }

    private string PushHint()
    {
        // The push box is disabled until the animation event, so its bounds are empty.
        Vector3 center = push.transform.TransformPoint(push.offset);
        float reach = Mathf.Abs(center.x - player.transform.position.x);
        float distance = target.bounds.center.x - player.transform.position.x;
        float tolerance = target.bounds.extents.x + Mathf.Abs(push.transform.lossyScale.x) * push.size.x / 2f;
        if (Mathf.Abs(distance) < reach - tolerance) return "Step back";
        if (Mathf.Abs(distance) > reach + tolerance) return "Move closer";
        if (distance * player.transform.right.x < 0f) return "Face the lever";
        return "Push";
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (target.enabled && collision.CompareTag("Lever Trigger"))
        {
            myAnimator.enabled = true;

            crystalBlock.SetActive(false);
            var audioManager = FindFirstObjectByType<AudioManagerScript>();
            if (audioManager) audioManager.PlaySound("CaveDoor", gameObject);

            Camera.main.GetComponent<CameraScript>().ShakeCamera(2f, .1f);

            target.enabled = false;
            openedUntil = Time.time + 2f;
        }
    }
}
