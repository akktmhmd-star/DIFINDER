using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Entry point for Unity Build Automation's Pre-export method.
/// Configure the build target's Pre-export method as:
/// DIFINDERCloudBuildHooks.PreExport
/// </summary>
public static class DIFINDERCloudBuildHooks
{
    public static void PreExport()
    {
        Debug.Log("DIFINDER: Unity Build Automation Pre-export hook started.");
        DIFINDERProjectBootstrap.PrepareForCloudBuild();
    }
}

/// <summary>
/// Safety net for player builds if the Cloud Build Pre-export hook is not configured.
/// Runs early in Unity's Player build pipeline and ensures the WebGL scene exists
/// and is enabled in Editor Build Settings.
/// </summary>
public sealed class DIFINDERBuildScenePreprocessor : IPreprocessBuildWithReport
{
    public int callbackOrder => -10000;

    public void OnPreprocessBuild(BuildReport report)
    {
        if (report.summary.platform != BuildTarget.WebGL)
            return;

        Debug.Log("DIFINDER: WebGL pre-build validation started.");
        DIFINDERProjectBootstrap.PrepareForCloudBuild();
        Debug.Log("DIFINDER: WebGL pre-build validation passed.");
    }
}
