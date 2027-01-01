using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum AudioType
{
    Music,
    Sfx,
    Player,
    Enemies
}

[System.Serializable]
public class Sound
{
    [Tooltip("Name of the sound file that will be called from other gameobjects. Must be written correctly.")]
    public string name;
    [System.Serializable]
    public class Variation
    {
        public AudioClip clip;
        [Range(0f, 4f)] public float gain = 1f;
    }

    [Tooltip("Rotate through these clips on successive plays. Gain balances the original recordings.")]
    public Variation[] variations;
    private int nextVariation;
    public AudioType type;

    private AudioSource audioSource;

    [Space]
    [Tooltip("Spatialize sound? If sound is centered on camera leave off. (Eg. Use for enemies or objects not always inside camera.)")]
    public bool spatialize = false;
    [Tooltip("Override object prefab Audio Source settings?")]
    public bool overrideAudioSource = false;
    [Tooltip("If Spatialize AND Override is ON")]
    public float minDistance = 3f, maxDistance = 10f;
    [Tooltip("For more control on the graph edit the prefab of the object itself.")]
    public AudioRolloffMode rolloffMode = AudioRolloffMode.Linear;

    [Space]
    [Tooltip("Randomize volume? If unchecked Min Volume variable will be ignored.")]
    public bool randomizeVol;
    [Range(0, 1)]
    public float volume = 0.7f;
    [Range(0.4f, 1)]
    [Tooltip("Will randomize between Min Volume and Volume IF Randomize Vol is ON")]
    public float minVolume = 0.5f;

    [Space]
    [Tooltip("Randomize pitch? If unchecked Min Pitch will be ignored.")]
    public bool randomizePitch;
    [Range(0.5f, 1.5f)]
    public float pitch = 1;
    [Range(0.5f, 1.5f)]
    [Tooltip("Will randomize between Min Pitch and Pitch if Randomize Pitch is on.")]
    public float minPitch = 0.5f;

    public void SetAudioSource(AudioSource _audioSource)
    {
        audioSource = _audioSource;
    }

    public void Play(GameObject author, AudioSource source = null, float gain = 1f)
    {
        if (variations == null || variations.Length == 0)
        {
            Debug.LogWarning($"No clips configured for {name}.", author);
            return;
        }

        if (spatialize && !source)
        {
            bool existing = author.TryGetComponent(out source);
            if (!existing) source = author.AddComponent<AudioSource>();
            if (!existing || overrideAudioSource)
            {
                source.spatialBlend = 1f;
                source.minDistance = minDistance;
                source.maxDistance = maxDistance;
                source.rolloffMode = rolloffMode;
            }
        }

        if (!source) source = audioSource;
        var variation = variations[nextVariation];
        nextVariation = (nextVariation + 1) % variations.Length;
        if (!source || variation == null || !variation.clip)
        {
            Debug.LogWarning($"Missing audio source or clip for {name}.", author);
            return;
        }

        float level = randomizeVol ? Random.Range(minVolume, volume) : volume;
        source.pitch = randomizePitch ? Random.Range(minPitch, pitch) : pitch;
        source.PlayOneShot(variation.clip, level * variation.gain * gain);
    }

    public void Stop()
    {
        if (audioSource) audioSource.Stop();
    }
}

public class AudioManagerScript : MonoBehaviour
{
    [Header("Audio Source References")]
    [Space]
    [SerializeField]
    private AudioSource musicAudioSource;
    [SerializeField]
    private AudioSource sFXAudioSource, playerAudioSource, enemiesAudioSource;

    [Header("Sounds")]
    [Space]
    [SerializeField]
    private Sound[] sounds;
    private LevelAmbience ambience;

    [Tooltip("World X where the first tones fade in and where they reach full volume.")]
    [SerializeField] private Vector2 melodicMovementRange = new Vector2(16f, 176f);
    public float MovementProgress { get; private set; }

#if UNITY_EDITOR || FAYO_AUDIO_PREVIEW
    // Preview the same scene at different mixes without advancing level progress.
    private float? previewMix;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1)) previewMix = 0f;
        if (Input.GetKeyDown(KeyCode.F2)) previewMix = 0.5f;
        if (Input.GetKeyDown(KeyCode.F3)) previewMix = 1f;
        if (Input.GetKeyDown(KeyCode.F4)) previewMix = null;
    }

    private void OnGUI()
    {
        if (!previewMix.HasValue) return;
        string mix = previewMix == 0f ? "Grass" : previewMix == 1f ? "Cave" : "Midway";
        GUI.Box(new Rect(12, 12, 250, 28), $"Movement audio   /   {mix}    ·    F4 Auto");
    }
#endif

    private void Awake()
    {
        if (!sFXAudioSource)
        {
            sFXAudioSource = gameObject.AddComponent<AudioSource>();
            sFXAudioSource.playOnAwake = false;
        }
        ambience = gameObject.AddComponent<LevelAmbience>();
        foreach (Sound sound in sounds)
        {
            switch (sound.type)
            {
                case AudioType.Music:
                    sound.SetAudioSource(musicAudioSource);
                    break;
                case AudioType.Sfx:
                    sound.SetAudioSource(sFXAudioSource);
                    break;
                case AudioType.Player:
                    sound.SetAudioSource(playerAudioSource);
                    break;
                case AudioType.Enemies:
                    sound.SetAudioSource(enemiesAudioSource);
                    break;
                default:
                    Debug.LogError("Type " + sound.type + " not found.");
                    break;
            }
        }
    }

    public void PlayMovement(string natural, string melodic, GameObject player)
    {
        // Keep the furthest mix when backtracking. The scene reload resets it.
        float progress = Mathf.InverseLerp(melodicMovementRange.x, melodicMovementRange.y, player.transform.position.x);
        MovementProgress = Mathf.Max(MovementProgress, progress);
        float mix = MovementProgress;
#if UNITY_EDITOR || FAYO_AUDIO_PREVIEW
        mix = previewMix ?? mix;
#endif
        PlaySound(natural, player, gain: Mathf.Lerp(1f, 0.45f, mix));
        if (mix > 0f) PlaySound(melodic, player, gain: mix);
    }

    public void PlaySound(string soundName, GameObject author, AudioSource source = null, float gain = 1f)
    {
        foreach (Sound sound in sounds)
        {
            if (sound.name == soundName)
            {
                sound.Play(author, source, gain);
                return;
            }
        }
        Debug.LogError($"Unknown sound: {soundName}.", author);
    }

    public void StopSound(string soundName)
    {
        foreach (Sound sound in sounds)
        {
            if (sound.name == soundName)
            {
                sound.Stop();
                return;
            }
        }
        Debug.LogError(soundName + " not found, please name the sounds correctly.");
    }

    public void StopAllSounds()
    {
        if (ambience) ambience.StopPlayback();
        if (musicAudioSource) musicAudioSource.Stop();
        if (sFXAudioSource) sFXAudioSource.Stop();
        if (playerAudioSource) playerAudioSource.Stop();
        if (enemiesAudioSource) enemiesAudioSource.Stop();
    }
}
