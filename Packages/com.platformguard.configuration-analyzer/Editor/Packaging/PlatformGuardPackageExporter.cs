using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace PlatformGuard.Editor.Packaging
{
    /// <summary>
    /// Exports the embedded PlatformGuard package as an Asset Store-compatible
    /// .unitypackage without requiring manual asset selection.
    /// </summary>
    internal static class PlatformGuardPackageExporter
    {
        private const string SourcePath = "Packages/com.platformguard.configuration-analyzer";
        private const string StagingPath = "Assets/PlatformGuard";

        [MenuItem("Tools/PlatformGuard/Export Asset Store Package")]
        private static void Export()
        {
            if (!AssetDatabase.IsValidFolder(SourcePath))
            {
                EditorUtility.DisplayDialog(
                    "PlatformGuard Export",
                    "The embedded PlatformGuard package could not be found.",
                    "OK");
                return;
            }

            if (AssetDatabase.IsValidFolder(StagingPath) || File.Exists(StagingPath))
            {
                EditorUtility.DisplayDialog(
                    "PlatformGuard Export",
                    "Export stopped because Assets/PlatformGuard already exists. Rename or move that folder, then run the export again. No existing project files were changed.",
                    "OK");
                return;
            }

            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string outputPath = Path.Combine(projectRoot, "PlatformGuard-0.2.1.unitypackage");

            try
            {
                FileUtil.CopyFileOrDirectory(SourcePath, StagingPath);
                AssetDatabase.Refresh();

                // The exporter is a publisher-side utility. Keep it in the
                // developer project, but remove it from the staged customer
                // package before creating the .unitypackage.
                string exporterToolsPath = Path.Combine(StagingPath, "Editor/Packaging");
                if (AssetDatabase.IsValidFolder(exporterToolsPath))
                {
                    AssetDatabase.DeleteAsset(exporterToolsPath);
                    AssetDatabase.Refresh();
                }

                AssetDatabase.ExportPackage(
                    StagingPath,
                    outputPath,
                    ExportPackageOptions.Recurse);

                Debug.Log("PlatformGuard Asset Store package exported to: " + outputPath);
                EditorUtility.DisplayDialog(
                    "PlatformGuard Export Complete",
                    "Created PlatformGuard-0.2.1.unitypackage in the Unity project root.",
                    "OK");
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                EditorUtility.DisplayDialog(
                    "PlatformGuard Export Failed",
                    "The package could not be exported. See the Console for details.",
                    "OK");
            }
            finally
            {
                if (AssetDatabase.IsValidFolder(StagingPath))
                {
                    AssetDatabase.DeleteAsset(StagingPath);
                    AssetDatabase.Refresh();
                }
            }
        }
    }
}
