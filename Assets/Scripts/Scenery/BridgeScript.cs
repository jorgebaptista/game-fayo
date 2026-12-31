using UnityEngine;

public class BridgeScript : MonoBehaviour
{
    [SerializeField] private Animator bridgeAnimator;
    private Transform player;
    private Collider2D target;
    private InteractionHint hint;
    private BridgeScript tree;
    private AudioSource sound;
    private Transform trunk;
    private bool paused;
    private int firstHit;
    private float hitTime;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        target = GetComponent<Collider2D>();
        hint = new InteractionHint(transform);
        // Both approaches share the trunk, its damage and a single audio source.
        tree = bridgeAnimator.GetComponentInChildren<BridgeScript>();
        if (tree != this) return;
        trunk = bridgeAnimator.transform.Find("Bridge_Top");
        sound = bridgeAnimator.gameObject.AddComponent<AudioSource>();
        sound.playOnAwake = false;
        sound.clip = Resources.Load<AudioClip>("audio_interact_treefall");
        if (!sound.clip) Debug.LogError("Missing tree fall sound.", this);
    }

    private void LateUpdate()
    {
        var bounds = target.bounds;
        bool near = !bridgeAnimator.enabled && bounds.SqrDistance(player.position) < 4f;
        string prompt = tree.firstHit == 0 ? "Left Ctrl ×2   /   Left Alt" : "One more strike";
        hint.Update(near ? prompt : null, bounds.center + Vector3.up * 2.4f, tree.firstHit == 0 ? .8f : .25f);
        if (tree != this) return;

        if (Time.timeScale == 0f && sound.isPlaying)
        {
            sound.Pause();
            paused = true;
        }
        else if (paused && Time.timeScale > 0f)
        {
            sound.UnPause();
            paused = false;
        }

        if (firstHit == 0 || bridgeAnimator.enabled) return;
        // A short flex leaves a permanent lean at the second key of the fall.
        float t = Time.time - hitTime;
        if (t <= .32f)
        {
            float lean = 2.6f * (1f - Mathf.Exp(-15f * t) * Mathf.Cos(36f * t));
            trunk.localRotation = Quaternion.Euler(0, 0, -lean);
        }
        if (sound.isPlaying)
        {
            sound.volume = .75f * (1f - Mathf.InverseLerp(.09f, .16f, t));
            if (t >= .16f) sound.Stop();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!bridgeAnimator.enabled && collision.CompareTag("PlayerAttack"))
            tree.Strike(collision.GetComponentInParent<PlayerScript>());
    }

    private void Strike(PlayerScript attacker)
    {
        if (!attacker || attacker.ScarfContactId == firstHit) return;
        if (firstHit == 0 && !attacker.IsHeavyContact)
        {
            firstHit = attacker.ScarfContactId;
            hitTime = Time.time;
            // Just the initial snap, without the landing thud.
            PlayWood(1.015f, 1f, .75f);
            return;
        }

        // A weakened tree is already leaning. Start both motion and audio at that pose.
        float skip = firstHit == 0 ? 0f : 5f / 60f;
        bridgeAnimator.enabled = true;
        bridgeAnimator.speed = .88f;
        bridgeAnimator.PlayInFixedTime("Base Layer.Bridge", 0, skip);
        PlayWood(.4f + skip, bridgeAnimator.speed, 1f);
    }

    private void PlayWood(float start, float pitch, float volume)
    {
        if (!sound.clip) return;
        sound.Stop();
        sound.pitch = pitch;
        sound.volume = volume;
        sound.time = start;
        sound.Play();
    }
}
