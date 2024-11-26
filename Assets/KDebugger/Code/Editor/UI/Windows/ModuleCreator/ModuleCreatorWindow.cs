using System;
using NiGames.Essentials.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

#if KDEBUGGER
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using KDebugger.Editor.Helpers;
using KDebugger.Editor.Helpers.Utilities;
using KDebugger.Editor.PackageManager;
using KDebugger.Editor.Tools;
using KDebugger.Editor.UI.Elements.FileExplorerElement;
using KDebugger.Workflow;
using UnityEditor.UIElements;
#endif

namespace KDebugger.Editor.UI.Windows.ModuleCreator
{
    public sealed class ModuleCreatorWindow : EditorWindow
    {
        [SerializeField] private VisualTreeAsset _visualTree;
        
        [SerializeField] private StyleSheet _commonStyleSheet;

        [SerializeField] private VisualTreeAsset _depListItemTemplate;
        [SerializeField] private VisualTreeAsset _linkListItemTemplate;
        [SerializeField] private VisualTreeAsset _tabDefItemTemplate;
        
        [SerializeField] private Texture2D _moduleInfoIcon;
        [SerializeField] private Texture2D _moduleElementsIcon;
        [SerializeField] private Texture2D _providersIcon;
        [SerializeField] private Texture2D _tabsIcon;
        [SerializeField] private Texture2D _docsIcon;
        [SerializeField] private Texture2D _linkIcon;
        
#if KDEBUGGER
        
        private TabView _tabs;
        
        private VisualElement _categoryContainer;
        private VisualElement _contentContainer;
        private int _tabListChildCount;
        
        public static void ShowWindow()
        {
            var window = GetWindow<ModuleCreatorWindow>();
            
            window.minSize = new Vector2(750, 415);
            window.titleContent = new GUIContent("Create KDebugger Module");
        }
        
        public void CreateGUI()
        {
            var root = rootVisualElement;
            
            #region Root
            {
                _visualTree.CloneTree(root);
                
                root.styleSheets.Add(_commonStyleSheet);
            }

            _categoryContainer = root.Q("root-tab-buttons");
            _contentContainer = root.Q("root-tab-content");

            #endregion
            
            Create_SideBar_Tabs();
            Create_SideBar_Links();
            
            Create_Tab_ModuleInfo();
            Create_Tab_Tabs();
            
            Create_CreateModuleButton();
            
            if (!EditorGUIUtility.isProSkin)
            {
                Color bgColor = new Color32(203, 203, 203, 255);
                root.Query(className: KDebuggerCommonStyleConst.COMMON_BACKGROUND_COLOR).ForEach(element =>
                {
                    element.style.backgroundColor = new StyleColor(bgColor);
                });
            }
        }
        
        #region Create Methods - SideBar
        
        private void Create_SideBar_Tabs()
        {
            _tabs = new TabView(_categoryContainer, _contentContainer)
                .Init();
            
            foreach (var tab in _tabs.Tabs)
            {
                switch (tab.Key)
                {
                    case "module-info":             SetIconToTab(tab, _moduleInfoIcon); break;
                    case "providers":               SetIconToTab(tab, _providersIcon); break;
                    case "tabs":                    SetIconToTab(tab, _tabsIcon); break;
                }
            }
            
            _categoryContainer.Q("module-elements").Q("icon").style.backgroundImage = 
                new StyleBackground(_moduleElementsIcon);
            
            return;
            
            [MethodImpl(256)]
            void SetIconToTab(KeyValuePair<string, TabView.TabPair> tab, Texture2D icon)
            {
                tab.Value.Button.Q("icon").style.backgroundImage = new StyleBackground(icon);
            }
        }
        
        private void Create_SideBar_Links()
        {
            _categoryContainer.Query(className: "tab__link-button").ForEach(btn =>
            {
                var link = btn.Q<Label>("link");
                var icon = btn.Q("icon");

                if (link == null || string.IsNullOrEmpty(link.text))
                {
                    btn.RemoveFromClassList("tab__link-button");
                    
                    return;
                }
                
                icon.style.backgroundImage = new StyleBackground(_linkIcon);

                btn.tooltip = link.text;
                
                btn.RegisterCallback<ClickEvent>(_ => Application.OpenURL(link.text));
            });
            
            _categoryContainer.Q("docs").Q("icon").style.backgroundImage = new StyleBackground(_docsIcon);
        }
        
