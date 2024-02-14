using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using KDebugger.Editor.Helpers;
using KDebugger.Editor.PackageManager;
using UnityEditor;
using UnityEngine;

#if KDEBUGGER
using KDebugger.Services.Commands;
using KDebugger.Services.VisualParameters;
#endif

namespace KDebugger.Editor.Tools
{
    internal static class ModuleTemplateCreator
    {
        private static string[] _tabFileStructure =
        {
            "Tabs/{tab}/Code/Runtime/Editor/",
            "Tabs/{tab}/Code/Runtime/Views/",
            "Tabs/{tab}/Art/Icons/",
            "Tabs/{tab}/Prefabs/",
            "Tabs/{tab}/Examples/",
        };
        
        private const string SCRIPT_CONTENT_TAB = @"using System;
using JetBrains.Annotations;
using KDebugger.Core;
using KDebugger.Services.Tabs;
using KDebugger.Tabs;
using KDebugger.Tabs.{Tab}.Views;
using UnityEngine;

// ReSharper disable once CheckNamespace
namespace KDebugger.Tabs
{
    public sealed class {Tab}Tab : DebugTab, IDebugTabSettings
    {
        public TabAPI API { get; private set; }
        public DebugTabSettings Settings { get; set; } = new TabSettings();
        
        [Title(""Views"", DrawLine = true)]
        [SerializeField] private {Tab}TabMainView _mainView;
        
        #region Tab Callbacks
        
        protected override void OnPreSetup(TabController controller)
        {
            API = new TabAPI(this, (TabSettings) Settings);
        }
        
        protected override void OnSetup()
        {
            _mainView.Setup(this);
        }
        
        protected override void OnDispose()
        {
        }
        
        internal override void OnTabEnter()
        {
        }
        
        internal override void OnTabExit()
        {
        }
        
        internal override void OnTabReload()
        {
            _mainView.Refresh();
        }
        
        #endregion

        #region Private API

        // API for use within this class.
        
        

        #endregion
        
        #region Internal API
        
        // API used inside the module by other elements of this module,
        // it is recommended to mark all methods in this block with the access modifier internal.
        
        
        
        #endregion
        
        [PublicAPI]
        public readonly struct TabAPI
        {
            internal readonly {Tab}Tab TabInstance;
            internal readonly TabSettings TabSettings;
            
            public bool Available => (bool) TabInstance;
            
            public TabAPI({Tab}Tab tab, TabSettings settings)
            {
                TabInstance = tab;
                TabSettings = settings;
            }
            
            // API methods here.
            
            
        }
        
        [Serializable]
        public sealed class TabSettings : DebugTabSettings 
        {
            // Settings here.
            
            
        }
    }
}

public sealed partial class DebugTabsContainer
{
    private {Tab}Tab.TabAPI {TabField};
    
    public {Tab}Tab.TabAPI {Tab} => !{TabField}.Available
        ? {TabField} = Tabs.Has<{Tab}Tab>()
            ? Tabs.Get<{Tab}Tab>().API
            : default
        : {TabField};
}";

        private const string SCRIPT_CONTENT_TAB_MAIN_VIEW = @"using KDebugger.Services.Tabs;

// ReSharper disable once CheckNamespace
namespace KDebugger.Tabs.{Tab}.Views
{
    internal sealed class {Tab}TabMainView : DebugTabView<{Tab}Tab>
    {
        protected override void OnSetup()
        {
            
        }

        protected override void Dispose()
        {
            
        }

        public override void Refresh()
        {
            
        }
    }
}";
            
        private const string SCRIPT_CONTENT_EXAMPLE = @"using KDebugger.Core;

// ReSharper disable once CheckNamespace
namespace KDebugger.Tabs.{Tab}.Examples
{
    internal sealed class {Module}Example : KExample
    {
        public override void Setup()
        {
            
        }
        
        public override void Dispose()
        {
            
        }
    }
}";
        
        [MenuItem("KDebugger/Create mod")]
        public static void Test()
        {
            var mod = new KDebuggerModule("Test", "Test Module", "1.0.0", "TESTMOD")
            {
                author = new KDebuggerModule.AuthorInfo("HoSHIZA")
                {
                    email = "GayMail@gay.cum",
                    url = "penetration.com",
                },
                description = "Хачю питсы",
            };
            
            var module = Create_Module("Example Module", mod, new Type[]
            {
#if KDEBUGGER
                typeof(CommandProvider),
                typeof(VisualParameterProvider),
#endif
            });
            
            Create_Tab(module, "OneTest", "One", true);
            
            AssetDatabase.Refresh();
        }
        
