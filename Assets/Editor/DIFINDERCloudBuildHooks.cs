using UnityEditor;

/// <summary>
/// Entry point for Unity Build Automation's Pre-export method.
/// Configure the build target's Pre-export method as:
/// DIFINDERCloudBuildHooks.PreExport
/// </summary>
public static class DIFINDERCloudBuildHooks
{
    public static void PreExport()
    {
        DIFINDERProjectBootstrap.PrepareForCloudBuild();
    }
}
