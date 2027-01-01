using UnityEditor;
using UnityEditor.Build.Reporting;

public static class FayoWebBuild
{
    [MenuItem("Build/Fayo for Web")]
    public static void Build()
    {
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/Main.unity" },
            locationPathName = "Builds/Web",
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        });
        if (report.summary.result != BuildResult.Succeeded)
            throw new System.Exception("Web build failed. See the Unity editor log.");
    }
}
