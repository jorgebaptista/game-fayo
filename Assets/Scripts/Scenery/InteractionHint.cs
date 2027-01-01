using UnityEngine;
using UnityEngine.UI;

// Keep prompts attached to the scenery and out of the screen-space menus.
internal sealed class InteractionHint
{
    private readonly Transform owner;
    private Text label;
    private HintButton button;
    private float elapsed;

    internal InteractionHint(Transform owner)
    {
        this.owner = owner;
    }

    internal void Update(string message, Vector3 position, float delay = 0f,
        FayoInput.Action action = FayoInput.Action.None)
    {
        elapsed = message == null ? 0f : elapsed + Time.deltaTime;
        if (message == null || elapsed < delay || Time.timeScale == 0f)
        {
            if (label) label.gameObject.SetActive(false);
            return;
        }

        if (!label)
        {
            var root = new GameObject("Interaction Hint", typeof(RectTransform), typeof(Canvas));
            root.transform.SetParent(owner, true);
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingLayerName = "Foreground";
            canvas.sortingOrder = 100;
            var text = new GameObject("Prompt", typeof(RectTransform), typeof(Text), typeof(Outline));
            text.transform.SetParent(root.transform, false);
            label = text.GetComponent<Text>();
            button = text.AddComponent<HintButton>();
            button.Label = label;
            label.rectTransform.sizeDelta = new Vector2(640f, 90f);
            label.rectTransform.localScale = Vector3.one * 0.01f;
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = 36;
            label.fontStyle = FontStyle.Bold;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = new Color32(255, 246, 202, 255);
            label.raycastTarget = false;
            var outline = text.GetComponent<Outline>();
            outline.effectColor = new Color32(25, 16, 48, 240);
            outline.effectDistance = new Vector2(2.5f, -2.5f);
        }

        // The lever rotates during activation. Keep its confirmation upright.
        label.transform.parent.SetPositionAndRotation(position, Quaternion.identity);
        label.text = message;
        button.Action = action;
        label.rectTransform.localPosition = action == FayoInput.Action.None ? Vector3.zero : Vector3.right * .32f;
        label.gameObject.SetActive(true);
    }
}
