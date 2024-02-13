using System;
using System.Collections.Generic;
using System.Linq;
using KDebugger.Editor;
using KDebugger.Editor.PackageManager;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace KDebugger.Editor.UI.ModuleCreator
{
    public class ModuleCreatorWindow : EditorWindow
    {
        [SerializeField] private VisualTreeAsset _visualTree;

        private readonly List<DependencyInfo> _dependency = new List<DependencyInfo>();
        private readonly List<LinkInfo> _links = new List<LinkInfo>();
        
        public static void ShowWindow()
        {
            var window = GetWindow<ModuleCreatorWindow>(true);
            window.minSize = new Vector2(700, 450);
        
            window.titleContent = new GUIContent("Create new module");
        }
        
        public void CreateGUI()
        {
            var root = rootVisualElement;
            
            #region Root
            {
                var tree = _visualTree.Instantiate();
                
                tree.style.flexGrow = 1;

                root.Add(tree);
            }
            #endregion
            
            #region Create basic containters
            {
                {
                    var listView = root.Q<ListView>("container__links");
                    
                    listView.itemsSource = _links;

                    listView.makeItem = () =>
                    {
                        var element = new VisualElement
                        {
                            style = 
                            {
                                flexDirection = new StyleEnum<FlexDirection>(FlexDirection.Row), 
                                flexGrow = 1,
                                marginLeft = 2,
                                marginRight = 2,
                                paddingRight = 10,
                            }
                        };
                        
                        var linkName = new TextField
                        {
                            name = "name",
                            maxLength = 24,
                            style = { width = Length.Percent(40f) },
#if UNITY_2022_1_OR_NEWER
                            textEdition = { placeholder = "name..." },
#endif
                        };
                        var url = new TextField
                        {
                            name = "url",
                            style = { width = Length.Percent(60f) },
#if UNITY_2022_1_OR_NEWER
                            textEdition = { placeholder = "url..." },
#endif
                        };
                        
                        element.Add(linkName);
                        element.Add(url);
                        
                        return element;
                    };
                }
                
                {
                    var listView = root.Q<ListView>("container__dependency");
                    
                    listView.itemsSource = _dependency;

                    listView.makeItem = () =>
                    {
                        var element = new VisualElement
                        {
                            style = 
                            {
                                flexDirection = new StyleEnum<FlexDirection>(FlexDirection.Row), 
                                flexGrow = 1,
                                marginLeft = 2,
                                marginRight = 2,
                                paddingRight = 10,
                            }
                        };
                        
                        var package = new TextField
                        {
                            name = "package",
                            maxLength = 48,
                            style = { width = Length.Percent(70f) },
#if UNITY_2022_1_OR_NEWER
                            textEdition = { placeholder = "package..." },
#endif
                        };
                        var version = new TextField
                        {
                            name = "version",
                            maxLength = 16,
                            style = { width = Length.Percent(30f) },
#if UNITY_2022_1_OR_NEWER
                            textEdition = { placeholder = "version..." },
#endif
                        };
                        
                        element.Add(package);
                        element.Add(version);
                        
                        return element;
                    };
                }
                
                {
                    
                }
                
            }
            #endregion
            
            #region Init action elements
            {
                var addToolbarMenu = root.Q<ToolbarMenu>("file");
                
                addToolbarMenu.menu.AppendAction("Save & Install", action =>
                {
                    foreach (var dep in _dependency)
                    {
                        Debug.LogWarning(dep.ToString());
                    }
                    // var module = CreateModuleFromProperties();

                    
                    Close();
                });
                addToolbarMenu.menu.AppendAction("Save As...", action =>
                {
                    var module = CreateModuleFromProperties();
                    
                    Close();
                });
                
                root.Q<Button>("show-dev-manual").clicked += () => 
                    Application.OpenURL($"{KDebugEditorData.DebuggerDocs}/dev-manual/");
                
                // root.Q<Button>("save").clicked += ;
            }
            #endregion
        }

        private KDebuggerModule CreateModuleFromProperties()
        {
            var root = rootVisualElement;
            
            var authorName = root.Q<TextField>("mod__name").text;
            var authorEmail = root.Q<TextField>("mod__email").text;
            var authorUrl = root.Q<TextField>("mod__url").text;
            
            // var author = new KDebuggerModule.AuthorInfo(null, null, null);
            
            if (string.IsNullOrEmpty(authorEmail) && string.IsNullOrEmpty(authorName) && string.IsNullOrEmpty(authorUrl))
            {
                // author = new KDebuggerModule.AuthorInfo(authorName, authorEmail, authorUrl);
            }

            {
                var package = root.Q<TextField>("mod__package");
                var displayName = root.Q<TextField>("mod__display-name");
                var version = root.Q<TextField>("mod__version");
                var define = root.Q<TextField>("mod__define");
                var description = root.Q<TextField>("mod__description");
                var dependency = _dependency.ToDictionary(k => k.Package, v => v.Version);
                var links = _links.ToDictionary(k => k.Name, v => v.Url);

                var module = new KDebuggerModule
                (
                    package:        package.text,
                    displayName:    displayName.text,
                    version:        version.text,
                    define:         define.text
                    // description:    string.IsNullOrEmpty(description.text) ? null : description.text,
                    // dependencies:   dependency,
                    // author:         author, 
                    // links:          links
                );

                return module;
            }
        }
        
        [Serializable]
        public readonly struct DependencyInfo
        {
            public readonly string Package;
            public readonly string Version;

            public DependencyInfo(string package, string version)
            {
                Package = package;
                Version = version;
            }

            public override string ToString()
            {
                return $"{Package} @ {Version}";
            }
        }
        
        [Serializable]
        public readonly struct LinkInfo
        {
            public readonly string Name;
            public readonly string Url;

            public LinkInfo(string name, string url)
            {
                Name = name;
                Url = url;
            }
        }
    }
}
