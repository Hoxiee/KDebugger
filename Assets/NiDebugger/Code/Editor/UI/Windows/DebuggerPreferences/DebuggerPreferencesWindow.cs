using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using NiDebugger;
using NiDebugger.Editor;
using NiDebugger.Editor.UI;
using NiDebugger.Editor.UI.Editors;
using NiGames.Essentials.Editor;
using static NiGames.Essentials.VisualElementExtensions;

#if NI_DEBUGGER
using System.Linq;
using System.Reflection;
using UnityEditor.UIElements;
#endif

namespace KDebugger.Editor.UI.Windows
{
    public sealed class DebuggerPreferencesWindow : EditorWindow
    {
        [SerializeField] private VisualTreeAsset _visualTree;
        
        [SerializeField] private StyleSheet _commonStyleSheet;

        [SerializeField] private VisualTreeAsset _moduleTemplate;
        
        [SerializeField] private Texture2D _debuggerIcon;
        [SerializeField] private Texture2D _settingsBootIcon;
        [SerializeField] private Texture2D _settingsCurrentIcon;
        [SerializeField] private Texture2D _settingsEditorIcon;
        [SerializeField] private Texture2D _packageManagerIcon;
        [SerializeField] private Texture2D _packageManagerBuiltInModulesIcon;
        [SerializeField] private Texture2D _packageManagerCreateModuleIcon;
        [SerializeField] private Texture2D _docsIcon;
        [SerializeField] private Texture2D _linkIcon;
        [SerializeField] private Texture2D _unityIcon;
        [SerializeField] private Texture2D _websiteIcon;
        [SerializeField] private Texture2D _supportIcon;
        
        [MenuItem(Constants.Menu.ROOT + "Preferences Old")]
        public static void ShowWindow()
        {
            var window = GetWindow<DebuggerPreferencesWindow>();
            
            window.minSize = new Vector2(750, 415);
            window.titleContent = new GUIContent(Constants.DEBUGGER_NAME + " Preferences", EditorGUIUtility.IconContent("Settings").image);
        }

#if NI_DEBUGGER
        private SerializedObject _bootSettingsObj;
        private SerializedObject _editorDataObj;
#endif
        
        private TabView _tabs;
        
        private VisualElement _categoryContainer;
        private VisualElement _contentContainer;

        private void CreateGUI()
        {
            var root = rootVisualElement;

#if NI_DEBUGGER
            _bootSettingsObj = new SerializedObject(NiBootSettings.Instance);
            _editorDataObj = new SerializedObject(NiEditorSettings.Instance);
#endif

            #region Root
            {
#if !NI_DEBUGGER
                Debug.unityLogger.logEnabled = false;
#endif
                _visualTree.CloneTree(root);
#if !NI_DEBUGGER
                Debug.unityLogger.logEnabled = true;
#endif
                
                root.styleSheets.Add(_commonStyleSheet);
            }

            _categoryContainer = root.Q("root-tab-buttons");
            _contentContainer = root.Q("root-tab-content");

            #endregion

            Create_SideBar_Tabs();
            Create_SideBar_Buttons();
            Create_SideBar_Links();
            
            _contentContainer.SetEnabled(!EditorApplication.isPlaying);

            EditorApplication.playModeStateChanged += state =>
            {
                if (state == PlayModeStateChange.EnteredEditMode)
                {
                    _contentContainer.SetEnabled(true);
                }
            };

            Create_Tab_Debugger();

            Create_Tab_Settings_Boot();
            Create_Tab_Settings_Current();
            Create_Tab_Settings_Editor();

            Create_Tab_PackageManager();
            // Create_Tab_PackageManager_BuiltIn();

            if (!EditorGUIUtility.isProSkin)
            {
                Color bgColor = new Color32(203, 203, 203, 255);
                root.Query(className: NiDebuggerCommonStyleConst.COMMON_BACKGROUND_COLOR).ForEach(element =>
                {
                    element.style.backgroundColor = new StyleColor(bgColor);
                });
            }
        }

