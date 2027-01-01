// Run from fresh Main Play Mode. Simulate device reports without requiring a physical controller.
using UnityEngine;
using System.Reflection;
using System.Linq;
var api = typeof(PlayerScript).Assembly.GetType("FayoInput");
var flags = BindingFlags.Static | BindingFlags.NonPublic;
var keyboard = api.GetMethod("KeyboardFor", flags);
var identify = api.GetMethod("Identify", flags);
var refresh = api.GetMethod("Refresh", flags);
var index = api.GetMethod("ButtonIndex", flags);
var inputIndex = api.GetMethod("InputIndex", flags);
var current = api.GetProperty("Current", flags);
var action = index.GetParameters()[1].ParameterType;
void Expect(bool valid, string reason)
{
    if (!valid) throw new System.Exception(reason);
}
string Layout(RuntimePlatform p) => keyboard.Invoke(null, new object[]{p}).ToString();
Expect(Layout(RuntimePlatform.WindowsPlayer) == "Keyboard" && Layout(RuntimePlatform.OSXPlayer) == "Mac" &&
    Layout(RuntimePlatform.OSXEditor) == "Mac", "Incorrect OS keyboard.");
void DeviceCheck(string name, string expected, int[] buttons)
{
    var device = identify.Invoke(null, new object[]{name});
    Expect(device.ToString() == expected, "Wrong device for " + name);
    var actions = new[]{"Jump","Light","Heavy","Grab","Dash","Pause","Select"};
    var standard = new[]{0,2,3,1,4,9,0};
    for (int i=0;i<actions.Length;i++)
    {
        int button = (int)index.Invoke(null, new object[]{device, System.Enum.Parse(action,actions[i])});
        Expect(button == buttons[i], expected + " mapping for " + actions[i]);
        int InputFor(RuntimePlatform platform) => (int)inputIndex.Invoke(null,
            new object[]{ device, System.Enum.Parse(action, actions[i]), platform });
        Expect(InputFor(RuntimePlatform.WindowsPlayer) == buttons[i], "Windows " + actions[i]);
        Expect(InputFor(RuntimePlatform.WebGLPlayer) == standard[i], "Browser " + actions[i]);
    }
}
DeviceCheck("Wireless Controller", "PlayStation", new[]{1,0,3,2,4,9,1});
DeviceCheck("DualSense Wireless Controller", "PlayStation", new[]{1,0,3,2,4,9,1});
DeviceCheck("Xbox Wireless Controller", "Xbox", new[]{0,2,3,1,4,7,0});
DeviceCheck("Controller (XInput)", "Xbox", new[]{0,2,3,1,4,7,0});
void Change(string[] names, string expected)
{
    refresh.Invoke(null, new object[]{names});
    Expect(current.GetValue(null).ToString() == expected, "Did not switch to " + expected);
}
try
{
    Change(new[]{"","DualShock 4"}, "PlayStation");
    Change(new[]{"Xbox Controller",""}, "Xbox");
    Change(new string[0], Layout(Application.platform));
}
finally
{
    refresh.Invoke(null,new object[]{Input.GetJoystickNames()});
}
var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
var view = Resources.FindObjectsOfTypeAll<GameOverScript>().First(v => v.gameObject.scene == scene);
var art = typeof(GameOverScript).GetField("playStationController", BindingFlags.Instance | BindingFlags.NonPublic);
Expect(art.GetValue(view) is Texture2D, "PlayStation silhouette is missing.");
var axes = new UnityEditor.SerializedObject(UnityEditor.AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/InputManager.asset")[0]);
var list = axes.FindProperty("m_Axes");
for(int i=0;i<list.arraySize;i++)
{
    var axis = list.GetArrayElementAtIndex(i);
    Expect(!axis.FindPropertyRelative("altPositiveButton").stringValue.StartsWith("joystick button"),
        "Legacy mapping would also fire another action.");
}
return "Keyboard OS, four reported pad names, hot-plug, bindings and controller artwork passed.";
