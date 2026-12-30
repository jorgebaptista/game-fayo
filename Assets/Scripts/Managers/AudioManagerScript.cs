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

    public void Play(GameObject author, AudioSource source = null)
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
        source.PlayOneShot(variation.clip, level * variation.gain);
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

    private void Awake()
    {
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

    public void PlaySound(string soundName, GameObject author, AudioSource source = null)
    {
        foreach (Sound sound in sounds)
        {
            if (sound.name == soundName)
            {
                sound.Play(author, source);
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
        if (musicAudioSource) musicAudioSource.Stop();
        if (sFXAudioSource) sFXAudioSource.Stop();
        if (playerAudioSource) playerAudioSource.Stop();
        if (enemiesAudioSource) enemiesAudioSource.Stop();
    }
}
