using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;

namespace NiDebugger.Editor
{
    internal static partial class NiDebugEditor
    {
        public static class Resources
        {
            private const string DISABLED_RESOURCE_PREFIX = "_nidsbld~";
            
            private static readonly string[] _defaultResourcesToDisable = new string[]
            {
                "internal:Art/Animations",
                "internal:Art/Fonts",
                "internal:Art/Shaders",
                "internal:Art/Sprites",
                "internal:Art/Textures",
                
                "internal:Demo",
                "internal:Prefabs",
                
                NiEditorSettings.References.UserModulesFolder.Path,
                NiEditorSettings.References.UserUserFolder.Path,
                
                NiEditorSettings.References.UserRootFolder.CombineRelativePath("ScriptableObjects"),
                
                "all:NiDebuggerContent",
                "all:NiDebuggerModule",
                "all:NiDebuggerPackage",
                "all:NiDebuggerData",
            };

            public static DirectoryInfo CacheDirectory => Directory
                .GetParent(Application.dataPath)!
                .CreateSubdirectory("Library")
                .CreateSubdirectory("NiDebuggerCache");

            internal static List<ResourceDefinition> GetResourceDefinitions()
            {
                var resources = new List<ResourceDefinition>();

                AddResources(_defaultResourcesToDisable);
                AddResources(NiEditorSettings.Resources.DirectoriesToDisable);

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
                            
                            rootPath = NiEditorSettings.References.RootFolder.Path;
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

            internal static async Task SetActiveResourcesAsync(bool active)
            {
                EditorApplication.LockReloadAssemblies();

                try
                {
                    var resourceDefinitions = GetResourceDefinitions();
                    var progressTotal = resourceDefinitions.Count;
                    var progressCurrent = 0;

                    foreach (var resource in resourceDefinitions)
                    {
                        await Task.Run(() =>
                        {
                            return resource.SetActiveAsync(active);
                        });
                        
                        progressCurrent++;
                        
                        EditorUtility.DisplayProgressBar("Managing Resources", 
                            $"{(active ? "Activating" : "Deactivating")} resources", 
                            (float)progressCurrent / progressTotal);
                    }
                }
                finally
                {
                    EditorUtility.ClearProgressBar();
                    EditorApplication.UnlockReloadAssemblies();
                }

                AssetDatabase.Refresh();

                await Task.Run(() =>
                {
                    AssetDatabase.ImportAsset(
                        NiEditorSettings.References.RootFolder.Path, 
                        ImportAssetOptions.ForceUpdate | ImportAssetOptions.ImportRecursive);
                });
            }
            
            internal static void SetActiveResources(bool active)
            {
                AssetDatabase.StartAssetEditing();

                foreach (var resource in GetResourceDefinitions())
                {
                    resource.SetActive(active);
                }

                AssetDatabase.StopAssetEditing();

                AssetDatabase.Refresh();

                AssetDatabase.ImportAsset(NiEditorSettings.References.RootFolder.Path, 
                    ImportAssetOptions.ForceUpdate | ImportAssetOptions.ImportRecursive);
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

                public void Activate()
                {
                    SetActive(true);
                }

                public void Deactivate()
                {
                    SetActive(false);
                }

                #region Set

                public void SetActive(bool active)
                {
                    if (IsEnabled && active) return;
                    if (IsDisabled && !active) return;

                    var title = Constants.DEBUGGER_NAME + $" {(active ? "Activate" : "Deactivate")} Resources";
                    var error = string.Empty;

                    var oldPath = active ? DisabledPath : EnabledPath;
                    var newPath = active ? EnabledPath : DisabledPath;
                    var useAssetDatabase = !active;

                    if (useAssetDatabase)
                    {
                        error = AssetDatabase.MoveAsset(oldPath, newPath);

                        if (!string.IsNullOrEmpty(error))
                        {
                            if (EditorUtility.DisplayDialog(title, GetErrorMessage(active, error), "Force Move", "Cancel"))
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
                        EditorUtility.DisplayDialog(title, GetErrorMessage(active, error), "Continue");

                        return;
                    }

                    SetActiveMetaFile(active);
                }

                private void SetActiveMetaFile(bool active)
                {
                    if (active)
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

                #endregion

                #region Set Async

                public async Task SetActiveAsync(bool active)
                {
                    if (IsEnabled && active) return;
                    if (IsDisabled && !active) return;

                    var title = Constants.DEBUGGER_NAME + $" {(active ? "Activate" : "Deactivate")} Resources";
                    var error = string.Empty;

                    var oldPath = active ? DisabledPath : EnabledPath;
                    var newPath = active ? EnabledPath : DisabledPath;

                    try
                    {
                        await Task.Run(() => 
                        {
                            if (Directory.Exists(oldPath))
                            {
                                Directory.Move(oldPath, newPath);
                            }
                            else
                            {
                                throw new DirectoryNotFoundException($"Directory not found: {oldPath}");
                            }
                        });
                    }
                    catch (Exception e)
                    {
                        Debug.LogError("Error while resource moving");
                        Debug.LogException(e);

                        error = "Exception occurred, see console for details.";
                    }

                    if (!string.IsNullOrEmpty(error))
                    {
                        EditorUtility.DisplayDialog(title, GetErrorMessage(active, error), "Continue");
                        return;
                    }

                    await SetActiveMetaFileAsync(active);
                }

                private async Task SetActiveMetaFileAsync(bool active)
                {
                    var enabledPathMetaFile = EnabledPathMetaFile;
                    var disabledPathMetaFile = DisabledPathMetaFile;
                    var disabledPathMetaFileBackup = DisabledPathMetaFileBackup;
                    
                    await Task.Run(() => 
                    {
                        if (active)
                        {
                            if (File.Exists(disabledPathMetaFileBackup))
                            {
                                if (File.Exists(enabledPathMetaFile))
                                {
                                    File.Delete(enabledPathMetaFile);
                                }

                                File.Move(disabledPathMetaFileBackup, enabledPathMetaFile);
                            }
                        }
                        else
                        {
                            if (File.Exists(disabledPathMetaFile))
                            {
                                if (File.Exists(disabledPathMetaFileBackup))
                                {
                                    File.Delete(disabledPathMetaFileBackup);
                                }

                                File.Move(disabledPathMetaFile, disabledPathMetaFileBackup);
                            }
                        }
                    });
                }

                #endregion

                private string GetErrorMessage(bool active, string message)
                {
                    var actionType = active ? "activate" : "deactivate";

                    return $"An error occurred while trying to {actionType} the resource.\n\n" +
                           $"Old Path: {EnabledPath}\n" +
                           $"New Path: {DisabledPath}\n" +
                           $"Message: {message}";
                }
            }
        }
    }
}