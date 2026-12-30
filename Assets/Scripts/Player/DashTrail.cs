using UnityEngine;

// Keep a few recent dash poses in world space. The player owns their lifetimes.
internal sealed class DashTrail
{
    private const float Lifetime = 0.105f;
    private const float Spacing = 0.58f;
    private readonly SpriteRenderer source;
    private readonly Pose[] poses = new Pose[3];
    private int next;
    private float lastX;
    private bool visible;

    private struct Pose
    {
        public SpriteRenderer sprite;
        public Vector3 position;
        public Quaternion rotation;
        public float time;
    }

    internal DashTrail(SpriteRenderer source)
    {
        this.source = source;
        for (int i = 0; i < poses.Length; i++)
        {
            var echo = new GameObject("Dash echo").AddComponent<SpriteRenderer>();
            echo.enabled = false;
            echo.gameObject.layer = source.gameObject.layer;
            echo.transform.SetParent(source.transform, false);
            echo.sharedMaterial = source.sharedMaterial;
            echo.sortingLayerID = source.sortingLayerID;
            echo.sortingOrder = source.sortingOrder - 1;
            poses[i].sprite = echo;
        }
    }

    internal void Begin() => lastX = float.NegativeInfinity;

    internal void Tick(bool dashing)
    {
        if (!dashing && !visible) return;
        if (dashing && Mathf.Abs(source.transform.position.x - lastX) >= Spacing)
        {
            ref Pose pose = ref poses[next];
            pose.time = Time.time;
            pose.position = source.transform.position;
            pose.rotation = source.transform.rotation;
            pose.sprite.sprite = source.sprite;
            pose.sprite.enabled = true;
            lastX = pose.position.x;
            next = (next + 1) % poses.Length;
        }

        visible = false;
        for (int i = 0; i < poses.Length; i++)
        {
            ref Pose pose = ref poses[i];
            if (!pose.sprite.enabled) continue;
            float opacity = 1f - (Time.time - pose.time) / Lifetime;
            pose.sprite.enabled = opacity > 0f;
            if (!pose.sprite.enabled) continue;
            visible = true;
            pose.sprite.transform.SetPositionAndRotation(pose.position, pose.rotation);
            pose.sprite.color = new Color(0.93f, 0.82f, 1f, 0.42f * opacity);
        }
    }
}
