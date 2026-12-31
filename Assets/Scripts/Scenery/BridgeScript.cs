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
    private AudioSource treeSource;
    private bool paused;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        target = GetComponent<Collider2D>();
        hint = new InteractionHint(transform);
        // Both sides of the crossing reference the same tree.
        if (bridgeAnimator.TryGetComponent<AudioSource>(out treeSource)) return;
        treeSource = bridgeAnimator.gameObject.AddComponent<AudioSource>();
        treeSource.playOnAwake = false;
        treeSource.loop = false;
        treeSource.spatialBlend = 0f;
        treeSource.clip = Resources.Load<AudioClip>("audio_interact_treefall");
        if (!treeSource.clip) Debug.LogError("Missing tree fall sound.", this);
    }

    private void LateUpdate()
    {
        var bounds = target.bounds;
        bool near = !bridgeAnimator.enabled && bounds.SqrDistance(player.position) < 4f;
        hint.Update(near ? "Left Ctrl   Strike" : null, bounds.center + Vector3.up * 2.4f, 0.8f);

        if (Time.timeScale == 0f && treeSource.isPlaying)
        {
            treeSource.Pause();
            paused = true;
        }
        else if (paused && Time.timeScale > 0f)
        {
            treeSource.UnPause();
            paused = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerAttack") && !bridgeAnimator.enabled)
        {
            bridgeAnimator.enabled = true;
            if (!treeSource.clip) return;
            // Skip the recording's silent lead-in. Its final thud lands at 1.27 s.
            treeSource.time = .4f;
            treeSource.Play();
        }
    }
}
