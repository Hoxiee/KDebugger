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

        public static string[] BuiltInModules { get; private set; }
        public static Dictionary<string, KDebuggerModule> Installed { get; private set; } = 
            new Dictionary<string, KDebuggerModule>();
        
        public static void Import(string package, bool forceUpdateCache = false)
        {
            var cachedModules = GetCachedModules(forceUpdateCache);
            
            if (!cachedModules.TryGetValue(package, out var cache)) return;
            
            AssetDatabase.StartAssetEditing();
            
            foreach (var dependency in cache.Module.Dependencies)
            {
                LoadModule(dependency.Key);
                
                // TODO: Make it possible to select the module version.
                // TODO: Add the ability to download the desired version of the Built-in module from the server.
            }
            
            LoadModule(package);
            
            AssetDatabase.StopAssetEditing();
            AssetDatabase.Refresh();
            
            KDebugEditor.Compiler.Recompile();
            
            return;
            
            void LoadModule(string pack)
            {
                if (!cachedModules.TryGetValue(pack, out var cacheTuple)) return;
                
                var modDir = Path.Combine(KDebugEditorData.Refs.UserModulesFolder.AbsPath, pack);
                
                if (Directory.Exists(modDir))
                {
                    Directory.Delete(modDir);
                }
                
                CopyDirectory(cacheTuple.Path, modDir, true);
                
                Install(cacheTuple.Module, false);
            }
        }
        
        public static void Remove(string package)
        {
            var cachedModules = GetCachedModules();
            
            if (!cachedModules.TryGetValue(package, out var cache)) return;
            
            var modDir = Path.Combine(KDebugEditorData.Refs.UserModulesFolder.Path, package);
            
            if (!Directory.Exists(modDir)) return;
            
            AssetDatabase.StartAssetEditing();

            AssetDatabase.DeleteAsset(modDir);
            
            Uninstall(cache.Module, false);
            
            AssetDatabase.StopAssetEditing();
            AssetDatabase.Refresh();
            
            KDebugEditor.Compiler.Recompile();
        }
        
        internal static void Install(string moduleInfoPath, bool assetDatabaseRefresh = true)
        {
            var module = GetModuleFromPackageInfo(moduleInfoPath);
            
            Install(module, assetDatabaseRefresh);
        }
        
        internal static void Install(KDebuggerModule module, bool assetDatabaseRefresh = true)
        {
            if (!module.IsValid) return;
            if (!Installed.TryAdd(module.Package, module)) return;

            KDebugEditor.Compiler.AddDefineToCscRsp(module.Define, assetDatabaseRefresh);
        }
        
        internal static void Uninstall(string moduleInfoPath, bool assetDatabaseRefresh = true)
        {
            var module = GetModuleFromPackageInfo(moduleInfoPath);
            
            if (!module.IsValid) return;
            
            Uninstall(module, assetDatabaseRefresh);
        }
        
        internal static void Uninstall(KDebuggerModule module, bool assetDatabaseRefresh = true)
        {
            Installed.Remove(module.Package);
            
            KDebugEditor.Compiler.RemoveDefineFromCscRsp(module.Define, assetDatabaseRefresh);
        }
        
        [InitializeOnLoadMethod]
        public static void ValidateInstalls()
        {
            var modules = AssetDatabase
                .FindAssets("kdbg_package")
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(t => t.EndsWith(PACKAGE_DEFINITION_FILE_NAME))
                .Select(GetModuleFromPackageInfo)
                .ToArray();
            
            Installed = modules.ToDictionary(k => k.Package, v => v);
            
            var oldDefines = KDebugEditor.Compiler.ReadDefinesFromCscRsp();
            var newDefines = modules.Select(t => t.Define).ToArray();
            
            if (newDefines.Equals(oldDefines)) return;
            
            if (!newDefines.Equals(oldDefines))
            {
                KDebugEditor.Compiler.WriteDefinesToCscRsp(newDefines);
            }
        }
        
        public static KDebuggerModule GetModuleFromPackageInfo(string assetPath)
        {
            var path = Path.GetDirectoryName(Application.dataPath);
            path = path == null ? assetPath : Path.Combine(path, assetPath);
            
            var rawModuleInfo = File.ReadAllText(path);
            var module = KDebuggerModule.FromJson(rawModuleInfo);
            
            return module;
        }
        
        public static string PackFolderToModule(DirectoryInfo dir)
        {
            return null;
        }
        
        public static string UnpackModuleToFolder(FileInfo file)
        {
            return null;
        }
        
        internal static Dictionary<string, (string Path, KDebuggerModule Module)> GetCachedModules(
            bool forceUpdateCache = false, ModuleSource loadedModulesType = ModuleSource.All)
        {
            var allModules = new Dictionary<string, (string Path, KDebuggerModule Module)>();
            var builtInModules = new Dictionary<string, (string Path, KDebuggerModule Module)>();
            var externalModules = new Dictionary<string, (string Path, KDebuggerModule Module)>();

            switch (loadedModulesType)
            {
                case ModuleSource.BuiltInOnly:
                    LoadBuiltIn();
                    break;
                case ModuleSource.ExternalOnly:
                    LoadExternal();
                    break;
                case ModuleSource.All:
                default:
                    LoadBuiltIn();
                    LoadExternal();
                    break;
            }
            
            return allModules;
            
            void LoadBuiltIn()
            {
                var builtInModuleArchives = Directory
                    .GetFiles(Path.Combine(KDebugEditorData.Refs.RootFolder.Path, "Packages", "Built In Modules"))
                    .Where(t => t.EndsWith("zip"))
                    .ToArray();
                
                foreach (var moduleArchivePath in builtInModuleArchives)
                {
                    var mod = GenerateModuleCache(moduleArchivePath, forceUpdateCache);
                    
                    if (!builtInModules.TryAdd(mod.PackageId, (mod.Path, mod.Module))) return;
                    
                    allModules.Add(mod.PackageId, (mod.Path, mod.Module));
                }
                
                BuiltInModules = builtInModules.Keys.ToArray();
            }

            void LoadExternal()
            {
                // TODO: Make getting and loading external modules
            }
        }

        internal static (string PackageId, string Path, KDebuggerModule Module) GenerateModuleCache(
            string archivePath, bool forceUpdateCache = false)
        {
            var cacheDir = KDebugEditor.Resources.CacheDirectory.CreateSubdirectory("Modules");
            
            using var zip = ZipFile.OpenRead(archivePath);

            var entry = zip.GetEntry(PACKAGE_DEFINITION_FILE_NAME);

            if (entry == null)
            {
                foreach (var ent in zip.Entries)
                {
                    if (ent.Name == PACKAGE_DEFINITION_FILE_NAME)
                    {
                        entry = ent;
                    }
                }
            }

            if (entry == null) return default;

            var temp = Path.GetTempFileName();

            if (File.Exists(temp))
            {
                File.Delete(temp);
            }

            entry.ExtractToFile(temp);

            var mod = KDebuggerModule.FromJson(File.ReadAllText(temp));

            if (!mod.IsValid) return default;

            var destPath = Path.Combine(cacheDir.FullName, $"{mod.Package}@{mod.RawVersion}");

            var existCachePath = Directory
                .GetDirectories(cacheDir.FullName, $"{mod.Package}@*")
                .FirstOrDefault();

            if (forceUpdateCache)
            {
                if (!string.IsNullOrEmpty(existCachePath))
                {
                    Directory.Delete(existCachePath, true);

                    zip.ExtractToDirectory(destPath);
                }
            }
            else
            {
                var existCacheValues = existCachePath?
                    .Split('@');

                if (existCacheValues != null && existCacheValues.Length > 0)
                {
                    if (existCacheValues[1] != mod.RawVersion)
                    {
                        Directory.Delete(existCachePath, true);

                        zip.ExtractToDirectory(destPath);
                    }
                }
                else
                {
                    zip.ExtractToDirectory(destPath);
                }
            }

            return (mod.Package, destPath, mod);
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

        internal enum ModuleSource
        {
            All,
            BuiltInOnly,
            ExternalOnly,
        }
    }
}