        #region Create Methods - SideBar
        
        private void Create_SideBar_Tabs()
        {
            _tabs = new TabView(_categoryContainer, _contentContainer, NiEditorSettings.Preferences.SaveSelectedTab
                    ? Constants.DEBUGGER_NAME + ".Preferences.SelectedTab"
                    : null)
                .Init();
            
            foreach (var tab in _tabs.Tabs)
            {
                switch (tab.Key)
                {
                    case "debugger":                SetIconToTab(tab, _debuggerIcon); break;
                    case "settings__boot":          SetIconToTab(tab, _settingsBootIcon); break;
                    case "settings__current":       SetIconToTab(tab, _settingsCurrentIcon); break;
                    case "settings__editor":        SetIconToTab(tab, _settingsEditorIcon); break;
                    case "pm":                      SetIconToTab(tab, _packageManagerIcon); break;
                    case "pm__built-in":            SetIconToTab(tab, _packageManagerBuiltInModulesIcon); break;
                }
            }

            return;
            
            [MethodImpl(256)]
            void SetIconToTab(KeyValuePair<string, TabView.TabPair> tab, Texture2D icon)
            {
                tab.Value.Button.Q("icon").style.backgroundImage = new StyleBackground(icon);
            }
        }

        private void Create_SideBar_Buttons()
        {
            _categoryContainer.Query(className: NiDebuggerCommonStyleConst.TAB_BUTTON).ForEach(btn =>
            {
                var icon = btn.Q("icon");
                
                switch (btn.name)
                {
                    case "pm__create-module":
                    {
                        icon.style.backgroundImage = new StyleBackground(_packageManagerCreateModuleIcon);
                        // btn.RegisterCallback<ClickEvent>(evt => ModuleCreatorWindow.ShowWindow());
                        break;
                    }
                }
            });
        }

        private void Create_SideBar_Links()
        {
            _categoryContainer.Query(className: NiDebuggerCommonStyleConst.TAB_LINK_BUTTON).ForEach(btn =>
            {
                var link = btn.Q<Label>("link");
                var icon = btn.Q("icon");

                if (link == null || string.IsNullOrEmpty(link.text))
                {
                    btn.RemoveFromClassList(NiDebuggerCommonStyleConst.TAB_LINK_BUTTON);
                    
                    return;
                }
                
                icon.style.backgroundImage = new StyleBackground(_linkIcon);

                btn.tooltip = link.text;
                
                btn.RegisterCallback<ClickEvent>(_ => Application.OpenURL(link.text));
                btn.RegisterCallback<ContextClickEvent>(_ => GUIUtility.systemCopyBuffer = link.text);
            });
            
            _categoryContainer.Q("docs").Q("icon").style.backgroundImage = new StyleBackground(_docsIcon);
            
            _categoryContainer.Q("links").Q("icon").style.backgroundImage = new StyleBackground(_linkIcon);
            
            _categoryContainer.Q("links__website").Q("icon").style.backgroundImage = new StyleBackground(_websiteIcon);
            _categoryContainer.Q("links__support").Q("icon").style.backgroundImage = new StyleBackground(_supportIcon);
            _categoryContainer.Q("links__asset-store").Q("icon").style.backgroundImage = new StyleBackground(_unityIcon);
        }

        #endregion
        
        #region Create Methods - Content
        
