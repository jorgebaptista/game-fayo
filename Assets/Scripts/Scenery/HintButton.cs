using UnityEngine;
using UnityEngine.UI;

// Match the size and position of the world-space label at the current camera zoom.
internal sealed class HintButton : MonoBehaviour
{
    internal Text Label;
    internal FayoInput.Action Action;

    private void OnGUI()
    {
        if (Event.current.type != EventType.Repaint || Time.timeScale == 0f || Action == FayoInput.Action.None) return;
        var camera = Camera.main;
        if (!camera) return;
        var pos = camera.WorldToScreenPoint(transform.position);
        if (pos.z <= 0f) return;
        float pixels = camera.pixelHeight / (2 * camera.orthographicSize) * Mathf.Abs(transform.lossyScale.y);
        float h = pixels * Label.fontSize * 1.22f;
        float width = FayoInput.IsKeyboard(FayoInput.Current) && Action == FayoInput.Action.Light ? 2f : 1f;
        ControlArt.Button(new Vector2(pos.x - Label.preferredWidth * pixels / 2 - h * (.22f + width / 2),
            Screen.height - pos.y), h, FayoInput.Current, Action);
    }
}
