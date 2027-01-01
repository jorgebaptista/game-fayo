// Copy into Assets only in a disposable Windows test project. See docs/build.md.
using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using Menu = UIManagerScript.Menu;

/// <summary>Exercises the standalone launch, depth mix and ending without driving the desktop.</summary>
public sealed class ReleaseSmoke : MonoBehaviour
{
    private bool failed;

    private void OnEnable() => Application.logMessageReceived += CheckLog;
    private void OnDisable() => Application.logMessageReceived -= CheckLog;

    private void CheckLog(string message, string stack, LogType type)
    {
        if (failed || type == LogType.Log || type == LogType.Warning) return;
        failed = true;
        StopAllCoroutines();
        Application.Quit(1);
    }

    private void Update()
    {
        if (!failed && Time.realtimeSinceStartup > 90f)
            Debug.LogError("FAILED overall timeout");
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void StartProbe()
    {
        AudioListener.volume = 0f;
        var host = new GameObject("Release smoke");
        DontDestroyOnLoad(host);
        host.AddComponent<ReleaseSmoke>();
    }

    private static IEnumerator Expect(Func<bool> ready, string check, float timeout = 8f)
    {
        float deadline = Time.realtimeSinceStartup + timeout;
        while (!ready())
        {
            if (Time.realtimeSinceStartup > deadline)
            {
                Debug.LogError("FAILED " + check);
                // Never resume the calling coroutine after a failed check.
                while (true) yield return null;
            }
            yield return null;
        }
        Debug.Log("PASS " + check);
    }

    private IEnumerator Start()
    {
        yield return null;
        var ui = FindFirstObjectByType<UIManagerScript>();
        yield return Expect(() => ui.Current == Menu.Studio, "studio");
        yield return Expect(() => ui.Current == Menu.Title, "title", 15f);
        ui.Confirm();
        yield return Expect(() => ui.Current == Menu.Playing && Time.timeSinceLevelLoad > 3, "play", 15f);
        var music = FindFirstObjectByType<LevelAmbience>();
        var sources = music.GetComponents<AudioSource>();
        AudioSource Track(string name) => sources.Single(s => s.clip && s.clip.name == name);
        var forest = Track("FayoForest");
        var cave = Track("FayoCave");
        var wind = Track("audio_amb_wind1");
        bool Mix(float f, float c) => Mathf.Abs(forest.volume - f) < .005f && Mathf.Abs(cave.volume - c) < .005f;
        yield return Expect(() => forest.loop && cave.loop && forest.clip.samples == cave.clip.samples &&
            forest.clip.frequency == cave.clip.frequency && Mix(.28f, 0) && wind.volume > .6f, "forest");
        // A headless player can have no audio device. Only claim sample sync with a running DSP.
        bool hasDevice = AudioSettings.dspTime > 0;
        bool Aligned() => forest.isPlaying && cave.isPlaying && forest.timeSamples > 0 &&
            cave.timeSamples > 0 && Mathf.Abs(forest.timeSamples - cave.timeSamples) < 2048;
        if (hasDevice) yield return Expect(Aligned, "music playback and alignment");
        else Debug.Log("SKIP audio device absent");
        var follow = typeof(LevelAmbience).GetField("player",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        var hero = (Transform)follow.GetValue(music);
        var probe = new GameObject("Depth probe");
        follow.SetValue(music, probe.transform);
        probe.transform.position = Vector3.down * 15f;
        yield return Expect(() => Mix(.14f, .09f), "halfway");
        if (hasDevice) yield return Expect(Aligned, "halfway alignment");
        probe.transform.position = Vector3.down * 28f;
        yield return Expect(() => Mix(0, .18f) && wind.volume < .15f, "cave");
        if (hasDevice) yield return Expect(Aligned, "cave alignment");
        ui.TogglePause();
        yield return null;
        yield return Expect(() => ui.Current == Menu.Paused && Mix(0, .18f), "pause");
        ui.TogglePause();
        follow.SetValue(music, hero);
        Destroy(probe);
        yield return Expect(() => Mix(.28f, 0), "backtrack");
        FindFirstObjectByType<TriggerCaveFirstCamScript>().SendMessage("OnTriggerEnter2D", hero.GetComponent<Collider2D>());
        Camera.main.GetComponent<CameraScript>().SetupRealLimits(Camera.main,
            new Vector2(207f, -24.8f), new Vector2(89.84f, -34.82f));
        var body = hero.GetComponent<Rigidbody2D>();
        body.position = new Vector2(200.45f, -31.8f);
        body.WakeUp();
        Camera.main.transform.position = new Vector3(199f, -29.8f, Camera.main.transform.position.z);
        yield return Expect(() => hero.position.x > 200 && Mix(0, .18f), "key approach");
        hero.SendMessage("TryGrabKey");
        yield return Expect(() => ui.Current == Menu.Victory, "ending");
        ui.Confirm();
        yield return Expect(() => !ui && !forest && !cave && FindFirstObjectByType<UIManagerScript>()?.Current == Menu.Playing,
            "replay and release old sources");
        if (failed) yield break;
        Debug.Log("FAYO SMOKE PASSED");
        Application.Quit(0);
    }
}
