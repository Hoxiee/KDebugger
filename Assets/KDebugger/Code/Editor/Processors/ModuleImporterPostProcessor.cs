using System.IO;
using KDebugger.Editor.PackageManager;
using KDebugger.Plugins.ShizoGames.ShizoUtility;
using KDebugger.Services.Settings;
using UnityEditor;

namespace KDebugger.Editor.Processors
{
    internal sealed class ModuleImporterPostProcessor : AssetPostprocessor
    {
        private static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFromAssetPaths)
        {
            if (imported.Length > 0)
            {
                foreach (var assetPath in imported)
                {
                    if (Path.GetFileName(assetPath).ToLower() == "kdbg_package.json")
                    {
                        KPackageManager.Install(assetPath);
                    }
                }
            }
            
            if (deleted.Length > 0)
            {
                foreach (var assetPath in deleted)
                {
                    if (Path.GetFileName(assetPath).ToLower() == "kdbg_package.json")
                    {
                        KPackageManager.ValidateInstalls();
                    }
                }
                
                foreach (var settings in AssetDatabaseUtility.LoadAllAssetsWithType<KSettings>())
                {
                    settings.FixMissingTabs();
                    settings.FixMissingShortcuts();
                }
            }
        }
    }
}