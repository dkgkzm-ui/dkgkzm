using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class WebGLBuildTool
{
    private const string OutputPath = "Build/WebGL";

    [MenuItem("Build/Build WebGL")]
    public static void BuildWebGL()
    {
        string[] scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled)
            .Select(s => s.path)
            .ToArray();

        if (scenes.Length == 0)
        {
            Debug.LogError("[WebGLBuildTool] No enabled scenes found in EditorBuildSettings.");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }

        Directory.CreateDirectory(OutputPath);

        // Ensure Decompression Fallback is enabled for static hosting compatibility
        PlayerSettings.WebGL.decompressionFallback = true;

        var buildOptions = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = OutputPath,
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(buildOptions);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"[WebGLBuildTool] Build succeeded: {OutputPath} ({summary.totalSize / (1024f * 1024f):F2} MB)");
            if (Application.isBatchMode) EditorApplication.Exit(0);
        }
        else
        {
            Debug.LogError($"[WebGLBuildTool] Build failed: {summary.result}, errors: {summary.totalErrors}");
            if (Application.isBatchMode) EditorApplication.Exit(1);
        }
    }
}
