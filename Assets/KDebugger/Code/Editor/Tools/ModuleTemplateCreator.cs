using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using KDebugger.Editor.Helpers;
using KDebugger.Editor.PackageManager;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace KDebugger.Editor.Tools
{
    internal static class ModuleTemplateCreator
    {
        private static Texture2D DefaultIcon => Resources.Load<Texture2D>("KDebugger/Internal/Templates/DefaultIcon");
        private static Object PrefabTabTemplate => Resources.Load("KDebugger/Internal/Templates/TabTemplate");
        
        [PublicAPI]
        public static string Create_Module([NotNull] string relativePath, ModuleTemplate template, TabTemplate[] tabTemplates)
        {
            var mod = Create_Module(relativePath, template.Module, template.Providers);

            foreach (var tabTemplate in tabTemplates)
            {
                Create_Tab(template.Module.Package, tabTemplate);
            }
            
            return mod;
        }
        
        [PublicAPI]
        public static string Create_Module([NotNull] string relativePath, ModuleTemplate template)
        {
            return Create_Module(relativePath, template.Module, template.Providers);
        }
        
        [PublicAPI]
        public static string Create_Module([NotNull] string relativePath, KDebuggerModule module, 
            Type[] providers = null)
        {
            DirectoryInfo moduleDir;

            relativePath = Path.Combine(KDebugEditorData.Refs.UserModulesFolder.Path, relativePath);
            
            // Create Root Directory
            {
                if (Directory.Exists(relativePath))
                {
                    Debug.LogError("The module already exists in such a directory");
    
                    return null;
                }
                
                moduleDir = Directory.CreateDirectory(relativePath);
            }
            
            // kdbg_package.json
            {
                var moduleJson = module.ToJson();
                var moduleJsonPath = Path.Combine(moduleDir.FullName, "kdbg_package.json");
                
                using (var stream = File.CreateText(moduleJsonPath))
                {
                    stream.Write(moduleJson);
                }
                
                AsmdefRefsCreator.Create_Debugger_Reference(GetRelativeToAssets(moduleDir.FullName));
            }
            
            // SubFolders
            {
                if (providers != null && providers.Length > 0)
                {
                    var providersDir = moduleDir.CreateSubdirectory("Providers");
                    var providersPath = Path.Combine(relativePath, "Providers");
                    
                    foreach (var provider in providers)
                    {
                        var attr = provider.GetCustomAttribute<CreateAssetMenuAttribute>();
                        var providerName = attr == null || string.IsNullOrEmpty(attr.fileName) 
                            ? ObjectNames.NicifyVariableName(provider.Name)
                            : attr.fileName;
                        
                        var instance = ScriptableObject.CreateInstance(provider);
                        var instancePath = Path.Combine(providersPath, $"{providerName}.asset");
                        
                        AssetDatabase.CreateAsset(instance, instancePath);
                        AssetDatabase.SaveAssets();
                    }
                }
            }
            
            return relativePath;
        }

        [PublicAPI]
        public static void Create_Tab([NotNull] string modulePath, TabTemplate template)
        {
            Create_Tab(modulePath, template.Name, template.Title, template.CreateExamples, template.IconPath);
        }
        
        [PublicAPI]
        public static void Create_Tab([NotNull] string modulePath, [NotNull] string tabName, [NotNull] string title, 
            bool example = false, string iconPath = null)
        {
            if (string.IsNullOrEmpty(modulePath)) return;
            
            var moduleDir = new DirectoryInfo(modulePath);

            if (!File.Exists(Path.Combine(moduleDir.FullName, "kdbg_package.json")))
            {
                Debug.LogError("You are trying to create a tab outside of the module!");
                
                return;
            }

            if (moduleDir.GetDirectories().Any(t => t.Name == tabName))
            {
                Debug.LogError("The tab already exists in such a module");
                
                return;
            }
            
            var tabNamePascal = tabName.ToPascalCase();
            var tabNameSnake = tabName.ToSnakeCase();
            var tabNameCamel = tabName.ToCamelCase();
            var iconAssetPath = string.Empty;
            
            // Folder structure
            {
                var tabDir = moduleDir.CreateSubdirectory("Tabs").CreateSubdirectory(tabNamePascal);
                
                // Resources
                {
                    var iconsDir = tabDir.CreateSubdirectory("Art").CreateSubdirectory("Icons");
                    
                    if (string.IsNullOrEmpty(iconPath) || !File.Exists(iconPath) || !iconPath.EndsWith(".png"))
                    {
                        var icon = DefaultIcon;
                        iconAssetPath = Path.Combine(GetRelativeToAssets(iconsDir.FullName), $"tab_icon-{tabNameSnake}.png");
                        
                        AssetDatabase.CopyAsset(AssetDatabase.GetAssetPath(icon), iconAssetPath);
                    }
                    else
                    {
                        iconAssetPath = Path.Combine(iconsDir.FullName, $"tab_icon-{tabNameSnake}.png");
                        using var stream = File.Create(iconAssetPath);
                        
                        stream.Write(File.ReadAllBytes(iconPath));
                    }
                    
                    tabDir.CreateSubdirectory("Prefabs");
                    tabDir.CreateSubdirectory("ScriptableObjects");
                    
                    tabDir.CreateSubdirectory("Resources")
                        .CreateSubdirectory("KDebugger")
                        .CreateSubdirectory("Modules")
                        .CreateSubdirectory(moduleDir.Name)
                        .CreateSubdirectory("Tabs")
                        .CreateSubdirectory(tabNamePascal);
                }
                
                // Code
                {
                    var codeDir = tabDir.CreateSubdirectory("Code").CreateSubdirectory("Runtime");
                    
                    // Tab
                    {
                        var tabFilePath = Path.Combine(codeDir.FullName, $"{tabNamePascal}Tab.cs");
                        using (var stream = File.CreateText(tabFilePath))
                        {
                            stream.Write(ModuleTemplateCreatorTemplates.TAB_CONTENT
                                .Replace("{ModuleName}", moduleDir.Name.ToPascalCase())
                                .Replace("{PackageId}", moduleDir.Name)
                                .Replace("{TabField}", $"_{tabNameCamel}")
                                .Replace("{Tab}", tabNamePascal)
                            );
                        }
                    }
                    
                    // Tab Views
                    {
                        var viewsDir = codeDir.CreateSubdirectory("Views");
                        var mainViewDir = viewsDir.CreateSubdirectory("Main");

                        var viewFilePath = Path.Combine(mainViewDir.FullName, $"{tabNamePascal}TabMainView.cs");
                        using (var stream = File.CreateText(viewFilePath))
                        {
                            stream.Write(ModuleTemplateCreatorTemplates.TAB_MAIN_VIEW_CONTENT
                                .Replace("{ModuleName}", moduleDir.Name.ToPascalCase())
                                .Replace("{PackageId}", moduleDir.Name)
                                .Replace("{TabField}", $"_{tabNameCamel}")
                                .Replace("{Tab}", tabNamePascal)
                            );
                        }
                    }
                }
                
                // Examples
                if (example)
                {
                    var examplesDir = tabDir.CreateSubdirectory("Examples");

                    var exampleFilePath = Path.Combine(examplesDir.FullName, $"{tabNamePascal}Example.cs");
                    using (var stream = File.CreateText(exampleFilePath))
                    {
                        stream.Write(ModuleTemplateCreatorTemplates.EXAMPLE_CONTENT
                            .Replace("{ModuleName}", moduleDir.Name.ToPascalCase())
                            .Replace("{PackageId}", moduleDir.Name)
                            .Replace("{TabField}", $"_{tabNameCamel}")
                            .Replace("{Tab}", tabNamePascal)
                        );
                    }
                }
                
                // Prefab
                {
                    var cache = Path.Combine(KDebugEditor.Resources.CacheDirectory.FullName, "TemplateCreatorPrefabsToCreateData");
                    var has = File.Exists(cache);
                    using var stream = has ? File.AppendText(cache) : File.CreateText(cache);
                    
                    stream.Write($"{(has ? "\n" : "")}{GetRelativeToAssets(tabDir.FullName)}\u2192{tabNamePascal}\u2192{title}\u2192{iconAssetPath}");
                }
            }
        }
        
        [InitializeOnLoadMethod]
        private static void CreateTabPrefabs()
        {
            var cache = Path.Combine(KDebugEditor.Resources.CacheDirectory.FullName, "TemplateCreatorPrefabsToCreateData");
            
            if (!File.Exists(cache)) return;
            
            var split = File.ReadAllText(cache)
                .Split('\n')
                .Where(t => !string.IsNullOrWhiteSpace(t) && t.Contains('\u2192'))
                .ToArray();
            
            (string Path, string TabName, string TabTitle, string IconAssetPath)[] elements = split
                .Select(t => t.Split('\u2192'))
                .Select(t => (t[0], t[1], t[2], t[3]))
                .ToArray();
            
            File.Delete(cache);
            
            if (elements.Length == 0) return;
            
            var allTypes = AppDomain.CurrentDomain.GetAssemblies().SelectMany(t => t.GetTypes()).ToArray();
            
            foreach (var elem in elements)
            {
                var obj = PrefabUtility.InstantiatePrefab(PrefabTabTemplate) as GameObject;
                PrefabUtility.UnpackPrefabInstance(obj, PrefabUnpackMode.OutermostRoot, InteractionMode.AutomatedAction);
                
                obj!.name = $"Tab_{elem.TabName}";
                
                var tabType = allTypes.First(t => t.FullName == $"KDebugger.Tabs.{elem.TabName}Tab");
                var tabComponent = obj.AddComponent(tabType);
                
                var viewType = allTypes.First(t => t.FullName == $"KDebugger.Tabs.{elem.TabName}.Views.{elem.TabName}TabMainView");
                var mainViewComponent = obj.transform.GetChild(0).GetChild(0).gameObject.AddComponent(viewType);
                
                tabType.GetField("_title", BindingFlags.NonPublic | BindingFlags.Instance)
                    ?.SetValue(tabComponent, elem.TabTitle);
                
                tabType.GetField("_buttonIcon", BindingFlags.NonPublic | BindingFlags.Instance)
                    ?.SetValue(tabComponent, AssetDatabase.LoadAssetAtPath<Sprite>(Path.Combine("Assets", elem.IconAssetPath.Replace(".png", ""))));
                
                tabType.GetField("_mainView", BindingFlags.NonPublic | BindingFlags.Instance)
                    ?.SetValue(tabComponent, mainViewComponent);
                
                var prefabPath = Path.Combine("Assets", elem.Path, $"Tab_{elem.TabName}.prefab");
                
                var prefab = PrefabUtility.SaveAsPrefabAsset(obj, prefabPath);
                
                Object.DestroyImmediate(obj);
            }
            
            AssetDatabase.SaveAssets();
        }
        
        [MethodImpl(256)]
        private static string GetRelativeToAssets(string absPath, bool includeAssetsFolder = false)
        {
            return includeAssetsFolder
                ? Path.Combine("Assets", Path.GetRelativePath(Application.dataPath, absPath))
                : Path.GetRelativePath(Application.dataPath, absPath);
        }
        
        [Serializable]
        internal struct ModuleTemplate
        {
            public KDebuggerModule Module;
            public Type[] Providers;
        }
        
        [Serializable]
        internal struct TabTemplate
        {
            public string Name;
            public string Title;
            public string IconPath;
            public bool CreateExamples;
        }
    }
}