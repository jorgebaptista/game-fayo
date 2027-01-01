using System.Collections.Generic;
using UnityEngine;

// White masks like the original Resume, Restart and Quit paintings. Coordinates
// run down from the top of an 11 x 18 cell, including the projecting pen ends.
internal static class MenuLettering
{
    private const int Scale = 6;
    private static readonly Dictionary<string, Texture2D> Words = new();

    internal static Texture2D Get(string label)
    {
        if (Words.TryGetValue(label, out var cached) && cached) return cached;

        // Condense the long captions enough to clear the selection diamond.
        float stretch = label.Length > 7 ? 10f / 11f : 1f;
        int Advance(char c) => c == ' ' || c == '!' ? 5 : Mathf.RoundToInt(11 * stretch);
        int width = 0;
        foreach (char c in label) width += Advance(c) * Scale;
        const int height = 18 * Scale;
        var pixels = new Color32[width * height];
        // Keep even transparent texels white for clean filtered edges.
        for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color32(255, 255, 255, 0);

        int left = 0;
        foreach (char c in label)
        {
            if (c != ' ') Paint(char.ToUpperInvariant(c), left, width, pixels, stretch);
            left += Advance(c) * Scale;
        }
        var texture = new Texture2D(width, height, TextureFormat.RGBA32, true)
        {
            name = label, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear
        };
        texture.SetPixels32(pixels);
        texture.Apply(true, true);
        return Words[label] = texture;
    }

