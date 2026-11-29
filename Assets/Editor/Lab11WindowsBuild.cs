using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

internal static class Lab11WindowsBuild
{
    [MenuItem("XR Lab/Week 11/Build Session 1 - Color Sync")]
    private static void BuildColorSync()
    {
        Build("Lab11_ColorSync");
    }

    [MenuItem("XR Lab/Week 11/Build Session 2 - Shared Room")]
    private static void BuildSharedRoom()
    {
        Build("Lab11_SharedRoom");
    }

    private static void Build(string scene)
    {
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64))
        {
            Debug.LogError("Install Windows Build Support for this Unity Editor before building Week 11.");
            return;
        }

        string folder = Path.Combine("Builds", "Week11", scene);
        Directory.CreateDirectory(folder);
        var result = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { $"Assets/Scenes/{scene}.unity" },
            locationPathName = Path.Combine(folder, scene + ".exe"),
            target = BuildTarget.StandaloneWindows64,
        });
        if (result.summary.result == BuildResult.Succeeded)
            EditorUtility.RevealInFinder(Path.GetFullPath(folder));
    }
}
