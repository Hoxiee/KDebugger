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
        public static class Resources
        {
            private const string DISABLED_RESOURCE_PREFIX = "_kdsbld~";

            private static readonly string[] _defaultResourcesToDisable = new string[]
            {
#if UNITY_2021_2_OR_NEWER
                
                "internal:Art/Animations",
                "internal:Art/Fonts",
                "internal:Art/Shaders",
                "internal:Art/Sprites",
                "internal:Art/Textures",
#else
                "internal:Art",
#endif
                
                "internal:Demo",
                "internal:Prefabs",

#if !KDEBUGGER_PLUGINS_ENABLED
                "internal:Plugins",
#endif
                
                KDebugEditorData.Refs.UserModulesFolder.Path,
                KDebugEditorData.Refs.UserUserFolder.Path,
                
                Path.Combine(KDebugEditorData.Refs.UserRootFolder.Path, "ScriptableObjects"),
                
                "all:KDebuggerContent",
                "all:KDebuggerModule",
                "all:KDebuggerPackage",
                "all:KDebuggerData",
            };

            public static DirectoryInfo CacheDirectory => Directory
                .GetParent(Application.dataPath)!
                .CreateSubdirectory("Library")
                .CreateSubdirectory("KDebuggerCache");

            internal static List<ResourceDefinition> GetResourceDefinitions()
            {
                var resources = new List<ResourceDefinition>();

                AddResources(_defaultResourcesToDisable);
                AddResources(KDebugEditorData.DirectoriesToDisable);

                return resources;

                void AddResources(string[] resourceDirs)
                {
                    foreach (var resource in resourceDirs)
                    {
                        var rootPath = "Assets";
                        var pattern = resource;
                        
                        if (resource.ToLower().StartsWith("internal:"))
                        {
                            if (IsPackagesInstall) continue;
                            
                            rootPath = KDebugEditorData.Refs.RootFolder.Path;
                            pattern = resource.Remove(0, 9);
                        }
                        
                        if (pattern.StartsWith("all:"))
                        {
                            pattern = pattern.Remove(0, 4);
                            
                            var patternElements = pattern.Split(new[] { '/', '\\' }, StringSplitOptions.RemoveEmptyEntries);
                            
                            if (patternElements.Length == 1)
                            {
                                pattern = patternElements[0];
                            }
                            else if (patternElements.Length > 1)
                            {
                                rootPath = Path.Combine(rootPath, Path.Combine(patternElements.Take(patternElements.Length - 1).ToArray()));
                                pattern = patternElements.Last();
                            }

                            var enabled =
                                Directory.GetDirectories(rootPath, pattern, SearchOption.AllDirectories);
                            
                            var disabled =
                                Directory.GetDirectories(rootPath, $"{pattern}{DISABLED_RESOURCE_PREFIX}", SearchOption.AllDirectories);

                            for (var i = 0; i < disabled.Length; i++)
                            {
                                if (disabled[i].EndsWith(DISABLED_RESOURCE_PREFIX))
                                {
                                    disabled[i] = disabled[i].Split(new[] { DISABLED_RESOURCE_PREFIX }, StringSplitOptions.None)[0];
                                }
                            }

                            var joinedResources = JoinResources(enabled, disabled);

                            foreach (var directory in joinedResources)
                            {
                                AddResource(directory);
                            }
                        }
                        else
                        {
                            AddResource(string.IsNullOrEmpty(rootPath) ? pattern : Path.Combine(rootPath, pattern));
                        }
                    }
                }

                void AddResource(string path)
                {
                    resources.Add(new ResourceDefinition(path, DISABLED_RESOURCE_PREFIX));
                }

                IEnumerable<string> JoinResources(params string[][] resourcesToJoin)
                {
                    var directories = new List<string>();

                    foreach (var res in resourcesToJoin)
                    {
                        directories.AddRange(res);
                    }

                    return directories.Distinct();
                }
            }

            internal static void SetEnableResources(bool enable)
            {
                AssetDatabase.StartAssetEditing();

                foreach (var resource in GetResourceDefinitions())
                {
                    resource.SetEnabled(enable);
                }

                AssetDatabase.StopAssetEditing();

                AssetDatabase.Refresh();

                AssetDatabase.ImportAsset(KDebugEditorData.Refs.RootFolder.Path, ImportAssetOptions.ForceUpdate | ImportAssetOptions.ImportRecursive);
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
}