using KDebugger.Editor.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using KDebugger.Editor.UI.Windows.ModuleCreator;

#if KDEBUGGER
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using KDebugger.Core;
using KDebugger.Editor.Helpers;
using KDebugger.Editor.Helpers.Extensions;
using KDebugger.Editor.Helpers.Utilities;
using KDebugger.Editor.PackageManager;
using KDebugger.Editor.UI.Editors.Settings;
using KDebugger.Services.Settings;
using UnityEditor.UIElements;
#endif

namespace KDebugger.Editor.UI.Windows
{
    public sealed class DebuggerPreferencesWindow : EditorWindow
    {
        [SerializeField] private VisualTreeAsset _visualTree;
        
        [SerializeField] private StyleSheet _commonStyleSheet;

        [SerializeField] private VisualTreeAsset _moduleTemplate;
        
        [SerializeField] private Texture2D _kdebuggerIcon;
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
        
        [MenuItem("KDebugger/Preferences %&K")]
        public static void ShowWindow()
        {
            var window = GetWindow<DebuggerPreferencesWindow>();
            
            window.minSize = new Vector2(750, 415);
            window.titleContent = new GUIContent("KDebugger Preferences", EditorGUIUtility.IconContent("Settings").image);
        }

#if KDEBUGGER
        private SerializedObject _bootSettingsObj;
        private SerializedObject _editorDataObj;
#endif
        
        private TabView _tabs;
        
        private VisualElement _categoryContainer;
        private VisualElement _contentContainer;

