using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using KDebugger.Editor;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace KDebugger.PackageManager.AddonCreator
{
    public class AddonCreatorWindow : EditorWindow
    {
        [SerializeField] private VisualTreeAsset _visualTree;
        [SerializeField] private StyleSheet _styleSheet;

        private readonly List<DependencyInfo> _dependency = new();
        
        private readonly List<LinkInfo> _links = new();
        
        public static void ShowWindow()
        {
            var window = GetWindow<AddonCreatorWindow>(true);
            window.minSize = new Vector2(700, 450);
        
            window.titleContent = new GUIContent("Create new addon");
        }
        
        public void CreateGUI()
        {
            var root = rootVisualElement;
            
            rootVisualElement.styleSheets.Add(_styleSheet);
            _visualTree.CloneTree(rootVisualElement);
            
            #region Create basic containters
            {
                {
                    var listView = root.Q<ListView>("dependencyContainer");
                    
                    listView.bindingPath = nameof(_dependency);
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
                            textEdition = { placeholder = "package..." },
                        };
                        var version = new TextField
                        {
                            name = "version",
                            maxLength = 16,
                            style = { width = Length.Percent(30f) },
                            textEdition = { placeholder = "version..." },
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
                    // var addon = CreateAddonFromProperties();

                    
                    Close();
                });
                addToolbarMenu.menu.AppendAction("Save As...", action =>
                {
                    var addon = CreateAddonFromProperties();
                    
                    Close();
                });
                
                root.Q<Button>("show-dev-manual").clicked += () => 
                    Application.OpenURL($"{KDebuggerEditorConst.KDEBUGGER_DOCUMENTATION_SITE}/dev-manual/");
                
                // root.Q<Button>("save").clicked += ;
            }
            #endregion
        }

        private KDebuggerModule CreateAddonFromProperties()
        {
            var root = rootVisualElement;
            
            var description = root.Q<TextField>("addon__description").text;
            
            var authorName = root.Q<TextField>("author__name").text;
            var authorEmail = root.Q<TextField>("author__email").text;
            var authorUrl = root.Q<TextField>("author__url").text;
            
            KDebuggerModule.AuthorInfo author = null;
            if (string.IsNullOrEmpty(authorEmail) && string.IsNullOrEmpty(authorName) && string.IsNullOrEmpty(authorUrl))
            {
                author = new KDebuggerModule.AuthorInfo
                {
                    Name = authorName,
                    Email = authorEmail,
                    Url = authorUrl
                };
            }
            
            var addon = new KDebuggerModule
            {
                Package = root.Q<TextField>("addon__package").text,
                DisplayName = root.Q<TextField>("addon__display-name").text,
                Version = root.Q<TextField>("addon__version").text,
                Define = root.Q<TextField>("addon__define").text,
                Description = string.IsNullOrEmpty(description) ? null : description,
                Dependencies = _dependency.ToDictionary(k => k.Package, v => v.Version),
                Author = author,
                Links = _links.ToDictionary(k => k.Name, v => v.Url),
            };

            return addon;
        }
        
        [UsedImplicitly]
        [Flags]
        public enum ExampleContent
        {
            None,
            Tabs,
            Tools,
        }
        
        [Serializable]
        public sealed class DependencyInfo
        {
            public string Package;
            public string Version;

            public DependencyInfo()
            {
            }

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
        public sealed class LinkInfo
        {
            public string Name;
            public string Url;

            public LinkInfo(string name, string url)
            {
                Name = name;
                Url = url;
            }
        }
    }
}
