// Fresh Main Play Mode. unity command script eval --file Tests/MenuLettering.cs
using UnityEngine;
using System.Reflection;

var get = typeof(GameOverScript).Assembly.GetType("MenuLettering")
    .GetMethod("Get", BindingFlags.Static | BindingFlags.NonPublic);
Texture2D Art(string label) => (Texture2D)get.Invoke(null, new object[] { label });
foreach (string label in new[] { "Play", "How to Play", "Main Menu", "Back",
    "Paused", "Game Over", "Demo Complete", "Play Again", "Fayo" })
{
    var art = Art(label);
    if (!art || art != Art(label) || art.isReadable || art.mipmapCount < 2)
        throw new System.Exception("Expected a cached, uploaded menu texture for " + label);
}

// Evaluate the widest selected row against the rotated marker at 720p.
foreach (int width in new[] { 960, 1280 })
{
    foreach (bool title in new[] { true, false })
    {
        float rowWidth = 324 * (title ? Mathf.Min(1, width / 980f) : 1);
        float markerRight = 19 + 5 * Mathf.Sqrt(2);
        foreach (string label in new[] { "Play", "How to Play", "Main Menu", "Back", "Play Again" })
        {
            var art = Art(label);
            float available = label == "Back" ? 260 : rowWidth;
            if ((available - 46f * art.width / art.height) / 2 < markerRight + 4)
                throw new System.Exception(label + " too close to selection at width " + width);
        }
    }
}
return "Menu lettering generated, cached and clear of selection at 4:3 and 16:9.";