        #endregion

        #region Create Methods - Content

        private void Create_Tab_ModuleInfo()
        {
            var tab = _tabs.GetTab("module-info");

            var package = tab.Q<TextField>("package");
            var displayName = tab.Q<TextField>("display-name");
            var define = tab.Q<TextField>("define");
            
            package.RegisterValueChangedCallback(evt =>
            {
                var newValue = ValidatePackageId(package, evt.newValue, evt.previousValue);
                
                var placeholder = KDebuggerModule.FormatDefine(newValue, newValue, true);
                
#if UNITY_2023_3_OR_NEWER
                define.textEdition.placeholder = placeholder;
#else
                if (string.Equals(define.value, placeholder, StringComparison.OrdinalIgnoreCase) ||
                    string.IsNullOrEmpty(define.value))
                {
                    define.SetValueWithoutNotify(placeholder);
                }
#endif
            });
            
            AddLengthValidatorToInputField(displayName, 3);
            
            define.RegisterValueChangedCallback(evt =>
            {
                var newValue =
                    string.Concat(evt.newValue.ToUpper().Where(t => "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789_ ".Contains(t)))
                        .ReplaceWhitespace("_") ?? string.Empty;
                
                if (!string.IsNullOrEmpty(newValue))
                {
                    if (newValue == "_")
                    {
                        newValue = string.Empty;
                    }
                    else if (newValue.Last() == '_')
                    {
                        newValue = $"{newValue.TrimEnd('_')}_";
                    }
                }
                
                define.SetValueWithoutNotify(newValue);
                
                if (evt.previousValue.Equals(newValue)) return;
                
                var valid = newValue == 
                    string.Empty || (newValue.Length >= 3 && RegexPatternHelper.Expressions.Define.IsMatch(newValue));
                
                SetInputFieldInvalid(define, !valid);
            });
            
            var ver = tab.Q("version");
            var verMajor = ver.Q<IntegerField>("major");
            var verMinor = ver.Q<IntegerField>("minor");
            var verPatch = ver.Q<IntegerField>("patch");
            
            verMajor.RegisterValueChangedCallback(_ => ValidateVersionInput());
            verMinor.RegisterValueChangedCallback(_ => ValidateVersionInput());
            verPatch.RegisterValueChangedCallback(_ => ValidateVersionInput());
            
            var unityVersion = tab.Q<TextField>("unity-version");
            
            unityVersion.RegisterValueChangedCallback(evt =>
            {
                var valid = unityVersion.value == string.Empty || KUnityVer.IsValid(evt.newValue);
                
                SetInputFieldInvalid(unityVersion, !valid);
            });
            
            tab.Q<Button>("unity-version_set-current").clicked += () =>
            {
                unityVersion.value = KUnityVer.Parse(Application.unityVersion).Core;
            };
            
            var deps = tab.Q<ScrollView>("deps");
            var optDeps = tab.Q<ScrollView>("opt-deps");
            var links = tab.Q<ScrollView>("links");
            
            ConfigureDepList(deps);
            ConfigureDepList(optDeps);
            
            CreateDepItem("kdebugger.essentials", "1.0.0", deps);
            
            var authorName = tab.Q<TextField>("author-name");
            
            AddLengthValidatorToInputField(authorName, 2);
            
            tab.Q<Button>("links_add-button").clicked += () =>
            {
                var elem = _linkListItemTemplate.Instantiate().Q();

                var linkName = elem.Q<TextField>("name");
                var linkUrl = elem.Q<TextField>("url");
                
                var remove = elem.Q("remove");
                
                remove.RegisterCallback<ClickEvent>(evt => 
                {
                    links.contentContainer.Remove(elem);

                    ValidateLinkItems();
                });

                linkName.RegisterValueChangedCallback(evt =>
                {
                    ValidateLinkItems();
                });

                linkUrl.RegisterValueChangedCallback(evt =>
                {
                    SetInputFieldInvalid(linkUrl, string.IsNullOrWhiteSpace(evt.newValue));
                });
                SetInputFieldInvalid(linkUrl, string.IsNullOrWhiteSpace(linkUrl.value));
                
                links.contentContainer.Add(elem);
                
                ValidateLinkItems();
            };
            
            return;
            
            void ValidateLinkItems()
            {
                var allValues = links.Query<TextField>("name");
                var groups = allValues.ToList().GroupBy(field => field.value);
                    
                allValues.ForEach(field =>
                {
                    var invalid = 
                        groups.Any(g => g.Key == field.value && g.Count() > 1) || 
                        string.IsNullOrWhiteSpace(field.value);
                        
                    SetInputFieldInvalid(field, invalid);
                });
            }
            
            string ValidatePackageId(TextField field, string newValue, string previousValue, bool markFieldInvalid = true)
            {
                newValue = string.Concat(newValue.ToLower().Where(t => "abcdefghijklmnopqrstuvwxyz0123456789_.".Contains(t)));
                
                if (!string.IsNullOrEmpty(newValue))
                {
                    if (newValue is "." or "_")
                    {
                        newValue = string.Empty;
                    }
                    else
                    {
                        newValue = newValue.Last() switch
                        {
                            '.' => $"{newValue.TrimEnd('.', '_')}.",
                            '_' => $"{newValue.TrimEnd('_', '.')}_",
                            _ => newValue
                        };
                    }
                }
                
                field.SetValueWithoutNotify(newValue);

                if (!markFieldInvalid) return newValue;
                if (previousValue.Equals(newValue)) return newValue;
                
                var valid = newValue == 
                    string.Empty || (newValue.Length >= 3 && RegexPatternHelper.Expressions.Package.IsMatch(newValue));
                
                SetInputFieldInvalid(field, !valid);
                
                return newValue;
            }

            void ValidateVersionInput()
            {
                var invalid = verMajor.value == 0 && verMinor.value == 0 && verPatch.value == 0;
                
                SetInputFieldInvalid(verMajor, invalid);
                SetInputFieldInvalid(verMinor, invalid);
                SetInputFieldInvalid(verPatch, invalid);
            }
            
            void ConfigureDepList(ScrollView view)
            {
                var id = tab.Q<TextField>($"{view.name}_package-id");
                var button = tab.Q<Button>($"{view.name}_add-button");
                
                button.SetEnabled(false);
                
                id.RegisterValueChangedCallback(evt =>
                {
                    var newValue = ValidatePackageId(id, evt.newValue, evt.previousValue);
                    
                    var valid = 
                        !string.IsNullOrWhiteSpace(newValue) && newValue.Length >= 3 &&
                        view.contentContainer.Q(newValue) == null &&
                        newValue != package.value;
                    
                    button.SetEnabled(valid);
                    
                    SetInputFieldInvalid(id, !valid && newValue != string.Empty);
                });
                
                button.clicked += () =>
                {
                    CreateDepItem(id.value, "1.0.0", view.contentContainer);
                    
                    id.value = string.Empty;
                };
            }
            
            void CreateDepItem(string packageString, string versionString, VisualElement content)
            {
                var elem = _depListItemTemplate.Instantiate().Q();
                
                elem.name = packageString;
                
                var remove = elem.Q<Button>("remove");
                var version = elem.Q<TextField>("version");
                
                elem.Q<Label>("package").text = packageString;
                
                version.value = versionString;
                
                version.RegisterValueChangedCallback(evt =>
                {
                    var invalid = !KSemVer.IsValid(evt.newValue);
                        
                    SetInputFieldInvalid(version, invalid);
                });
                
                remove.clicked += () => 
                {
                    content.Remove(elem);
                };
                
                content.Add(elem);
            }
        }
        
