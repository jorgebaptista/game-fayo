using UnityEngine;
using System;

// Fayo uses Unity's legacy joystick indices on Windows. The driver reports the pad name.
internal static class FayoInput
{
    internal enum Device { Keyboard, Mac, PlayStation, Xbox }
    internal const int PageCount = 4;
    internal static bool IsKeyboard(Device pad) => pad == Device.Keyboard || pad == Device.Mac;
    private static Device Keyboard => KeyboardFor(Application.platform);
    internal static Device KeyboardFor(RuntimePlatform platform) =>
        platform == RuntimePlatform.OSXPlayer || platform == RuntimePlatform.OSXEditor ? Device.Mac : Device.Keyboard;
    internal enum Action { None, Move, Jump, Dash, Light, Heavy, Grab, Release, Pause, Select, Retry }
    private static string[] devices = Array.Empty<string>();
    private static float scanAt;
    private static int active = -1;
    internal static Device Current { get; private set; }

    internal static Device Identify(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return Keyboard;
        if (name.IndexOf("xbox", StringComparison.OrdinalIgnoreCase) >= 0 ||
            name.IndexOf("xinput", StringComparison.OrdinalIgnoreCase) >= 0) return Device.Xbox;
        return name.IndexOf("dualsense", StringComparison.OrdinalIgnoreCase) >= 0 ||
            name.IndexOf("dualshock", StringComparison.OrdinalIgnoreCase) >= 0 ||
            name.IndexOf("playstation", StringComparison.OrdinalIgnoreCase) >= 0 ||
            name.IndexOf("sony", StringComparison.OrdinalIgnoreCase) >= 0 ||
            name.IndexOf("wireless controller", StringComparison.OrdinalIgnoreCase) >= 0
                ? Device.PlayStation : Device.Xbox;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset()
    {
        devices = Array.Empty<string>();
        active = -1;
        Current = Keyboard;
        scanAt = 0;
    }

    private static void Refresh(string[] names)
    {
        bool changed = active < 0 || active >= names.Length ||
            string.IsNullOrEmpty(names[active]) || names[active] != devices[active];
        devices = names;
        if (!changed) return;
        active = Array.FindIndex(names, 0, Mathf.Min(8, names.Length), name => !string.IsNullOrWhiteSpace(name));
        Current = active < 0 ? Keyboard : Identify(names[active]);
    }

    internal static void Poll()
    {
        if (Time.unscaledTime >= scanAt)
        {
            scanAt = Time.unscaledTime + .75f;
            Refresh(Input.GetJoystickNames());
        }
        if (active < 0) return;
        if (Input.anyKeyDown)
        {
            for (int p = 0; p < Mathf.Min(8, devices.Length); p++)
            {
                if (string.IsNullOrEmpty(devices[p])) continue;
                for (int button = 0; button < 16; button++)
                {
                    if (!Input.GetKeyDown(KeyCode.Joystick1Button0 + p * 20 + button)) continue;
                    active = p;
                    Current = Identify(devices[p]);
                    return;
                }
            }
            if (!Input.GetMouseButtonDown(0)) Current = Keyboard;
        }
        if (IsKeyboard(Current) && !Input.anyKey &&
            (Mathf.Abs(Input.GetAxisRaw("Horizontal")) > .4f || Mathf.Abs(Input.GetAxisRaw("Vertical")) > .6f))
            Current = Identify(devices[active]);
    }

    internal static bool Pressed(Action action)
    {
        bool keyboard = action switch
        {
            Action.Jump => Input.GetButtonDown("Jump"),
#if UNITY_WEBGL && !UNITY_EDITOR
            // Avoid browser shortcuts involving Ctrl and Alt while moving.
            Action.Light => Input.GetKeyDown(KeyCode.J),
            Action.Heavy => Input.GetKeyDown(KeyCode.K),
            Action.Pause => Input.GetKeyDown(KeyCode.P) || Input.GetKeyDown(KeyCode.Escape),
#else
            Action.Light => Input.GetButtonDown("Melee"),
            Action.Heavy => Input.GetButtonDown("Ranged"),
            Action.Pause => Input.GetKeyDown(KeyCode.Escape),
#endif
            Action.Grab => Input.GetButtonDown("Grab"),
            Action.Dash => Input.GetButtonDown("Dash"),
            Action.Select => Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)
                || Input.GetButtonDown("Jump"),
            _ => false
        };
        return keyboard || PadPressed(action);
    }

    internal static bool PadPressed(Action action) => !IsKeyboard(Current) && active >= 0 &&
        Input.GetKeyDown(KeyCode.Joystick1Button0 + active * 20 + InputIndex(Current, action, Application.platform));

    // The browser reports standard gamepad positions for both controller families.
    // Keep the driver's indices separate from the button artwork shown to the player.
    internal static int InputIndex(Device pad, Action action, RuntimePlatform platform)
    {
        if (platform != RuntimePlatform.WebGLPlayer) return ButtonIndex(pad, action);
        return action == Action.Pause ? 9 : ButtonIndex(Device.Xbox, action);
    }

    internal static int ButtonIndex(Device pad, Action action) => action switch
    {
        Action.Jump or Action.Select => pad == Device.PlayStation ? 1 : 0,
        Action.Light => pad == Device.PlayStation ? 0 : 2,
        Action.Heavy => 3,
        Action.Grab => pad == Device.PlayStation ? 2 : 1,
        Action.Dash => 4,
        Action.Pause => pad == Device.PlayStation ? 9 : 7,
        _ => throw new ArgumentOutOfRangeException(nameof(action))
    };
}