        private void Create_Tab_Debugger()
        {
            var tab = _tabs.GetTab("kdebugger");
            
#if NI_DEBUGGER
            tab.Content.Bind(_bootSettingsObj);
#else
            tab.Button.Q<Label>("label").text = Constants.DEBUGGER_NAME + " [Disabled]";
#endif
            
            Group_DebuggerLoading();
            Group_DebuggerDashboard();
            
            Group_DebuggerDisableButton();
            
            return;

            [MethodImpl(256)]
            void Group_DebuggerLoading()
            {
                var group = tab.Q("group__loading");
                var groupAuth = tab.Q("group__auth");
                
#if NI_DEBUGGER
                var buttons = new List<Button>(group.Query("buttons").Children<Button>().ToList());
                
                var disabledButton = buttons.First(t => t.name == "disabled");
                var manualButton = buttons.First(t => t.name == "manual");
                var autoButton = buttons.First(t => t.name == "auto");
                
                var enableAuthButton = group.Q<Button>("enable-auth");
                
                disabledButton.clicked += () =>
                {
                    ClickButton(disabledButton);
                    NiBootSettings.InitMode = NiBootSettings.InitializationMode.Disabled;
                };
                manualButton.clicked += () =>
                {
                    ClickButton(manualButton);
                    NiBootSettings.InitMode = NiBootSettings.InitializationMode.Manual;
                };
                autoButton.clicked += () =>
                {
                    ClickButton(autoButton);
                    NiBootSettings.InitMode = NiBootSettings.InitializationMode.Automatic;
                };

                enableAuthButton.clicked += () =>
                {
                    NiBootSettings.EnableAuth = !NiBootSettings.EnableAuth;
                    
                    enableAuthButton.EnableInClassList(NiDebuggerCommonStyleConst.BUTTON_CLICKED, NiBootSettings.EnableAuth);
                    groupAuth.SetDisplay(NiBootSettings.EnableAuth);
                };

                switch (NiBootSettings.InitMode)
                {
                    case NiBootSettings.InitializationMode.Manual:
                        ClickButton(manualButton);
                        break;
                    case NiBootSettings.InitializationMode.Automatic:
                        ClickButton(autoButton);
                        break;
                    case NiBootSettings.InitializationMode.Disabled:
                    default:
                        ClickButton(disabledButton);
                        break;
                }
                
                enableAuthButton.EnableInClassList(NiDebuggerCommonStyleConst.BUTTON_CLICKED, NiBootSettings.EnableAuth);
                groupAuth.SetDisplay(NiBootSettings.EnableAuth);
                
                return;
                
                void ClickButton(Button clicked)
                {
                    if (clicked.ClassListContains(NiDebuggerCommonStyleConst.BUTTON_CLICKED)) return;

                    foreach (var btn in buttons)
                    {
                        var isThisButton = btn == clicked;

                        btn.SetEnabled(!isThisButton);
                        btn.EnableInClassList(NiDebuggerCommonStyleConst.BUTTON_CLICKED, isThisButton);

                        btn.style.opacity = 1;
                    }
                }
#else
                group.parent.Remove(group);
                groupAuth.parent.Remove(groupAuth);
#endif
            }
            
            [MethodImpl(256)]
            void Group_DebuggerDashboard()
            {
                // Enable Resource Disabling
                {
                    var button = tab.Q<Button>("enable-resource-disabling");

#if NI_DEBUGGER
                    var switchResourcesWhenDisableField = typeof(NiEditorSettings)
                        .GetField("_switchWhenDisable", BindingFlags.Instance | BindingFlags.NonPublic);

                    button.clicked += () =>
                    {
                        switchResourcesWhenDisableField?.SetValue(
                            NiEditorSettings.Instance, !NiEditorSettings.Resources.SwitchWhenDisable);
                        
                        SetButtonText();
                    };
#else
                    button.SetEnabled(false);
#endif
                    
                    SetButtonText();
                    
                    [MethodImpl(256)]
                    void SetButtonText()
                    {
                        button.text = NiEditorSettings.Resources.SwitchWhenDisable
                            ? "Disable Resource disabling"
                            : "Enable Resource disabling";
                        button.tooltip = NiEditorSettings.Resources.SwitchWhenDisable
                            ? "Disables Debugger resource management when disabling."
                            : "Enables Debugger resource management when disabling.";
                    }
                }

#if !NI_DEBUGGER
                tab.Q("group__dashboard").RemoveAt(0);
#endif
            }
            
            [MethodImpl(256)]
            void Group_DebuggerDisableButton()
            {
                var disableDebuggerButton = tab.Q<Button>("disable-debugger");
                
                disableDebuggerButton.clicked += () => EditorApplication.delayCall += () =>
                {
                    rootVisualElement.SetEnabled(false);
                    
                    NiDebugEditor.SetEnable(!NiDebugEditor.ENABLED);
                };
                
                SetupDisableButton();
                
                return;
                
                [MethodImpl(256)]
                void SetupDisableButton()
                {
#if NI_DEBUGGER
                    disableDebuggerButton.text = "Disable " + Constants.DEBUGGER_NAME;
                    disableDebuggerButton.tooltip =
                        $"If disabled, the following will be affected:\n- Scripts" +
                        $"{(NiEditorSettings.Resources.SwitchWhenDisable ? "\n- Assets\\Resources" : "")}";
#else
                    disableDebuggerButton.text = "Enable " + Constants.DEBUGGER_NAME;
                    disableDebuggerButton.tooltip = $"Enabling all disabled resources.";
#endif
                }
            }
        }
        
