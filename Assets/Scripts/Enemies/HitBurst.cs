using UnityEngine;

// A small fan of tapered scarf-colored streaks. Reuse its lines on the finishing hit.
internal sealed class HitBurst
{
    private readonly LineRenderer[] rays = new LineRenderer[7];
    private readonly Transform owner;
    private Vector3 origin;
    private float start, duration, direction;

    internal HitBurst(SpriteRenderer enemy)
    {
        owner = enemy.transform;
        for (int i = 0; i < rays.Length; ++i)
        {
            var ray = new GameObject("Hit glint").AddComponent<LineRenderer>();
            ray.transform.SetParent(owner, false);
            ray.gameObject.layer = enemy.gameObject.layer;
            ray.sharedMaterial = enemy.sharedMaterial;
            ray.sortingLayerID = enemy.sortingLayerID;
            ray.sortingOrder = enemy.sortingOrder + 3;
            ray.useWorldSpace = true;
            ray.positionCount = 2;
            ray.endWidth = 0f;
            rays[i] = ray;
        }
    }

    internal void Play(float side, bool finishing)
    {
        start = Time.time;
        duration = finishing ? .21f : .155f;
        direction = side;
        origin = owner.position + new Vector3(-side * .2f, .22f);
        foreach (var ray in rays) ray.enabled = true;
        Tick();
    }

    internal void Tick()
    {
        if (duration == 0) return;
        float progress = Mathf.Clamp01((Time.time - start) / duration);
        float fade = 1 - progress;
        float strength = duration / .155f;
        for (int i = 0; i < rays.Length; i++)
        {
            var ray = rays[i];
            if (progress >= 1f) { ray.enabled = false; continue; }
            float angle = (i * 51f + 12f) * Mathf.Deg2Rad;
            var axis = new Vector3(direction * Mathf.Cos(angle), Mathf.Sin(angle));
            float distance = strength * (.07f + (1f - fade * fade) * (.55f + .12f * (i % 3)));
            Vector3 point = origin + axis * distance;
            ray.SetPosition(0, point);
            ray.SetPosition(1, point + axis * (strength * fade * (i % 2 == 0 ? .45f : .28f)));
            ray.startWidth = .105f * fade;
            ray.startColor = new Color(1f, .96f, .73f, fade);
            ray.endColor = new Color(1f, .57f, .34f, fade);
        }
        if (progress >= 1f) duration = 0f;
    }
}
