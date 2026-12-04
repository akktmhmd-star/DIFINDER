using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Audits source art imported by tools/import-difinder-art.ps1 without silently
/// replacing gameplay prefabs or changing animation/avatar bindings.
/// </summary>
public static class DIFINDERArtAssetAudit
{
    private const string ArtRoot = "Assets/Art/ThirdParty";

    [MenuItem("Tools/DIFINDER/Art Pipeline/Inspect Imported Art")]
    public static void InspectImportedArt()
    {
        if (!AssetDatabase.IsValidFolder(ArtRoot))
        {
            Debug.LogWarning("DIFINDER art library is not imported yet. Run: powershell -ExecutionPolicy Bypass -File tools/import-difinder-art.ps1");
            return;
        }

        string[] modelGuids = AssetDatabase.FindAssets("t:Model", new[] { ArtRoot });
        string[] textureGuids = AssetDatabase.FindAssets("t:Texture2D", new[] { ArtRoot });
        int modelCount = 0;
        int meshCount = 0;
        int animationClipCount = 0;
        int humanoidRigCount = 0;
        int genericRigCount = 0;
        int textureCount = textureGuids.Length;
        List<string> modelPaths = new List<string>();

        foreach (string guid in modelGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            modelPaths.Add(path);
            modelCount++;

            Object[] subAssets = AssetDatabase.LoadAllAssetsAtPath(path);
            foreach (Object asset in subAssets)
            {
                if (asset is Mesh) meshCount++;
                if (asset is AnimationClip clip && !clip.name.StartsWith("__preview__"))
                    animationClipCount++;
            }

            ModelImporter importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer != null)
            {
                if (importer.animationType == ModelImporterAnimationType.Human) humanoidRigCount++;
                if (importer.animationType == ModelImporterAnimationType.Generic) genericRigCount++;
            }
        }

        StringBuilder report = new StringBuilder();
        report.AppendLine("DIFINDER imported-art audit");
        report.AppendLine("Model files: " + modelCount);
        report.AppendLine("Meshes: " + meshCount);
        report.AppendLine("Animation clips (embedded): " + animationClipCount);
        report.AppendLine("Humanoid model rigs: " + humanoidRigCount);
        report.AppendLine("Generic model rigs: " + genericRigCount);
        report.AppendLine("Textures: " + textureCount);
        report.AppendLine();
        report.AppendLine("Model paths:");
        foreach (string path in modelPaths)
            report.AppendLine("- " + path);

        Debug.Log(report.ToString());

        if (modelCount == 0)
            Debug.LogWarning("No imported 3D model files were found. Keep the starter blockout and import the CC0 packs before replacing any prefabs.");
        if (animationClipCount == 0)
            Debug.LogWarning("No embedded animation clips were detected. Character movement/combat/death animation is not ready.");
        if (textureCount == 0)
            Debug.LogWarning("No textures were detected. Inspect whether the selected packs use embedded materials or require companion texture files.");
    }
}
