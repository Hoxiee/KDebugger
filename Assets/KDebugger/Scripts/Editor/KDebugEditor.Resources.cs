using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace KDebugger.Editor
{
    public static partial class KDebugEditor
    {
        private const string DisabledResourcePrefix = "_disabled~";

        private static readonly string[] ResourcesToDisable = new string[]
        {
            "internal:Resources**",
            "internal:Prefabs**",
            "KDebuggerContent**",
        };

        private static List<ResourceDefinition> GetResourceDefinitions()
        {
            var resources = new List<ResourceDefinition>();
            
            foreach (var resource in ResourcesToDisable)
            {
                var path = "Assets";
                var pattern = resource;

                if (resource.StartsWith("internal:"))
                {
                    path = RootPath;
                    pattern = resource.Remove(0, 9);
                }

                if (pattern.EndsWith("**"))
                {
                    pattern = pattern.Substring(0, pattern.Length - 2);

                    var enabledDirectories = 
                        Directory.GetDirectories(path, pattern, SearchOption.AllDirectories);
                    var disabledDirectories = 
                        Directory.GetDirectories(path, $"{pattern}{DisabledResourcePrefix}", SearchOption.AllDirectories);

                    var directories = new List<string>();
                    
                    directories.AddRange(enabledDirectories);
                    directories.AddRange(disabledDirectories);
                    for (var i = 0; i < directories.Count; i++)
                    {
                        if (directories[i].EndsWith(DisabledResourcePrefix))
                        {
                            directories[i] = directories[i].Split(DisabledResourcePrefix)[0];
                        }
                    }
                    directories = directories.Distinct().ToList();
                    
                    foreach (var directory in directories)
                    {
                        AddResource(directory);
                    }
                }
                else
                {
                    AddResource(string.IsNullOrEmpty(path) ? pattern : Path.Combine(path, pattern));
                }
            }

            return resources;

            void AddResource(string path)
            {
                resources.Add(new ResourceDefinition(path, DisabledResourcePrefix));
            }
        }
        
        // !  
        // [MenuItem("KDebugger/Resources/Enable")]
        // private static void Test_Enable()
        // {
        //     SetEnableResources(true);
        // }
        //
        // [MenuItem("KDebugger/Resources/Disable")]
        // private static void Test_Disable()
        // {
        //     SetEnableResources(false);
        // }
        // !  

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

                var oldPath = enable ? DisabledPath : EnabledPath;
                var newPath = enable ? EnabledPath : DisabledPath;
                var useAssetDatabase = !enable;

                if (useAssetDatabase)
                {
                    error = AssetDatabase.MoveAsset(oldPath, newPath);

                    if (!string.IsNullOrEmpty(error))
                    {
                        if (EditorUtility.DisplayDialog(title, GetErrorMessage(enable, error), "Force Move", "Cancel"))
                        {
                            useAssetDatabase = false;
                        }
                    }
                }

                if (!useAssetDatabase)
                {
                    try
                    {
                        Debug.LogWarning(oldPath);
                        Debug.LogError(newPath);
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
                       $"Old Path: {EnabledPath}\n" +
                       $"New Path: {DisabledPath}\n" +
                       $"Message: {message}";
            }
        }
    }
}