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
        private const string SCRIPT_CONTENT_TAB = @"using System;
using JetBrains.Annotations;
using KDebugger.Core;
using KDebugger.Services.Panel.Tabs;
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
        
        [Title(""Views"")]
        [SerializeField] private {Tab}TabMainView _mainView;
        
        #region Tab Callbacks
        
        // Callback for initial installation when not all components have been loaded yet.
        protected override void OnSetup(TabController controller)
        {
            API = new TabAPI(this, (TabSettings) Settings);
        }
        
        // Callback to initialize all views. Most components are already loaded by this time.
        protected override void OnSetupViews()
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

// Adds a tab to a shared container for access via `KDebug.Tabs`
public sealed partial class DebugTabsContainer
{
    private {Tab}Tab.TabAPI {TabField};
    
    public {Tab}Tab.TabAPI {Tab} => !{TabField}.Available
        ? {TabField} = Tabs.Has<{Tab}Tab>()
            ? Tabs.Get<{Tab}Tab>().API
            : default
        : {TabField};
}";

        private const string SCRIPT_CONTENT_TAB_MAIN_VIEW = @"using KDebugger.Services.Panel.Tabs;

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
        
// #if KDEBUGGER
//         [MenuItem("KDebugger/Create mod")]
//         public static void Test()
//         {
//             var mod = new KDebuggerModule("Test", "Test Module", "1.0.0", "TESTMOD")
//             {
//                 author = new KDebuggerModule.AuthorInfo("TestAuthor")
//                 {
//                     email = "example@example.com",
//                     url = "example.com",
//                 },
//                 description = "Example description",
//             };
//             
//             var module = Create_Module("Example Module", mod, new Type[]
//             {
//                 typeof(CommandProvider),
//                 typeof(VisualParameterProvider),
//             });
//             
//             Create_Tab(module, "TestTab", "Test Tab", true);
//             
//             AssetDatabase.Refresh();
//         }
// #endif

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
                var moduleJson = JsonUtility.ToJson(module, true);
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
                        var instance = ScriptableObject.CreateInstance(provider);
                        var instancePath = Path.Combine(providersPath, $"{ObjectNames.NicifyVariableName(provider.Name)}.asset");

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
            Create_Tab(modulePath, template.Name, template.Title, template.CreateExamples, template.Icon);
        }
        
        [PublicAPI]
        public static void Create_Tab([NotNull] string modulePath, [NotNull] string moduleName, [NotNull] string title, 
            bool example = false, Texture2D icon = null)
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

                    if (icon == null)
                    {
                        using (File.Create(Path.Combine(iconsDir.FullName, $"tab_icon-{moduleName.ToSnakeCase()} (replace with your icon).png.stub"))) {}
                    }
                    else
                    {
                        using var stream = File.Create(Path.Combine(iconsDir.FullName, $"tab_icon-{moduleName.ToSnakeCase()}.png"));
                        
                        stream.Write(icon.EncodeToPNG());
                    }
                    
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
                
                // Examples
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
        private static string GetRelativeToAssets(string absPath)
        {
            return Path.GetRelativePath(Application.dataPath, absPath);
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
            public Texture2D Icon;
            public bool CreateExamples;
        }
    }
}