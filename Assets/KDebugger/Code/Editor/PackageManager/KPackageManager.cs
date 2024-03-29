using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace KDebugger.Editor.PackageManager
{
    public static class KPackageManager
    {
        public const string PACKAGE_DEFINITION_FILE_NAME = "kdbg_package.json";

        public static void Import(string package)
        {
            var builtInModules = GetCachedBuiltInModules();

            if (!builtInModules.TryGetValue(package, out var result)) return;

            var modDir = Path.Combine(KDebugEditorData.Refs.UserModulesFolder.AbsPath, package);
            
            if (Directory.Exists(modDir))
            {
                Directory.Delete(modDir);
            }
            
            AssetDatabase.StartAssetEditing();
            
            CopyDirectory(result.Path, modDir, true);
            
            // Install(result.Module);
            
            AssetDatabase.StopAssetEditing();
            AssetDatabase.Refresh();
            
            KDebugEditor.Compiler.Recompile();
        }

        public static void Remove(string package)
        {
            
        }
        
        internal static void Install(string moduleInfoPath)
        {
            var module = GetModuleFromPackageInfo(moduleInfoPath);
            
            Install(module);
        }
        
        internal static void Install(KDebuggerModule module)
        {
            if (module == null) return;
            
            KDebugEditor.Compiler.AddDefineToCscRsp(GetFormattedDefine(module));
        }
        
        internal static void Uninstall(string moduleInfoPath)
        {
            var module = GetModuleFromPackageInfo(moduleInfoPath);
            
            if (module == null) return;
            
            Uninstall(module);
        }
        
        internal static void Uninstall(KDebuggerModule module)
        {
            KDebugEditor.Compiler.RemoveDefineFromCscRsp(GetFormattedDefine(module));
        }
        
        [InitializeOnLoadMethod]
        [MenuItem("KDebugger/Validate Defines")]
        public static void ValidateInstalls()
        {
            var defines = AssetDatabase
                .FindAssets("kdbg_package")
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(t => t.EndsWith(PACKAGE_DEFINITION_FILE_NAME))
                .Select(GetModuleFromPackageInfo)
                .Select(GetFormattedDefine)
                .ToArray();
            
            KDebugEditor.Compiler.WriteDefinesToCscRsp(defines);
        }
        
        public static KDebuggerModule GetModuleFromPackageInfo(string assetPath)
        {
            var path = Path.GetDirectoryName(Application.dataPath);
            path = path == null ? assetPath : Path.Combine(path, assetPath);
            
            var rawModuleInfo = File.ReadAllText(path);
            var moduleInfo = JsonUtility.FromJson<KDebuggerModule>(rawModuleInfo);
            
            return moduleInfo == null || moduleInfo.Equals(default) ? null : moduleInfo;
        }

        internal static Dictionary<string, (string Path, KDebuggerModule Module)> GetCachedBuiltInModules(bool updateCache = true)
        {
            var cacheDir = KDebugEditor.Resources.CacheDirectory.CreateSubdirectory("Modules");
            
            var builtInModuleArchives = Directory
                .GetFiles(Path.Combine(
                    KDebugEditorData.Refs.RootFolder.Path,
                    "Packages",
                    "Built In Modules"))
                .Where(t => t.EndsWith("zip"))
                .ToArray();

            var modules = new Dictionary<string, (string Path, KDebuggerModule Module)>();

            if (updateCache)
            {
                foreach (var archivePath in builtInModuleArchives)
                {
                    using (var zip = ZipFile.OpenRead(archivePath))
                    {
                        var entry = zip.GetEntry(PACKAGE_DEFINITION_FILE_NAME);

                        if (entry == null) continue;

                        var temp = Path.GetTempFileName();

                        if (File.Exists(temp))
                        {
                            File.Delete(temp);
                        }

                        entry.ExtractToFile(temp);

                        var mod = JsonUtility.FromJson<KDebuggerModule>(File.ReadAllText(temp));
                        
                        if (mod == null) continue;

                        var destPath = Path.Combine(cacheDir.FullName, $@"{mod.package}@{mod.version}");

                        if (Directory.Exists(destPath))
                        {
                            // continue;
                            Directory.Delete(destPath, true); // Only for test
                        }

                        // if (KDebugEditor.Compiler.ReadDefinesFromCscRsp().Contains($"KDBG__{mod.define.ToUpper()}"))
                        // {
                        //     KDebug.LogError("Module already in project", "Package Manager");
                        //     
                        //     continue;
                        // }
                        
                        
                        zip.ExtractToDirectory(destPath);
                        
                        modules.Add(mod.package, (destPath, mod));
                    }
                }
            }
            else
            {
                // foreach (var path in Directory.GetDirectories(cacheDir.FullName))
                // {
                //     var packageInfo = Path.Combine(path, PACKAGE_DEFINITION_FILE_NAME);
                //     
                //     if (!File.Exists(packageInfo)) continue;
                //     
                //     var mod = JsonUtility.FromJson<KDebuggerModule>(File.ReadAllText(packageInfo));
                //     
                //     if (mod == null) continue;
                //     
                //     var destPath = Path.Combine(cacheDir.FullName, $@"{mod.package}@{mod.version}");
                //
                //     foreach (var archive in builtInModuleArchives)
                //     {
                //         
                //     }
                //     
                //     if (builtInModuleArchives.Any(t => ))
                //     {
                //         modules.Add();
                //         modulePaths.Add(path);
                //     }
                // }
                
                // TODO: Not implemented
            }

            return modules;
        }

        private static string GetFormattedDefine(KDebuggerModule module)
        {
            return module.define.ToLower().StartsWith("kdbg__") ? module.define : $"kdbg__{module.define}";
        }
        
        private static void CopyDirectory(string sourceDir, string destDir, bool recursive)
        {
            var dir = new DirectoryInfo(sourceDir);

            if (!dir.Exists) return;

            var dirs = dir.GetDirectories();
            
            Directory.CreateDirectory(destDir);

            foreach (var file in dir.GetFiles())
            {
                var targetFilePath = Path.Combine(destDir, file.Name);
                
                file.CopyTo(targetFilePath);
            }

            if (recursive)
            {
                foreach (var subDir in dirs)
                {
                    var newDestinationDir = Path.Combine(destDir, subDir.Name);
                    
                    CopyDirectory(subDir.FullName, newDestinationDir, true);
                }
            }
        }
    }
}