        private void Create_Tab_Tabs()
        {
            var tab = _tabs.GetTab("module-elements");
            
            var providerList = tab.Q("provider-list");
            
            var providerAddButton = tab.Q<Button>("provider_add-button");
            
            providerAddButton.clicked += () =>
            {
                var emptyMessage = providerList.Q("empty");
                if (emptyMessage.style.display.value == DisplayStyle.Flex)
                {
                    emptyMessage.SetDisplay(false);
                }
                
                var elem = new VisualElement
                {
                    name = "provider",
                    style =
                    {
                        flexDirection = new StyleEnum<FlexDirection>(FlexDirection.Row),
                        alignItems = new StyleEnum<Align>(Align.Center),
                        paddingTop = 0,
                        paddingBottom = 2,
                    },
                };
                
                var value = new ObjectField(string.Empty)
                {
                    allowSceneObjects = false,
                    objectType = typeof(DebugScriptableObject),
                    style =
                    {
                        flexGrow = 1,
                    },
                };
                elem.Add(value);

                var remove = new Button
                {
                    name = "remove",
                    text = "X",
                    style =
                    {
                        width = 18, 
                        height = 16,
                        paddingBottom = 0, paddingLeft = 0, paddingRight = 0, paddingTop = 0,
                        marginBottom = 0, marginLeft = 0, marginRight = 4, marginTop = 0,
                    },
                };
                elem.Add(remove);
                
                remove.clicked += () => 
                {
                    providerList.contentContainer.Remove(elem);
                    
                    if (providerList.childCount is 0 or 1)
                    {
                        emptyMessage.SetDisplay(true);
                    }

                    ValidateValues();
                };

                value.RegisterValueChangedCallback(evt =>
                {
                    ValidateValues();
                });
                
                providerList.Add(elem);

                ValidateValues();
                
                return;

                void ValidateValues()
                {
                    var allValues = providerList.Query<ObjectField>();
                    var groups = allValues.ToList().GroupBy(field => field.value);
                    
                    allValues.ForEach(field =>
                    {
                        var invalid = groups.Any(g => g.Key == field.value && g.Count() > 1) || !field.value;
                        
                        SetInputFieldInvalid(field, invalid);
                    });
                }
            };
            
            var tabList = tab.Q("tab-list");
            
            var tabAddButton = tab.Q<Button>("tabs_add-button");
            
            tabAddButton.clicked += () =>
            {
                var emptyMessage = tabList.Q("empty");
                if (emptyMessage.style.display.value == DisplayStyle.Flex)
                {
                    emptyMessage.SetDisplay(false);
                }
                
                var elem = _tabDefItemTemplate.Instantiate().Q();
                
                var remove = elem.Q<Button>("remove");
                var tabName = elem.Q<TextField>("name");
                var tabTitle = elem.Q<TextField>("title");

                {
                    var icon = elem.Q("icon");
                    var parent = icon.parent;
                    var iconIndex = parent.IndexOf(icon);
                    parent.Remove(icon);
                    
                    var browse = new FileExplorerElement("Icon", null, "png") { name = "icon", };
                    parent.Insert(iconIndex, browse);
                }
                
                remove.clicked += () =>
                {
                    tabList.contentContainer.Remove(elem);

                    if (tabList.childCount is 0 or 1)
                    {
                        emptyMessage.SetDisplay(true);
                    }

                    AlternateRowsForChildren(tabList);
                };
                
                tabName.RegisterValueChangedCallback(evt =>
                {
                    var newValue = string.Concat(
                        evt.newValue.Where(t => "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789_.".Contains(t)));
                    
                    if (!string.IsNullOrEmpty(newValue))
                    {
                        if (newValue is "_" or ".")
                        {
                            newValue = string.Empty;
                        }
                        else
                        {
                            newValue = newValue.First() switch
                            {
                                '.' => newValue.TrimStart('.'),
                                '_' => newValue.TrimStart('_'),
                                _ => newValue.Last() switch
                                {
                                    '_' => $"{newValue.TrimEnd('_')}_",
                                    '.' => $"{newValue.TrimEnd('.')}.",
                                    _ => newValue
                                }
                            };
                        }
                    }
                    
                    tabName.SetValueWithoutNotify(newValue);

                    var placeholder = string.IsNullOrEmpty(newValue)
                        ? "Tab Title"
                        : ObjectNames.NicifyVariableName(newValue);
                    
#if UNITY_2023_3_OR_NEWER
                    tabTitle.textEdition.placeholder = placeholder;
#else
                    if (string.Equals(tabTitle.value, placeholder) || string.IsNullOrEmpty(tabTitle.value))
                    {
                        tabTitle.SetValueWithoutNotify(placeholder);
                    }
#endif
                    
                    if (evt.previousValue.Equals(newValue)) return;
                    
                    ValidateNameAndTitle();
                });
                tabTitle.RegisterValueChangedCallback(evt => ValidateNameAndTitle());
                
                tabList.Add(elem);
                
                ValidateNameAndTitle();
                
                AlternateRowsForChildren(tabList);
                
                return;
                
                void ValidateNameAndTitle()
                {
                    var validName = string.IsNullOrEmpty(tabName.value) || tabName.value.Length >= 3;
                    var validTitle = validName && string.IsNullOrEmpty(tabTitle.value) || tabTitle.value.Length >= 3;
                    
                    validName = validName && tabList.Query<TextField>().Where(t => tabName.value == t.value).ToList().Count <= 1;
                    
                    SetInputFieldInvalid(tabName, !validName);
                    SetInputFieldInvalid(tabTitle, !validTitle);
                }
            };
        }
        