        private void CreateGUI()
        {
            var root = rootVisualElement;

#if KDEBUGGER
            _bootSettingsObj = new SerializedObject(KBootSettings.Instance);
            _editorDataObj = new SerializedObject(KDebugEditorData.Instance);
#endif

            #region Root
            {
#if !KDEBUGGER
                Debug.unityLogger.logEnabled = false;
#endif
                _visualTree.CloneTree(root);
#if !KDEBUGGER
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

            Create_Tab_KDebugger();

            Create_Tab_Settings_Boot();
            Create_Tab_Settings_Current();
            Create_Tab_Settings_Editor();

            Create_Tab_PackageManager();
            Create_Tab_PackageManager_BuiltIn();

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
            _tabs = new TabView(_categoryContainer, _contentContainer, KDebugEditorData.SaveSelectedTab
                    ? "KDebugger.Preferences.SelectedTab"
                    : null)
                .Init();
            
            foreach (var tab in _tabs.Tabs)
            {
                switch (tab.Key)
                {
                    case "kdebugger":               SetIconToTab(tab, _kdebuggerIcon); break;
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
            _categoryContainer.Query(className: KDebuggerCommonStyleConst.TAB_BUTTON).ForEach(btn =>
            {
                var icon = btn.Q("icon");
                
                switch (btn.name)
                {
                    case "pm__create-module":
                    {
                        icon.style.backgroundImage = new StyleBackground(_packageManagerCreateModuleIcon);
                        btn.RegisterCallback<ClickEvent>(evt => ModuleCreatorWindow.ShowWindow());
                        break;
                    }
                }
            });
        }

        private void Create_SideBar_Links()
        {
            _categoryContainer.Query(className: KDebuggerCommonStyleConst.TAB_LINK_BUTTON).ForEach(btn =>
            {
                var link = btn.Q<Label>("link");
                var icon = btn.Q("icon");

                if (link == null || string.IsNullOrEmpty(link.text))
                {
                    btn.RemoveFromClassList(KDebuggerCommonStyleConst.TAB_LINK_BUTTON);
                    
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
        
        private void Create_Tab_KDebugger()
        {
            var tab = _tabs.GetTab("kdebugger");
            
#if KDEBUGGER
            tab.Content.Bind(_bootSettingsObj);
#else
            tab.Button.Q<Label>("label").text = "KDebugger [Disabled]";
#endif
            
            Group_KDebuggerLoading();
            Group_KDebuggerDashboard();
            
            Group_KDebuggerDisableButton();
            
            return;

            [MethodImpl(256)]
            void Group_KDebuggerLoading()
            {
                var group = tab.Q("group__loading");
                var groupAuth = tab.Q("group__auth");
                
#if KDEBUGGER
                var buttons = new List<Button>(group.Query("buttons").Children<Button>().ToList());
                
                var disabledButton = buttons.First(t => t.name == "disabled");
                var manualButton = buttons.First(t => t.name == "manual");
                var autoButton = buttons.First(t => t.name == "auto");
                
                var enableAuthButton = group.Q<Button>("enable-auth");
                
                disabledButton.clicked += () =>
                {
                    ClickButton(disabledButton);
                    KBootSettings.InitMode = KBootSettings.InitializationMode.Disabled;
                };
                manualButton.clicked += () =>
                {
                    ClickButton(manualButton);
                    KBootSettings.InitMode = KBootSettings.InitializationMode.Manual;
                };
                autoButton.clicked += () =>
                {
                    ClickButton(autoButton);
                    KBootSettings.InitMode = KBootSettings.InitializationMode.Automatic;
                };

                enableAuthButton.clicked += () =>
                {
                    KBootSettings.EnableAuth = !KBootSettings.EnableAuth;
                    
                    enableAuthButton.EnableInClassList(KDebuggerCommonStyleConst.BUTTON_CLICKED, KBootSettings.EnableAuth);
                    groupAuth.SetDisplay(KBootSettings.EnableAuth);
                };

                switch (KBootSettings.InitMode)
                {
                    case KBootSettings.InitializationMode.Manual:
                        ClickButton(manualButton);
                        break;
                    case KBootSettings.InitializationMode.Automatic:
                        ClickButton(autoButton);
                        break;
                    case KBootSettings.InitializationMode.Disabled:
                    default:
                        ClickButton(disabledButton);
                        break;
                }
                
                enableAuthButton.EnableInClassList(KDebuggerCommonStyleConst.BUTTON_CLICKED, KBootSettings.EnableAuth);
                groupAuth.SetDisplay(KBootSettings.EnableAuth);
                
                return;
                
                void ClickButton(Button clicked)
                {
                    if (clicked.ClassListContains(KDebuggerCommonStyleConst.BUTTON_CLICKED)) return;

                    foreach (var btn in buttons)
                    {
                        var isThisButton = btn == clicked;

                        btn.SetEnabled(!isThisButton);
                        btn.EnableInClassList(KDebuggerCommonStyleConst.BUTTON_CLICKED, isThisButton);

                        btn.style.opacity = 1;
                    }
                }
#else
                group.parent.Remove(group);
                groupAuth.parent.Remove(groupAuth);
#endif
            }
            
            [MethodImpl(256)]
            void Group_KDebuggerDashboard()
            {
                // Enable Plugins Button
                {
                    var button = tab.Q<Button>("enable-plugins");

#if KDEBUGGER
                    button.clicked += () =>
                    {
#if KDEBUGGER_PLUGINS_ENABLED
                        KDebugEditor.Compiler.RemoveDefine(KDebugEditor.Compiler.COMPILER_PLUGINS_ENABLED_DEFINE);
#else
                        KDebugEditor.Compiler.AddDefine(KDebugEditor.Compiler.COMPILER_PLUGINS_ENABLED_DEFINE);
#endif
                        
                        SetButtonText();
                    };
#else
                    button.SetEnabled(false);
#endif
                    
                    SetButtonText();

                    [MethodImpl(256)]
                    void SetButtonText()
                    {
                        button.text =
#if KDEBUGGER_PLUGINS_ENABLED
                            $"Remove `{KDebugEditor.Compiler.COMPILER_PLUGINS_ENABLED_DEFINE}` compilation directive";
#else
                            $"Add `{KDebugEditor.Compiler.COMPILER_PLUGINS_ENABLED_DEFINE}` compilation directive";
#endif
                    }
                }
                
                // Enable Resource Disabling
                {
                    var button = tab.Q<Button>("enable-resource-disabling");

#if KDEBUGGER
                    var switchResourcesWhenDisableField = typeof(KDebugEditorData)
                        .GetField("_switchResourcesWhenDisable", BindingFlags.Instance | BindingFlags.NonPublic);

                    button.clicked += () =>
                    {
                        switchResourcesWhenDisableField?.SetValue(
                            KDebugEditorData.Instance, !KDebugEditorData.SwitchResourcesWhenDisable);
                        
                        SetButtonText();
                    };
#else
                    button.SetEnabled(false);
#endif
                    
                    SetButtonText();
                    
                    [MethodImpl(256)]
                    void SetButtonText()
                    {
                        button.text = KDebugEditorData.SwitchResourcesWhenDisable
                            ? "Disable Resource disabling"
                            : "Enable Resource disabling";
                        button.tooltip = KDebugEditorData.SwitchResourcesWhenDisable
                            ? "Disables KDebugger resource management when disabling."
                            : "Enables KDebugger resource management when disabling.";
                    }
                }

#if !KDEBUGGER
                tab.Q("group__dashboard").RemoveAt(0);
#endif
            }
            
            [MethodImpl(256)]
            void Group_KDebuggerDisableButton()
            {
                var disableDebuggerButton = tab.Q<Button>("disable-kdebugger");
                
                disableDebuggerButton.clicked += () => EditorApplication.delayCall += () =>
                {
                    rootVisualElement.SetEnabled(false);
                    
                    KDebugEditor.SetEnable(!KDebugEditor.ENABLED);
                };
                
                SetupDisableButton();
                
                return;
                
                [MethodImpl(256)]
                void SetupDisableButton()
                {
#if KDEBUGGER
                    disableDebuggerButton.text = "Disable KDebugger";
                    disableDebuggerButton.tooltip = 
                        $"If disabled, the following will be affected:\n- Scripts" + 
                        $"{(KDebugEditorData.SwitchResourcesWhenDisable ? "\n- Assets\\Resources" : "")}" + 
#if KDEBUGGER_PLUGINS_ENABLED
                        "\n- Plugins";
#else
                        "";
#endif
#else
                    disableDebuggerButton.text = "Enable KDebugger";
                    disableDebuggerButton.tooltip = $"Enabling all disabled resources.";
#endif
                }
            }
        }
        
        private void Create_Tab_Settings_Boot()
        {
            var tab = _tabs.GetTab("settings__boot");
            var currentSettingsTab = _tabs.GetTab("settings__current");
            
#if KDEBUGGER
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
                
                ConfigureCurrentSettingProfileTab(KBootSettings.CurrentSettings);

                currentSettingsTab.OnSelect += () =>
                {
                    if (currentSettingsTab.Content.childCount <= 1)
                    {
                        ConfigureCurrentSettingProfileTab(KBootSettings.CurrentSettings);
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
                            ConfigureCurrentSettingProfileTab(field.value as KSettings);
                            
                            _tabs.SelectTab(currentSettingsTab.Name);
                        });
                        edit.RegisterCallback<ContextClickEvent>(evt =>
                        {
                            KSettingsEditor.ShowWindow(field.value as KSettings);
                        });
                        
                        edit.SetDisplay(field.value != null);
                    }
                }
                
                [MethodImpl(256)]
                void ConfigureCurrentSettingProfileTab(KSettings profile)
                {
                    var gui = KSettingsEditor.CreateGUI(profile);
                    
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
            
#if !KDEBUGGER
            tab.Button.SetEnabled(false);
            tab.Content.Clear();
#endif
        }
        
        private void Create_Tab_Settings_Editor()
        {
            var tab = _tabs.GetTab("settings__editor");

#if KDEBUGGER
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
                
                foreach (var child in _editorDataObj.FindProperty("_refs").Children())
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
            
#if KDEBUGGER
            
#else
            tab.Button.SetEnabled(false);
            tab.Content.Clear();
#endif
        }
        
        private void Create_Tab_PackageManager_BuiltIn()
        {
            var tab = _tabs.GetTab("pm__built-in");
            
#if KDEBUGGER
            var moduleList = tab.Q<ScrollView>("module-list");
            
            if (_tabs.SelectedTab == tab.Name)
            {
                RefreshModuleList();
            }
            else
            {
                tab.OnSelect += RefreshOnce;
            }
            
            tab.Button.RegisterCallback<ContextClickEvent>(evt =>
            {
                if (tab.Content.enabledSelf)
                {
                    RefreshModuleList(true);
                }
            });
            
            return;
            
            void RefreshOnce()
            {
                RefreshModuleList();
                
                tab.OnSelect -= RefreshOnce;
            }

            void RefreshModuleList(bool forceUpdateCache = false)
            {
                moduleList.Clear();

                var modules = KPackageManager.GetCachedModules(forceUpdateCache);

                foreach (var mod in modules)
                {
                    var element = _moduleTemplate.Instantiate().contentContainer;

                    BindModuleItem(element, mod.Value.Module);

                    if (mod.Key == "kdebugger.essentials")
                    {
                        moduleList.Insert(0, element);
                    }
                    else
                    {
                        moduleList.Add(element);
                    }
                }
            }

            void BindModuleItem(VisualElement moduleItem, KDebuggerModule module)
            {
                var header = moduleItem.Q<Button>("header");
                {
                    var modName = header.Q<Label>("mod-name");
                    var modVersion = header.Q<Label>("mod-version");
                    
                    var modRemoveButton = header.Q<Button>("mod-remove");
                    var modImportButton = header.Q<Button>("mod-import");
                    
                    modName.text = module.DisplayName;
                    modVersion.text = module.RawVersion;
                    
                    modRemoveButton.clicked += () =>
                    {
                        tab.Content.SetEnabled(false);
                        KPackageManager.Remove(module.Package);
                    };
                    modImportButton.clicked += () =>
                    {
                        tab.Content.SetEnabled(false);
                        KPackageManager.Import(module.Package);
                    };
                    
                    modRemoveButton.SetDisplay(
                        module.IsCompatibleWithCurrentUnityVersion && KPackageManager.Installed.ContainsKey(module.Package));
                    
                    modImportButton.SetDisplay(
                        module.IsCompatibleWithCurrentUnityVersion && !KPackageManager.Installed.ContainsKey(module.Package));
                }
                
                var content = moduleItem.Q("content");
                {
                    var modAuthor = content.Q<Label>("mod-author");
                    var modPackage = content.Q<Label>("mod-package");
                    var modDefine = content.Q<Label>("mod-define");
                    var modDescription = content.Q<Label>("mod-description");
                    
                    if (!string.IsNullOrEmpty(module.Author.Url))
                    {
                        modAuthor.AddToClassList(KDebuggerCommonStyleConst.LINK);
                        modAuthor.AddToClassList(KDebuggerCommonStyleConst.LINK_CURSOR);
                        
                        modAuthor.RegisterCallback<ClickEvent>(evt => Application.OpenURL(module.Author.Url));
                    }
                    
                    modAuthor.text = module.Author.Name;
                    modAuthor.tooltip = module.Author.Url ?? string.Empty;
                    
                    modPackage.text = module.Package;
                    
                    modDefine.text = module.RawDefine;
                    modDefine.tooltip = $"Click to copy define `{module.Define}`";
                    modDefine.RegisterCallback<ClickEvent>(evt => GUIUtility.systemCopyBuffer = module.Define);
                    
                    {
                        var linkRegex = new Regex(RegexUtility.Patterns.URL, RegexOptions.Multiline);
                        // var mdLinkRegex = new Regex(RegexUtility.Patterns.MARKDOWN_LINK, RegexOptions.Multiline);
                        
                        modDescription.text = linkRegex
                            .Replace(module.Description, m => $"<a href={m.Value}>{m.Value}</a>");
                        
                        // modDescription.text = mdLinkRegex
                        //     .Replace(module.Description, m => $"<a href={m.Groups["text"].Value}>{m.Groups["url"].Value}</a>");
                    }
                    
                    var links = content.Q("links");
                    
                    var linkCounter = 0;
                    foreach (var linkDef in module.Links)
                    {
                        if (linkCounter++ > 0)
                        {
                            links.Add(new Label(" | ")
                            {
                                style =
                                {
                                    paddingRight = 6,
                                    paddingLeft = 6,
                                }
                            });
                        }

                        var link = new Label(linkDef.Key.ToPascalCase())
                        {
                            style =
                            {
                                paddingLeft = 0,
                                paddingRight = 0,
                                paddingTop = 0,
                                paddingBottom = 0,
                            },
                            tooltip = linkDef.Value ?? string.Empty,
                        };

                        link.AddToClassList(KDebuggerCommonStyleConst.LINK);
                        link.AddToClassList(KDebuggerCommonStyleConst.LINK_CURSOR);

                        link.RegisterCallback<ClickEvent>(evt => Application.OpenURL(linkDef.Value));

                        links.Add(link);
                    }
                    
                    links.SetDisplay(linkCounter > 0);
                }
                
                header.style.borderBottomLeftRadius = 6;
                header.style.borderBottomRightRadius = 6;
                content.SetDisplay(false);
                
                header.clicked += () =>
                {
                    var isShowContent = content.style.display.value == DisplayStyle.None;

                    header.style.borderBottomLeftRadius = isShowContent ? 0 : 6;
                    header.style.borderBottomRightRadius = isShowContent ? 0 : 6;
                    content.SetDisplay(isShowContent);
                };
            }
#else
            tab.Button.SetEnabled(false);
            tab.Content.Clear();
#endif
        }

        #endregion
    }
}