        private void Create_Tab_Settings_Boot()
        {
            var tab = _tabs.GetTab("settings__boot");
            var currentSettingsTab = _tabs.GetTab("settings__current");
            
#if NI_DEBUGGER
            tab.Content.Bind(_bootSettingsObj);
            
            Group_SettingsProfile();
            Group_Implementations();
            
            return;
            
            [MethodImpl(256)]
            void Group_SettingsProfile()
            {
                var group = tab.Q("group__profile");
                
                var settings = group.Q("settings");
                var settingsField = settings.Q<ObjectField>("field");
                
                ShowRequiredMessageBox();
                ConfigureSettingProfiles();
                
                ConfigureCurrentSettingProfileTab(NiSettings.Current);

                currentSettingsTab.OnSelect += () =>
                {
                    if (currentSettingsTab.Content.childCount <= 1)
                    {
                        ConfigureCurrentSettingProfileTab(NiSettings.Current);
                    }
                };
                
                return;
                
                [MethodImpl(256)]
                void ShowRequiredMessageBox()
                {
                    var settingsRequired = settings.Q("mbox-required");
                
                    settingsField.RegisterValueChangedCallback(evt =>
                    {
                        settingsRequired.SetDisplay(!evt.newValue);
                    });
                    
                    settingsRequired.SetDisplay(!settingsField.value);
                }
                
                [MethodImpl(256)]
                void ConfigureSettingProfiles()
                {
                    var platformsContainer = group.Q("platforms");
                    
                    foreach (var platform in platformsContainer.Children().Append(settings))
                    {
                        var field = platform.Q<ObjectField>("field");
                        var edit = platform.Q<Button>("edit");
                        
                        field.RegisterValueChangedCallback(evt =>
                        {
                            edit.SetDisplay(evt.newValue != null);
                        });
                        
                        edit.RegisterCallback<ClickEvent>(evt =>
                        {
                            ConfigureCurrentSettingProfileTab(field.value as NiSettings);
                            
                            _tabs.SelectTab(currentSettingsTab.Name);
                        });
                        edit.RegisterCallback<ContextClickEvent>(evt =>
                        {
                            NiSettingsEditor.ShowWindow(field.value as NiSettings);
                        });
                        
                        edit.SetDisplay(field.value != null);
                    }
                }
                
                [MethodImpl(256)]
                void ConfigureCurrentSettingProfileTab(NiSettings profile)
                {
                    var gui = NiSettingsEditor.CreateGUI(profile);
                    
                    currentSettingsTab.Content.Clear();
                    currentSettingsTab.Content.Add(gui);

                    currentSettingsTab.Button.tooltip = $"Editing: {profile.name}";
                }
            }

            [MethodImpl(256)]
            void Group_Implementations()
            {
                var group = tab.Q("group__impl").Q("content");
                
                var eventBusImpl = new PropertyField();
                eventBusImpl.BindProperty(_bootSettingsObj.FindProperty("_eventBus"));
                
                group.Add(eventBusImpl);
            }
#else
            tab.Button.SetEnabled(false);
            tab.Content.Clear();
#endif
        }
        
