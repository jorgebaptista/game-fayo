using UnityEngine;

/// <summary>Mixes Main's wind and music by depth and animates the light above the key.</summary>
public sealed class LevelAmbience : MonoBehaviour
{
    private Transform player;
    private EndTriggerScript key;
    private AudioSource wind, pickup;
    private SpriteRenderer glow;
    private Vector3 origin;
    private Color tint;
    private AudioSource forest, cave;
    private bool musicEnabled = true;

    private void Awake()
    {
        var hero = FindFirstObjectByType<PlayerScript>();
        if (!hero) return;
        player = hero.transform;
        gameObject.AddComponent<ForestDrift>();
        key = FindFirstObjectByType<EndTriggerScript>();
        wind = CreateSource("audio_amb_wind1", true);
        if (wind) wind.Play();
        pickup = CreateSource("audio_char_interactENDLVL", false);
        forest = CreateSource("FayoForest", true);
        cave = CreateSource("FayoCave", true);
        // Both recordings span the same loop. Keep them aligned even while one is silent.
        double start = AudioSettings.dspTime + .25;
        if (forest) forest.PlayScheduled(start);
        if (cave) cave.PlayScheduled(start);
        var overlay = GameObject.Find("caveluz2");
        if (overlay && overlay.TryGetComponent(out glow))
        {
            origin = glow.transform.localPosition;
            tint = glow.color;
        }
    }

    private AudioSource CreateSource(string resource, bool loop)
    {
        var clip = Resources.Load<AudioClip>(resource);
        if (!clip)
        {
            Debug.LogError($"Missing ambience resource: {resource}", this);
            return null;
        }
        var source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.clip = clip;
        source.loop = loop;
        if (loop) source.volume = 0f;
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
        if (Input.GetKeyDown(KeyCode.F9)) musicEnabled = !musicEnabled;
#endif
        if (forest) forest.volume = Mathf.MoveTowards(forest.volume, musicEnabled ? 0.28f * (1f - depth) : 0f, step * 0.28f);
        if (cave) cave.volume = Mathf.MoveTowards(cave.volume, musicEnabled ? 0.18f * depth : 0f, step * 0.18f);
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
        if (forest) forest.Stop();
        if (cave) cave.Stop();
    }
}
