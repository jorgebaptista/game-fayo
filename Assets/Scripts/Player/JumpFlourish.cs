using UnityEngine;

// Two curling brush strokes and a pair of flecks stay at the second takeoff point.
internal sealed class JumpFlourish
{
    private const float Duration = .28f;
    private readonly LineRenderer[] strokes = new LineRenderer[4];
    private Vector3 origin;
    private float start;
    private bool active;

    internal JumpFlourish(SpriteRenderer actor)
    {
        var taper = new AnimationCurve(new Keyframe(0, 0), new Keyframe(.36f, 1),
            new Keyframe(.72f, .52f), new Keyframe(1, 0));
        for (int i = 0; i < strokes.Length; i++)
        {
            var line = new GameObject("Jump wisp").AddComponent<LineRenderer>();
            line.transform.SetParent(actor.transform, false);
            line.sharedMaterial = actor.sharedMaterial;
            line.sortingLayerID = actor.sortingLayerID;
            line.sortingOrder = actor.sortingOrder - 1;
            line.useWorldSpace = true;
            line.widthCurve = taper;
            line.positionCount = i < 2 ? 17 : 5;
            line.enabled = false;
            strokes[i] = line;
        }
    }

    internal void Play(Vector3 at)
    {
        start = Time.time;
        origin = at;
        active = true;
        Tick();
    }

    internal void Tick()
    {
        if (!active) return;
        float progress = Mathf.Clamp01((Time.time - start) / Duration);
        float fade = 1f - progress;
        float spread = 1f - fade * fade;
        active = progress < 1f;
        for (int i = 0; i < strokes.Length; i++)
        {
            var line = strokes[i];
            line.enabled = active;
            if (!active) continue;
            float side = i % 2 == 0 ? -1f : 1f;
            bool fleck = i >= 2;
            line.widthMultiplier = (fleck ? .082f : .155f) * fade;
            line.startColor = new Color(.82f, .92f, 1f, fade);
            line.endColor = new Color(1f, .99f, .86f, fade);
            for (int j = 0; j < line.positionCount; j++)
            {
                float t = (float)j / (line.positionCount - 1);
                float angle = t * 3.9f;
                float x = fleck ? .37f + spread * .66f + t * .16f :
                    .03f + spread * .45f + .46f * Mathf.Sin(angle * .61f);
                float y = fleck ? .05f + spread * .24f + t * .14f :
                    .12f - .20f * Mathf.Cos(angle) + .05f * side * t - .16f * progress;
                line.SetPosition(j, origin + new Vector3(side * x, y, 0f));
            }
        }
    }
}