        private void Create_Tab_Settings_Current()
        {
            var tab = _tabs.GetTab("settings__current");
            
#if !NI_DEBUGGER
            tab.Button.SetEnabled(false);
            tab.Content.Clear();
#endif
        }
        
        private void Create_Tab_Settings_Editor()
        {
            var tab = _tabs.GetTab("settings__editor");

#if NI_DEBUGGER
            var categoryTabs = new TabView(
                buttonsContainer: tab.Q("tab-buttons"),
                contentContainer: tab.Q("tab-content")).Init();
            
            tab.Content.Bind(_editorDataObj);
            
            Category_Main();
            Category_References();
            
            return;

            [MethodImpl(256)]
            void Category_Main()
            {
                var subCategory = categoryTabs.GetTab("main");
                
                var list = subCategory.Q<ListView>("directories-to-disable");
                
                var scrollView = list.Q<ScrollView>();
                
                scrollView.style.backgroundColor = new StyleColor(StyleKeyword.None);
            }
            
            [MethodImpl(256)]
            void Category_References()
            {
                var subCategory = categoryTabs.GetTab("references");
                
                foreach (var child in _editorDataObj.FindProperty("_refs").GetChildProperties())
                {
                    var childProp = new PropertyField();
                    childProp.Bind(_editorDataObj);
                    childProp.BindProperty(child);
                    
                    subCategory.Content.Add(childProp);
                }
            }
#else
            tab.Button.SetEnabled(false);
            tab.Content.Clear();
#endif
        }

