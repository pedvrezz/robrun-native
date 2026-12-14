using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class LinuxBuild
{
    public static void Build()
    {
        PlayerSettings.productName = "NativeProbe";
        PlayerSettings.companyName = "NativeLab";

        PlayerSettings.SetScriptingBackend(
            NamedBuildTarget.Standalone,
            ScriptingImplementation.IL2CPP
        );

        var scene = EditorSceneManager.NewScene(
            NewSceneSetup.EmptyScene,
            NewSceneMode.Single
        );

        var probe = new GameObject("RuntimeProbe");
        probe.AddComponent<RuntimeProbe>();

        const string scenePath = "Assets/NativeProbe.unity";
        EditorSceneManager.SaveScene(scene, scenePath);

        Directory.CreateDirectory("Build/Linux");

        var options = new BuildPlayerOptions
        {
            scenes = new[] { scenePath },
            locationPathName = "Build/Linux/NativeProbe.x86_64",
            target = BuildTarget.StandaloneLinux64,
            options = BuildOptions.None
        };

        var report = BuildPipeline.BuildPlayer(options);

        if (report.summary.result != BuildResult.Succeeded)
            throw new Exception("Linux build failed");

        Debug.Log("Linux build completed");
    }
}