        public static string Create_Module([NotNull] string path, [NotNull] KDebuggerModule module, 
            Type[] providers = null)
        {
            DirectoryInfo modDir;

            path = Path.Combine(KDebugEditorData.Refs.UserModulesFolder.Path, path);
            
            // Create Root Directory
            {
                if (Directory.Exists(path))
                {
                    Debug.LogError("The module already exists in such a directory");
    
                    return null;
                }
                
                modDir = Directory.CreateDirectory(path);
            }
            
            // Package.json
            {
                var moduleJson = JsonUtility.ToJson(module, true);
                var moduleJsonPath = Path.Combine(modDir.FullName, "kdbg_package.json");
                
                using (var stream = File.CreateText(moduleJsonPath))
                {
                    stream.Write(moduleJson);
                }
                
                AsmdefRefsCreator.Create_Debugger_Reference(GetRelativeToAssets(modDir.FullName));
            }
            
            // SubFolders
            {
                if (providers != null && providers.Length > 0)
                {
                    var providersDir = modDir.CreateSubdirectory("Providers");
                    var providersPath = Path.Combine(path, "Providers");
                    
                    foreach (var provider in providers)
                    {
                        var instance = ScriptableObject.CreateInstance(provider);
                        var instancePath = Path.Combine(providersPath, $"{ObjectNames.NicifyVariableName(provider.Name)}.asset");

                        AssetDatabase.CreateAsset(instance, instancePath);
                        AssetDatabase.SaveAssets();
                    }
                }
            }
            
            return path;
        }

        public static void Create_Tab([NotNull] string modulePath, [NotNull] string moduleName, [NotNull] string title, 
            bool example = false)
        {
            if (string.IsNullOrEmpty(modulePath)) return;
            
            var moduleDir = new DirectoryInfo(modulePath);

            if (!File.Exists(Path.Combine(moduleDir.FullName, "kdbg_package.json")))
            {
                Debug.LogError("You are trying to create a tab outside of the module!");
                
                return;
            }

            if (moduleDir.GetDirectories().Any(t => t.Name == moduleName))
            {
                Debug.LogError("The tab already exists in such a module");
                
                return;
            }
            
            var tabName = moduleName.ToPascalCase();
            
            // Folder structure
            {
                var tabDir = moduleDir.CreateSubdirectory("Tabs").CreateSubdirectory(moduleName);
                
                // Resources
                {
                    var iconsDir = tabDir.CreateSubdirectory("Art").CreateSubdirectory("Icons");
                    
                    using (File.Create(Path.Combine(iconsDir.FullName, $"tab_icon-{moduleName.ToSnakeCase()} (replace with your icon).stub"))) {}
                    
                    tabDir.CreateSubdirectory("Prefabs");
                    
                    tabDir.CreateSubdirectory("Resources")
                        .CreateSubdirectory("KDebugger")
                        .CreateSubdirectory("Modules")
                        .CreateSubdirectory(moduleName)
                        .CreateSubdirectory("Tabs")
                        .CreateSubdirectory(tabName);
                }
                
                // Code
                {
                    var codeDir = tabDir.CreateSubdirectory("Code").CreateSubdirectory("Runtime");
                    
                    // Tab
                    {
                        var tabFilePath = Path.Combine(codeDir.FullName, $"{tabName}Tab.cs");
                        using (var stream = File.CreateText(tabFilePath))
                        {
                            stream.Write(SCRIPT_CONTENT_TAB
                                .Replace("{Tab}", tabName)
                                .Replace("{TabField}", $"_{moduleName.ToCamelCase()}")
                            );
                        }
                    }
                    
                    // Tab Views
                    {
                        var viewsDir = codeDir.CreateSubdirectory("Views");
                        var mainViewDir = viewsDir.CreateSubdirectory("Main");

                        var viewFilePath = Path.Combine(mainViewDir.FullName, $"{tabName}TabMainView.cs");
                        using (var stream = File.CreateText(viewFilePath))
                        {
                            stream.Write(SCRIPT_CONTENT_TAB_MAIN_VIEW
                                .Replace("{Tab}", tabName)
                            );
                        }
                    }
                }
                
                if (example)
                {
                    var examplesDir = tabDir.CreateSubdirectory("Examples");

                    var exampleFilePath = Path.Combine(examplesDir.FullName, $"{tabName}Example.cs");
                    using (var stream = File.CreateText(exampleFilePath))
                    {
                        stream.Write(SCRIPT_CONTENT_EXAMPLE
                            .Replace("{Module}", Path.GetDirectoryName(modulePath).ToPascalCase())
                            .Replace("{Tab}", tabName)
                        );
                    }
                }
            }
        }
        
        [MethodImpl(256)]
        private static string GetRelativeToAssets(FileSystemInfo dir)
        {
            return GetRelativeToAssets(dir.FullName);
        }
        
        [MethodImpl(256)]
        private static string GetRelativeToAssets(string absPath)
        {
            return Path.GetRelativePath(Application.dataPath, absPath);
        }
    }
}