        private void Create_Tab_PackageManager()
        {
            var tab = _tabs.GetTab("pm");
            
#if NI_DEBUGGER
            
#else
            tab.Button.SetEnabled(false);
            tab.Content.Clear();
#endif
        }
        
//         private void Create_Tab_PackageManager_BuiltIn()
//         {
//             var tab = _tabs.GetTab("pm__built-in");
//             
// #if NI_DEBUGGER
//             var moduleList = tab.Q<ScrollView>("module-list");
//             
//             if (_tabs.SelectedTab == tab.Name)
//             {
//                 RefreshModuleList();
//             }
//             else
//             {
//                 tab.OnSelect += RefreshOnce;
//             }
//             
//             tab.Button.RegisterCallback<ContextClickEvent>(evt =>
//             {
//                 if (tab.Content.enabledSelf)
//                 {
//                     RefreshModuleList(true);
//                 }
//             });
//             
//             return;
//             
//             void RefreshOnce()
//             {
//                 RefreshModuleList();
//                 
//                 tab.OnSelect -= RefreshOnce;
//             }
//
//             void RefreshModuleList(bool forceUpdateCache = false)
//             {
//                 moduleList.Clear();
//
//                 var modules = KPackageManager.GetCachedModules(forceUpdateCache);
//
//                 foreach (var mod in modules)
//                 {
//                     var element = _moduleTemplate.Instantiate().contentContainer;
//
//                     BindModuleItem(element, mod.Value.Module);
//
//                     if (mod.Key == "kdebugger.essentials")
//                     {
//                         moduleList.Insert(0, element);
//                     }
//                     else
//                     {
//                         moduleList.Add(element);
//                     }
//                 }
//             }
//
//             void BindModuleItem(VisualElement moduleItem, KDebuggerModule module)
//             {
//                 var header = moduleItem.Q<Button>("header");
//                 {
//                     var modName = header.Q<Label>("mod-name");
//                     var modVersion = header.Q<Label>("mod-version");
//                     
//                     var modRemoveButton = header.Q<Button>("mod-remove");
//                     var modImportButton = header.Q<Button>("mod-import");
//                     
//                     modName.text = module.DisplayName;
//                     modVersion.text = module.RawVersion;
//                     
//                     modRemoveButton.clicked += () =>
//                     {
//                         tab.Content.SetEnabled(false);
//                         KPackageManager.Remove(module.Package);
//                     };
//                     modImportButton.clicked += () =>
//                     {
//                         tab.Content.SetEnabled(false);
//                         KPackageManager.Import(module.Package);
//                     };
//                     
//                     modRemoveButton.SetDisplay(
//                         module.IsCompatibleWithCurrentUnityVersion && KPackageManager.Installed.ContainsKey(module.Package));
//                     
//                     modImportButton.SetDisplay(
//                         module.IsCompatibleWithCurrentUnityVersion && !KPackageManager.Installed.ContainsKey(module.Package));
//                 }
//                 
//                 var content = moduleItem.Q("content");
//                 {
//                     var modAuthor = content.Q<Label>("mod-author");
//                     var modPackage = content.Q<Label>("mod-package");
//                     var modDefine = content.Q<Label>("mod-define");
//                     var modDescription = content.Q<Label>("mod-description");
//                     
//                     if (!string.IsNullOrEmpty(module.Author.Url))
//                     {
//                         modAuthor.AddToClassList(NiDebuggerCommonStyleConst.LINK);
//                         modAuthor.AddToClassList(NiDebuggerCommonStyleConst.LINK_CURSOR);
//                         
//                         modAuthor.RegisterCallback<ClickEvent>(evt => Application.OpenURL(module.Author.Url));
//                     }
//                     
//                     modAuthor.text = module.Author.Name;
//                     modAuthor.tooltip = module.Author.Url ?? string.Empty;
//                     
//                     modPackage.text = module.Package;
//                     
//                     modDefine.text = module.RawDefine;
//                     modDefine.tooltip = $"Click to copy define `{module.Define}`";
//                     modDefine.RegisterCallback<ClickEvent>(evt => GUIUtility.systemCopyBuffer = module.Define);
//                     
//                     {
//                         var linkRegex = new Regex(RegexPatternHelper.Patterns.URL, RegexOptions.Multiline);
//                         // var mdLinkRegex = new Regex(RegexUtility.Patterns.MARKDOWN_LINK, RegexOptions.Multiline);
//                         
//                         modDescription.text = linkRegex
//                             .Replace(module.Description, m => $"<a href={m.Value}>{m.Value}</a>");
//                         
//                         // modDescription.text = mdLinkRegex
//                         //     .Replace(module.Description, m => $"<a href={m.Groups["text"].Value}>{m.Groups["url"].Value}</a>");
//                     }
//                     
//                     var links = content.Q("links");
//                     
//                     var linkCounter = 0;
//                     foreach (var linkDef in module.Links)
//                     {
//                         if (linkCounter++ > 0)
//                         {
//                             links.Add(new Label(" | ")
//                             {
//                                 style =
//                                 {
//                                     paddingRight = 6,
//                                     paddingLeft = 6,
//                                 }
//                             });
//                         }
//
//                         var link = new Label(linkDef.Key.ToPascalCase())
//                         {
//                             style =
//                             {
//                                 paddingLeft = 0,
//                                 paddingRight = 0,
//                                 paddingTop = 0,
//                                 paddingBottom = 0,
//                             },
//                             tooltip = linkDef.Value ?? string.Empty,
//                         };
//
//                         link.AddToClassList(NiDebuggerCommonStyleConst.LINK);
//                         link.AddToClassList(NiDebuggerCommonStyleConst.LINK_CURSOR);
//
//                         link.RegisterCallback<ClickEvent>(evt => Application.OpenURL(linkDef.Value));
//
//                         links.Add(link);
//                     }
//                     
//                     links.SetDisplay(linkCounter > 0);
//                 }
//                 
//                 header.style.borderBottomLeftRadius = 6;
//                 header.style.borderBottomRightRadius = 6;
//                 content.SetDisplay(false);
//                 
//                 header.clicked += () =>
//                 {
//                     var isShowContent = content.style.display.value == DisplayStyle.None;
//
//                     header.style.borderBottomLeftRadius = isShowContent ? 0 : 6;
//                     header.style.borderBottomRightRadius = isShowContent ? 0 : 6;
//                     content.SetDisplay(isShowContent);
//                 };
//             }
// #else
//             tab.Button.SetEnabled(false);
//             tab.Content.Clear();
// #endif
//         }

        #endregion
    }
}
