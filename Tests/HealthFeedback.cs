// unity command script eval --file Tests/HealthFeedback.cs
// Sample the HUD clock directly so hit timing is independent of the frame rate.
using UnityEngine;
using System.Reflection;

var type = typeof(UIManagerScript).Assembly.GetType("HealthHud", true);
var hud = System.Activator.CreateInstance(type, true);
var sample = type.GetMethod("DamageTrail", BindingFlags.Instance | BindingFlags.NonPublic);
float Trail(float health, float time) => (float)sample.Invoke(hud, new object[] { health, time });

if (Trail(1f, 0f) != 1f || Trail(.8f, 1f) != 1f || Trail(.8f, 1.1f) != 1f)
    throw new System.Exception("A hit should briefly mark all lost health.");
if (!Mathf.Approximately(Trail(.8f, 1.31f), .9f))
    throw new System.Exception("The trail should drain halfway after the hold.");
if (!Mathf.Approximately(Trail(.5f, 1.31f), .9f) || !Mathf.Approximately(Trail(.5f, 1.31f), .9f))
    throw new System.Exception("A rapid hit or paused clock changed the trail discontinuously.");
if (Trail(.5f, 2f) != .5f || Trail(.2f, 3f) != .5f || Trail(.2f, 4f) != .2f)
    throw new System.Exception("Damage did not settle to the remaining health.");
if (Trail(0f, 5f) != .2f || Trail(1f, 5.01f) != 1f)
    throw new System.Exception("Healing should clear the lethal hit immediately.");
return "Damage amount, timing, rapid hits, paused clock and healing passed.";
