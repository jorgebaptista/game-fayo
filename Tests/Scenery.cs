// Main scene. Include inactive cave art before entering the shaft.
using System.Linq;
using UnityEngine;
var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
var art = Resources.FindObjectsOfTypeAll<SpriteRenderer>()
    .Where(r => r.gameObject.scene == scene && r.sharedMaterial &&
        r.sharedMaterial.shader.name == "Fayo/Scenery Fade").ToArray();
if (art.Any(r => !r.sharedMaterial.shader.isSupported || !r.sprite || r.sprite.packed))
    throw new System.Exception("Scenery fade requires supported shaders and unpacked sprites.");
var canopy = art.Single(r => r.sharedMaterial.GetFloat("_Canopy") == 1);
var lip = art.Single(r => r.sharedMaterial.GetFloat("_Right") > 0);
var panels = art.Where(r => r.sharedMaterial.GetFloat("_Top") > 0).ToArray();
if (panels.Length != 5 || canopy.sharedMaterial.GetFloat("_Bottom") <= 0)
    throw new System.Exception("Missing feathered cave backgrounds or canopy edge.");
return new { canopy = canopy.name, lip = lip.name, panels = panels.Length };