    private static void Paint(char letter, int left, int width, Color32[] pixels, float stretch)
    {
        // Slightly heavier horizontal sweeps and a subtle drift along each stem.
        void Stroke(params Vector2[] path)
        {
            for (int i = 1; i < path.Length; i++)
            {
                Vector2 a = path[i-1] * Scale;
                Vector2 b = path[i] * Scale;
                a.x *= stretch;
                b.x *= stretch;
                Vector2 d = b - a;
                float radius = Scale * (.83f + .2f * Mathf.Abs(d.normalized.x));
                int x0 = Mathf.Max(0, (int)Mathf.Min(a.x,b.x) - 8);
                int x1 = Mathf.Min(width-left, (int)Mathf.Max(a.x,b.x) + 9);
                int y0 = Mathf.Max(0, (int)Mathf.Min(a.y,b.y) - 8);
                int y1 = Mathf.Min(18*Scale, (int)Mathf.Max(a.y,b.y) + 9);
                for (int y = y0; y < y1; y++)
                {
                    float drift = .7f * Mathf.Sin(y*.09f + left);
                    for (int x = x0; x < x1; x++)
                    {
                        Vector2 p = new Vector2(x+.5f+drift, y+.5f) - a;
                        float t = Mathf.Clamp01(Vector2.Dot(p,d) / d.sqrMagnitude);
                        float coverage = radius + .5f - (p - d*t).magnitude;
                        int index = (18*Scale-1-y)*width + left + x;
                        byte alpha = (byte)(255 * Mathf.Clamp01(coverage));
                        if (alpha > pixels[index].a) pixels[index].a = alpha;
                    }
                }
            }
        }

        void Stem() => Stroke(new(2.6f,1.5f), new(2.4f,16.3f));
        void Bowl() => Stroke(new(1.3f,3), new(6,2.9f), new(8,3.6f), new(9,5),
            new(8.9f,7), new(7.5f,8.6f), new(5,9), new(1.5f,9));
        void OpenOval() => Stroke(new(9,4), new(7.6f,2.7f), new(5,2.4f), new(3,3.4f),
            new(1.8f,6), new(1.6f,10), new(2.3f,13), new(4,15), new(7,15.3f), new(9,14));
        switch (letter)
        {
            case 'A':
                Stroke(new(1.7f,15.7f), new(5.6f,1.5f), new(9.4f,16));
                Stroke(new(1.4f,11.4f), new(9.5f,11.2f)); break;
            case 'B':
                Stem(); Bowl();
                Stroke(new(5,9), new(8,9.7f), new(9.3f,11.5f), new(9,13.7f),
                    new(7,15), new(1.4f,15.2f)); break;
            case 'C': OpenOval(); break;
            case 'D':
                Stem();
                Stroke(new(1.4f,2.8f), new(5,2.8f), new(7.5f,4), new(9,6.6f),
                    new(9,11), new(7.6f,14), new(5,15), new(1.4f,15)); break;
            case 'E': case 'F':
                Stem();
                Stroke(new(1.4f,3), new(9.3f,2.8f));
                Stroke(new(1.5f,8.8f), new(8,9));
                if (letter == 'E') Stroke(new(1.4f,15), new(9.5f,15)); break;
            case 'G':
                OpenOval(); Stroke(new(9,14), new(9,9.5f), new(6,9.5f)); break;
            case 'H':
                Stroke(new(2,2), new(1.8f,16)); Stroke(new(9,1.8f), new(9,15.6f));
                Stroke(new(1.4f,9), new(9.5f,8.8f)); break;
            case 'I':
                Stroke(new(5.6f,1.6f), new(5.4f,16));
                Stroke(new(2,3), new(9,3)); Stroke(new(2,15), new(9,14.8f)); break;
            case 'K':
                Stem(); Stroke(new(9,2), new(2.6f,9), new(9.4f,16)); break;
            case 'L':
                Stem(); Stroke(new(1.4f,15.1f), new(9.4f,14.9f)); break;
            case 'M':
                Stroke(new(1.6f,16), new(1.8f,2.2f), new(5.6f,11),
                    new(9.2f,1.8f), new(9.4f,16.3f)); break;
            case 'N':
                Stroke(new(1.9f,16), new(2,2), new(9,15.7f), new(9.2f,1.7f)); break;
            case 'O':
                Stroke(new(5,2.4f), new(3,3.3f), new(1.8f,6), new(1.6f,10),
                    new(2.4f,13.5f), new(4,15.2f), new(6.6f,15.4f), new(8.5f,13.8f),
                    new(9.3f,10), new(9,5.8f), new(7.7f,3), new(5,2.4f)); break;
            case 'P': case 'R':
                Stem(); Bowl();
                if (letter == 'R') Stroke(new(5.7f,9), new(9.4f,16.4f)); break;
            case 'S':
                Stroke(new(8.8f,3.3f), new(6.7f,2.4f), new(4,2.6f), new(2.3f,4),
                    new(2,6), new(3,7.6f), new(7.8f,10), new(9,11.7f), new(8.7f,14),
                    new(7,15.3f), new(4,15.5f), new(1.8f,14.4f)); break;
            case 'T':
                Stroke(new(5.6f,1.4f), new(5.4f,16)); Stroke(new(1.4f,3), new(9.6f,3)); break;
            case 'U':
                Stroke(new(2,2), new(1.9f,12), new(2.7f,14.2f), new(4.5f,15.4f),
                    new(6.7f,15.4f), new(8.6f,14), new(9.1f,12), new(9,2.2f)); break;
            case 'V': Stroke(new(1.6f,2), new(5.6f,16), new(9.4f,1.8f)); break;
            case 'W':
                Stroke(new(1.5f,2), new(2.8f,15.7f), new(5.6f,7),
                    new(8.2f,16), new(9.5f,2)); break;
            case 'Y':
                Stroke(new(1.6f,1.9f), new(5.6f,9), new(9.4f,2.2f));
                Stroke(new(5.6f,9), new(5.4f,16.3f)); break;
            case '!':
                Stroke(new(2.6f,2), new(2.4f,11)); Stroke(new(2.5f,14.7f), new(2.5f,15.5f)); break;
            default: throw new System.ArgumentException("Missing menu glyph " + letter);
        }
    }
}
