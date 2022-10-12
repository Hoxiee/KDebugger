using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace KDebugger.Editor
{
    public static partial class KDebugEditor
    {
        private static IEnumerable<string> ResourcesEnableDirectories => 
            Directory.GetDirectories(RootPath, "Resources", SearchOption.AllDirectories);

        private static IEnumerable<string> ResourcesDisabledDirectories => 
            Directory.GetDirectories(RootPath, "Resources_DISABLED~", SearchOption.AllDirectories);

        [MenuItem("KDebugger/Test Enable Resources")]
        private static void EnableResources()
        {
            foreach (var resource in ResourcesDisabledDirectories)
            {
                var fullPathToResource = Path.GetFullPath(resource);

                AssetDatabase.MoveAsset($"{fullPathToResource}", fullPathToResource);
                
                Debug.Log("<color=green>" + Path.GetFullPath(resource) + "</color>");
                AssetDatabase.RenameAsset(resource, "Resources");
            }
        }

        [MenuItem("KDebugger/Test Disable Resources")]
        private static void DisableResources()
        {
            foreach (var resource in ResourcesEnableDirectories)
            {
                Debug.Log("<color=red>" + Path.GetFullPath(resource) + "</color>");
                AssetDatabase.RenameAsset(resource, "Resources_DISABLED~");
            }
        }

        internal readonly struct ResourceDefinition
        {
            public readonly string EnabledPath;
            public readonly string DisabledPath;

            public readonly string EnabledPathMetaFile;
            public readonly string DisabledPathMetaFile;
            public readonly string DisabledPathBackupMetaFile;

            public bool IsEnabled => Directory.Exists(EnabledPath);
            public bool IsDisabled => Directory.Exists(DisabledPath);

            public ResourceDefinition(string enabledPath, string disabledPath)
            {
                EnabledPath = enabledPath;
                DisabledPath = disabledPath;

                EnabledPathMetaFile = $"{enabledPath}.meta";
                DisabledPathMetaFile = $"{disabledPath}.meta";
                DisabledPathBackupMetaFile = $"{disabledPath}.meta.bak~";
            }

            public void Enable()
            {
                if (IsEnabled) return;
                
                SetEnabled(true);
            }

            public void Disable()
            {
                if (IsDisabled) return;
                
                SetEnabled(false);
            }

            public void SetEnabled(bool enable)
            {
                
            }
        }
    }
}