        #endregion
        
        private void AlternateRowsForChildren(VisualElement elem)
        {
            var index = 0;
            for (var i = 0; i < elem.childCount; i++)
            {
                if (elem[i].style.display.value != DisplayStyle.Flex) 
                    continue;
                
                elem[i].EnableInClassList(KDebuggerCommonStyleConst.ALTERNATED_ROW_BACKGROUND_COLOR, index++ % 2 != 0);
            }
        }
        
        private void Create_CreateModuleButton()
        {
            var saveButton = rootVisualElement.Q<Button>("save-button");
            var saveAsButton = rootVisualElement.Q<ToolbarMenu>("save-as");
            
            var modInfoTab = _tabs.GetTab("module-info");
            
            var package = modInfoTab.Q<TextField>("package");
            var displayName = modInfoTab.Q<TextField>("display-name");
            var define = modInfoTab.Q<TextField>("define");
            
            var ver = modInfoTab.Q("version");
            var verMajor = ver.Q<IntegerField>("major");
            var verMajorInc = ver.Q<Button>("major-inc");
            var verMinor = ver.Q<IntegerField>("minor");
            var verMinorInc = ver.Q<Button>("minor-inc");
            var verPatch = ver.Q<IntegerField>("patch");
            var verPatchInc = ver.Q<Button>("patch-inc");
            var verPreRelease = ver.Q<TextField>("pre-release");
            
            var unityVersion = modInfoTab.Q<TextField>("unity-version");
            
            var description = modInfoTab.Q<TextField>("description");
            
            var authorName = modInfoTab.Q<TextField>("author-name");
            var authorEmail = modInfoTab.Q<TextField>("author-email");
            var authorUrl = modInfoTab.Q<TextField>("author-url");
            
            var moduleElementsTab = _tabs.GetTab("module-elements");
            
            saveAsButton.menu.AppendAction("Create in module folder", action =>
            {
                CreateModule();
                
                AssetDatabase.Refresh();
                
                Close();
            });
            saveAsButton.menu.AppendAction("Create in another folder", action =>
            {
                var mod = CreateModule();
                
                var destDir = EditorUtility.SaveFolderPanel($"Save {mod.Module.Package} in", "", mod.Module.Package);
                
                Directory.Move(mod.Path, destDir);
                
                AssetDatabase.Refresh();
                
                Close();
            });
            
            verMajorInc.clicked += () =>
            {
                ++verMajor.value;
                verMinor.value = 0;
                verPatch.value = 0;
            };
            
            verMinorInc.clicked += () =>
            {
                ++verMinor.value;
                verPatch.value = 0;
            };
            
            verPatchInc.clicked += () =>
            {
                ++verPatch.value;
            };
            
            saveButton.clicked += () =>
            {
                CreateModule();
                
                AssetDatabase.Refresh();
                
                Close();
            };
            
            rootVisualElement.schedule.Execute(() =>
            {
                var enabled =
                    !string.IsNullOrWhiteSpace(package.value) && package.value.Length >= 3 &&
                    !string.IsNullOrWhiteSpace(displayName.value) && displayName.value.Length >= 3 &&
                    !string.IsNullOrWhiteSpace(authorName.value) && authorName.value.Length >= 2 &&
                    (string.IsNullOrEmpty(define.value) || define.value.Length >= 3) &&
                    (verMajor.value > 0 || verMinor.value > 0 || verPatch.value > 0) &&
                    _tabs.TabContentContainer.Q(className: KDebuggerCommonStyleConst.INPUT_FIELD_INVALID_INPUT) == null;
                
                saveButton.SetEnabled(enabled);
                saveAsButton.SetEnabled(enabled);
            }).Every(250);
            
            return;

            (KDebuggerModule Module, string Path) CreateModule()
            {
                var defineValue = string.IsNullOrWhiteSpace(define.value) 
                    ? KDebuggerModule.FormatDefine(package.value, package.value, true)
                    : define.value;
                
                var version = new KSemVer(
                    verMajor.value, verMinor.value, verPatch.value, 
                    string.IsNullOrWhiteSpace(verPreRelease.value) ? null : verPreRelease.value);
                
                var depDict = modInfoTab.Q<ScrollView>("deps").Children().ToDictionary(
                    k => k.Q<Label>("package").text, 
                    v => v.Q<TextField>("version").value);
                
                var optDepDict = modInfoTab.Q<ScrollView>("opt-deps").Children().ToDictionary(
                    k => k.Q<Label>("package").text, 
                    v => v.Q<TextField>("version").value);
                
                var linkDict = modInfoTab.Q<ScrollView>("links").Children().ToDictionary(
                    k => k.Q<TextField>("name").value.ToCamelCase(),
                    v => v.Q<TextField>("url").value);
                
                var author = new KDebuggerModule.AuthorInfo(authorName.value, authorEmail.value, authorUrl.value);
                
                var mod = new KDebuggerModule(
                    package.value, displayName.value, unityVersion.value, version, 
                    defineValue, description.value, depDict, optDepDict, 
                    author, linkDict);
                
                var providers = moduleElementsTab.Q("provider-list").Children()
                    .Where(t => t.name != "empty")
                    .Select(t =>
                    {
                        var provider = t.Q<ObjectField>();

                        return provider.value ? provider.value.GetType() : null;
                    })
                    .ToArray();

                var tabTemplates = moduleElementsTab.Q("tab-list").Children()
                    .Where(t => t.name != "empty")
                    .Select(t =>
                    {
                        var tabName = t.Q<TextField>("name");
                        var tabTitle = t.Q<TextField>("title");
                        var tabIconPath = t.Q<FileExplorerElement>("icon");
                        var tabExamples = t.Q<Toggle>("examples");

                        var tabTemplate = new ModuleTemplateCreator.TabTemplate
                        {
                            Name = tabName.value,
                            Title = string.IsNullOrEmpty(tabTitle.value)
                                ? ObjectNames.NicifyVariableName(tabName.value)
                                : tabTitle.value,
                            IconPath = tabIconPath.value,
                            CreateExamples = tabExamples.value,
                        };

                        return tabTemplate;
                    })
                    .ToArray();
                
                var modPath = ModuleTemplateCreator.Create_Module(mod.Package, new ModuleTemplateCreator.ModuleTemplate
                {
                    Module = mod,
                    Providers = providers,
                }, tabTemplates);
                
                return (mod, modPath);
            }
        }

        [MethodImpl(256)]
        private static void AddLengthValidatorToInputField(TextField field, int minLength)
        {
            field.RegisterValueChangedCallback(evt =>
            {
                ValidateInputField(field, evt.newValue, minLength);
            });
        }
        
        private static void ValidateInputField(VisualElement inputField, string newValue, int minLength)
        {
            inputField.EnableInClassList(
                KDebuggerCommonStyleConst.INPUT_FIELD_INVALID_INPUT, 
                !string.IsNullOrWhiteSpace(newValue) && newValue.Length < minLength);
        }
        
        private static void SetInputFieldInvalid(VisualElement inputField, bool invalid)
        {
            inputField.EnableInClassList(KDebuggerCommonStyleConst.INPUT_FIELD_INVALID_INPUT, invalid);
        }
#endif
    }
}
