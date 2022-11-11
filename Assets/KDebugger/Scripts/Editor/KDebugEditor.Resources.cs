using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace KDebugger.Editor
{
    public static partial class KDebugEditor
    {
        private const string DisabledResourcePrefix = ".disabled~";

        private static readonly string[] ResourcesToDisable = new string[]
        {
            "internal:Resources**",
            // "internal:Prefabs**",
        };

        private static List<ResourceDefinition> GetResourceDefinitions()
        {
            var resources = new List<ResourceDefinition>();
            
            foreach (var resource in ResourcesToDisable)
            {
                var path = Application.dataPath;
                var pattern = resource;

                if (resource.StartsWith("internal:"))
                {
                    path = RootPath;
                    pattern = resource.Remove(0, 9);
                }

                if (resource.EndsWith("**"))
                {
                    pattern = pattern.Substring(0, pattern.Length - 2);
                    var directories = Directory.GetDirectories(path, pattern, SearchOption.AllDirectories);
                    
                    foreach (var directory in directories)
                    {
                        AddResource(directory);
                    }
                }
                else
                {
                    AddResource(resource);
                }
            }

            return resources;

            void AddResource(string resourcePath)
            {
                var path = Path.GetFullPath(resourcePath);

                resources.Add(new ResourceDefinition(path, DisabledResourcePrefix));
            }
        }

        private static void SetEnableResources(bool enable)
        {
            AssetDatabase.StartAssetEditing();
            
            foreach (var resource in GetResourceDefinitions())
            {
                resource.SetEnabled(enable);
            }
            
            AssetDatabase.StopAssetEditing();
            
            AssetDatabase.Refresh();
            
            AssetDatabase.ImportAsset(RootPath, ImportAssetOptions.ForceUpdate | ImportAssetOptions.ImportRecursive);
        }

        internal readonly struct ResourceDefinition
        {
            public readonly string EnabledPath;
            public readonly string DisabledPath;

            public readonly string EnabledPathMetaFile;
            public readonly string DisabledPathMetaFile;
            public readonly string DisabledPathMetaFileBackup;

            public bool IsEnabled => Directory.Exists(EnabledPath);
            public bool IsDisabled => Directory.Exists(DisabledPath);

            public ResourceDefinition(string path, string disablePrefix)
            {
                EnabledPath = path;
                DisabledPath = $"{path}{disablePrefix}";

                EnabledPathMetaFile = $"{EnabledPath}.meta";
                DisabledPathMetaFile = $"{DisabledPath}.meta";
                DisabledPathMetaFileBackup = $"{DisabledPath}.meta.bak~";
            }

            public void Enable()
            {
                SetEnabled(true);
            }

            public void Disable()
            {
                SetEnabled(false);
            }

            public void SetEnabled(bool enable)
            {
                if (IsEnabled && enable) return;
                if (IsDisabled && !enable) return;

                var title = $"KDebugger {(enable ? "Enable" : "Disable")} Resources";
                var error = string.Empty;

                var oldPath = !enable ? EnabledPath : DisabledPath;
                var newPath = enable ? EnabledPath : DisabledPath;
                var useAssetDatabase = enable;

                if (!useAssetDatabase)
                {
                    error = AssetDatabase.MoveAsset(oldPath, newPath);

                    if (!string.IsNullOrEmpty(error))
                    {
                        if (EditorUtility.DisplayDialog(title, GetErrorMessage(false, error), "Force Move", "Cancel"))
                        {
                            useAssetDatabase = true;
                        }
                    }
                }

                if (useAssetDatabase)
                {
                    try
                    {
                        Directory.Move(oldPath, newPath);
                    }
                    catch (Exception e)
                    {
                        Debug.LogError("Error while resource moving");
                        Debug.LogException(e);
                        
                        error = "Exception occurred, see console for details.";
                    }
                }

                if (!string.IsNullOrEmpty(error))
                {
                    EditorUtility.DisplayDialog(title, GetErrorMessage(enable, error), "Continue");
                    
                    return;
                }
                
                SetEnabledMetaFile(enable);
            }

            private void SetEnabledMetaFile(bool enable)
            {
                if (enable)
                {
                    if (File.Exists(DisabledPathMetaFileBackup))
                    {
                        if (File.Exists(EnabledPathMetaFile))
                        {
                            File.Delete(EnabledPathMetaFile);
                        }

                        File.Move(DisabledPathMetaFileBackup, EnabledPathMetaFile);
                    }
                }
                else
                {
                    if (File.Exists(DisabledPathMetaFile))
                    {
                        if (File.Exists(DisabledPathMetaFileBackup))
                        {
                            File.Delete(DisabledPathMetaFileBackup);
                        }

                        File.Move(DisabledPathMetaFile, DisabledPathMetaFileBackup);
                    }
                }
            }

            private string GetErrorMessage(bool enable, string message)
            {
                var actionType = enable ? "enable" : "disable";

                return $"An error occurred while attempting to {actionType} resource.\n\n" +
                       $"    Old Path: {EnabledPath}\n" +
                       $"    New Path: {DisabledPath}\n" +
                       $"    Message: {message}";
            }
        }
    }
}