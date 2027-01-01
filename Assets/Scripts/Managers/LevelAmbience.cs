using UnityEngine;

/// <summary>Mixes Main's wind by depth and animates the light above the key.</summary>
public sealed class LevelAmbience : MonoBehaviour
{
    private Transform player;
    private EndTriggerScript key;
    private AudioSource wind, pickup;
    private SpriteRenderer glow;
    private Vector3 origin;
    private Color tint;
#if UNITY_EDITOR || FAYO_AUDIO_PREVIEW
    private AudioSource forest, cave;
    private bool preview = true;
#endif

    private void Awake()
    {
        var hero = FindFirstObjectByType<PlayerScript>();
        if (!hero) return;
        player = hero.transform;
        gameObject.AddComponent<ForestDrift>();
        key = FindFirstObjectByType<EndTriggerScript>();
        wind = CreateSource("audio_amb_wind1", true);
        pickup = CreateSource("audio_char_interactENDLVL", false);
#if UNITY_EDITOR || FAYO_AUDIO_PREVIEW
        // Optional local recordings in the preview project only.
        forest = CreateSource("FayoPreviewForest", true, optional: true);
        cave = CreateSource("FayoPreviewCave", true, optional: true);
#endif
        var overlay = GameObject.Find("caveluz2");
        if (overlay && overlay.TryGetComponent(out glow))
        {
            origin = glow.transform.localPosition;
            tint = glow.color;
        }
    }

    private AudioSource CreateSource(string resource, bool loop, bool optional = false)
    {
        var clip = Resources.Load<AudioClip>(resource);
        if (!clip)
        {
            if (!optional) Debug.LogError($"Missing ambience resource: {resource}", this);
            return null;
        }
        var source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.clip = clip;
        source.loop = loop;
        if (loop)
        {
            source.volume = 0f;
            source.Play();
        }
        return source;
    }

    private void Update()
    {
        // EndTrigger deactivates the key on pickup, even when the win screen freezes game time.
        if (key && !key.gameObject.activeSelf)
        {
            key = null;
            if (pickup) pickup.Play();
        }
        if (!player) return;
        // The forest floor ends around -6 and the lower cave opens around -24.
        float depth = Mathf.InverseLerp(-6f, -24f, player.position.y);
        float step = Time.unscaledDeltaTime / 2f;
        if (wind) wind.volume = Mathf.MoveTowards(wind.volume, Mathf.Lerp(0.75f, 0.1f, depth), step);
#if UNITY_EDITOR || FAYO_AUDIO_PREVIEW
        if ((forest || cave) && Input.GetKeyDown(KeyCode.F9)) preview = !preview;
        if (forest) forest.volume = Mathf.MoveTowards(forest.volume, preview ? 0.28f * (1f - depth) : 0f, step * 0.28f);
        if (cave) cave.volume = Mathf.MoveTowards(cave.volume, preview ? 0.18f * depth : 0f, step * 0.18f);
#endif
        if (glow)
        {
            float t = Time.timeSinceLevelLoad;
            glow.transform.localPosition = origin + Vector3.right * (0.12f * Mathf.Sin(t * 0.85f));
            Color color = tint;
            color.a *= 0.92f + 0.08f * Mathf.Sin(t * 1.7f);
            glow.color = color;
        }
    }

    /// <summary>Stop this scene's loops and prevent a pending key cue from playing.</summary>
    public void StopPlayback()
    {
        if (wind) wind.Stop();
        if (pickup) pickup.Stop();
        key = null;
#if UNITY_EDITOR || FAYO_AUDIO_PREVIEW
        if (forest) forest.Stop();
        if (cave) cave.Stop();
#endif
    }
}
