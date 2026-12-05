using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class AuroraBuild
{
    const string ScenePath = "Assets/HenrickMan/Scenes/CiudadAurora.unity";

    static void RegisterGameScene()
    {
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(ScenePath, true)
        };
    }

    [MenuItem("Aurora/Build Windows 64")]
    public static void BuildWindowsMenu()
    {
        RegisterGameScene();
        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        string suggestedDirectory = Path.Combine(projectRoot, "Builds");
        Directory.CreateDirectory(suggestedDirectory);
        string output = EditorUtility.SaveFilePanel("Build Henrick Man", suggestedDirectory,
            "HenrickMan.exe", "exe");
        if (string.IsNullOrEmpty(output))
            return;

        BuildWindows(output);
    }

    public static void BuildWindowsFromCommandLine()
    {
        RegisterGameScene();
        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        string output = Path.Combine(projectRoot, "Builds", "HenrickMan.exe");
        Directory.CreateDirectory(Path.GetDirectoryName(output));
        BuildWindows(output);
    }

    [MenuItem("Aurora/Build para Unity Play")]
    public static void BuildWeb()
    {
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        var report = BuildPipeline.BuildPlayer(new[] { ScenePath }, "Builds/CiudadAuroraWeb",
            BuildTarget.WebGL, BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded)
            throw new System.InvalidOperationException("WebGL build: " + report.summary.result);
    }

    static void BuildWindows(string output)
    {
        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = output,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result == BuildResult.Succeeded)
            Debug.Log("Henrick Man build created: " + output);
        else
            Debug.LogError("Henrick Man build failed: " + report.summary.result);
    }
}

