using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

#if UNITY_2021_2_OR_NEWER
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using KDebugger.Editor.Helpers.Extensions;
using KDebugger.Services.Settings;
using UnityEditor.UIElements;
using TabView = KDebugger.UI.Editor.Elements.TabView;
using System.Runtime.CompilerServices;
using KDebugger.Editor.UI.Editors;
#endif

namespace KDebugger.Editor.UI.Windows.DebuggerPreferences
{
    public sealed class DebuggerPreferencesWindow : EditorWindow
    {
        [SerializeField] private VisualTreeAsset _visualTree;
        
        [SerializeField] private StyleSheet _commonStyleSheet;
        [SerializeField] private StyleSheet _styleSheet;
        
        [SerializeField] private Texture2D _kdebuggerIcon;
        [SerializeField] private Texture2D _settingsBootIcon;
        [SerializeField] private Texture2D _settingsCurrentIcon;
        [SerializeField] private Texture2D _settingsEditorIcon;
        [SerializeField] private Texture2D _packageManagerIcon;
        [SerializeField] private Texture2D _packageManagerBuiltInModulesIcon;
        [SerializeField] private Texture2D _docsIcon;
        [SerializeField] private Texture2D _linkIcon;
        
#if UNITY_2021_2_OR_NEWER
        
        [MenuItem("KDebugger/Preferences")]
        public static void ShowWindow()
        {
            var window = GetWindow<DebuggerPreferencesWindow>();
            
            window.minSize = new Vector2(750, 415);
            window.titleContent = new GUIContent("KDebugger Preferences", EditorGUIUtility.IconContent("Settings").image);
        }
        
        private SerializedObject _bootSettingsObj;
        private SerializedObject _editorDataObj;
        
        private TabView _tabs;
        
        private VisualElement _categoryContainer;
        private VisualElement _contentContainer;
        
        private void CreateGUI()
        {
            var root = rootVisualElement;
            
            _bootSettingsObj = new SerializedObject(KBootSettings.Instance);
            _editorDataObj = new SerializedObject(KDebugEditorData.Instance);
            
            #region Root
            {
                _visualTree.CloneTree(root);
                
                root.styleSheets.Add(_commonStyleSheet);
                root.styleSheets.Add(_styleSheet);
            }
            
            _categoryContainer = root.Q("root-tab-buttons");
            _contentContainer = root.Q("root-tab-content");
            
            #endregion
            
            // SideBar
            {
                Create_SideBar_Tabs();
                Create_SideBar_Docs();
            }
            
            // Content
            {
                _contentContainer.SetEnabled(!EditorApplication.isPlaying);
                
                EditorApplication.playModeStateChanged += state =>
                {
                    if (state == PlayModeStateChange.EnteredEditMode)
                    {
                        _contentContainer.SetEnabled(true);
                    }
                };
                
                Create_Tab_KDebugger();

#if KDEBUGGER
                Create_Tab_Settings_Boot();
                Create_Tab_Settings_Current();
#endif
                
                Create_Tab_Settings_Editor();

#if KDEBUGGER
                // Create_Tab_PackageManager();
                // Create_Tab_PackageManager_BuiltIn();
                // Create_Tab_PackageManager_Registry();
#endif
            }
        }
        
        #region Create Methods - SideBar
        
        private void Create_SideBar_Tabs()
        {
            _tabs = new TabView(_categoryContainer, _contentContainer).Init();
                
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
        
        private void Create_SideBar_Docs()
        {
            _categoryContainer.Query(className: "tab__link-button").ForEach(btn =>
            {
                var link = btn.Q<Label>("link");
                var icon = btn.Q("icon");
                
                if (link == null || string.IsNullOrEmpty(link.text))
                {
                    rootVisualElement.Remove(btn);
                    
                    return;
                }

                icon.style.backgroundImage = new StyleBackground(_linkIcon);
                
                btn.RegisterCallback<ClickEvent>(_ => Application.OpenURL(link.text));
            });
            
            _categoryContainer.Q("docs").Q("icon").style.backgroundImage = new StyleBackground(_docsIcon);
        }
        
        #endregion
        
        #region Create Methods - Content
        
        private void Create_Tab_KDebugger()
        {
            var tab = _tabs.GetTab("kdebugger").Content;
            
            tab.Bind(_bootSettingsObj);
            
            Group_KDebuggerLoading();
            Group_KDebuggerDashboard();
            Group_KDebuggerDisableButton();
            
            return;
            
            [MethodImpl(256)]
            void Group_KDebuggerLoading()
            {
                const string buttonClickedClass = "button__clicked";
                
                var group = tab.Q("group__loading");
                var groupAuth = tab.Q("group__auth");
                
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
                    
                    enableAuthButton.EnableInClassList(buttonClickedClass, KBootSettings.EnableAuth);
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
                
                enableAuthButton.EnableInClassList(buttonClickedClass, KBootSettings.EnableAuth);
                groupAuth.SetDisplay(KBootSettings.EnableAuth);
                
                return;
                
                void ClickButton(Button clicked)
                {
                    if (clicked.ClassListContains(buttonClickedClass)) return;

                    foreach (var btn in buttons)
                    {
                        var isThisButton = btn == clicked;

                        btn.SetEnabled(!isThisButton);
                        btn.EnableInClassList(buttonClickedClass, isThisButton);

                        btn.style.opacity = 1;
                    }
                }
            }
            
            [MethodImpl(256)]
            void Group_KDebuggerDashboard()
            {
                // Enable Plugins Button
                {
                    var button = tab.Q<Button>("enable-plugins");
                    
                    var hasDefne = KDebugEditor.Compiler.HasDefine(KDebugEditor.Compiler.COMPILER_PLUGINS_ENABLED_DEFINE);
                    
                    button.clicked += () =>
                    {
                        if (hasDefne)
                        {
                            KDebugEditor.Compiler.RemoveDefine(KDebugEditor.Compiler.COMPILER_PLUGINS_ENABLED_DEFINE);
                        }
                        else
                        {
                            KDebugEditor.Compiler.AddDefine(KDebugEditor.Compiler.COMPILER_PLUGINS_ENABLED_DEFINE);
                        }
                        
                        SetButtonText();
                    };
                    
                    SetButtonText();

                    [MethodImpl(256)]
                    void SetButtonText()
                    {
                        button.text = hasDefne
                            ? $"Add `{KDebugEditor.Compiler.COMPILER_PLUGINS_ENABLED_DEFINE}` compilation directive"
                            : $"Remove `{KDebugEditor.Compiler.COMPILER_PLUGINS_ENABLED_DEFINE}` compilation directive";
                    }
                }
                
                // Enable Resource Disabling
                {
                    var button = tab.Q<Button>("enable-resource-disabling");

                    var switchResourcesWhenDisableField = typeof(KDebugEditorData)
                        .GetField("_switchResourcesWhenDisable", BindingFlags.Instance | BindingFlags.NonPublic);
                    
                    button.clicked += () =>
                    {
                        switchResourcesWhenDisableField?.SetValue(
                            KDebugEditorData.Instance, !KDebugEditorData.SwitchResourcesWhenDisable);
                        
                        SetButtonText();
                    };
                    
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
            }
            
            [MethodImpl(256)]
            void Group_KDebuggerDisableButton()
            {
                var disableDebuggerButton = tab.Q<Button>("disable-kdebugger");
                
                var hasPlugins = KDebugEditor.Compiler.HasDefine(KDebugEditor.Compiler.COMPILER_PLUGINS_ENABLED_DEFINE);
                
                disableDebuggerButton.clicked += () => EditorApplication.delayCall += () =>
                {
                    KDebugEditor.SetEnable(!KDebugEditor.Enabled);
                    
                    SetupDisableButton();
                  
                    // Set to disabled or enabled view mode
                    // Reset();
                };
                
                SetupDisableButton();
                
                return;
                
                [MethodImpl(256)]
                void SetupDisableButton()
                {
                    // TODO: hasPlugins not work
                    
                    disableDebuggerButton.text = KDebugEditor.Enabled ? "Disable KDebugger" : "Enable KDebugger";
                    disableDebuggerButton.tooltip = KDebugEditor.Enabled
                        ? $"If disabled, the following will be affected:\n- Scripts" +
                          $"{(KDebugEditorData.SwitchResourcesWhenDisable ? "\n- Assets" : "")}" +
                          $"{(hasPlugins ? "\n- Plugins" : "")}"
                        : $"Enabling all disabled resources.";
                }
            }
        }
        
#if KDEBUGGER
        
        private void Create_Tab_Settings_Boot()
        {
            var tab = _tabs.GetTab("settings__boot");
            
            tab.Content.Bind(_bootSettingsObj);
            
            Group_SettingsProfile();
            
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
                            
                            _tabs.SelectTab("settings__current");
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
                    var settingsTab = _tabs.GetTab("settings__current");
                    var gui = KSettingsEditor.CreateGUI(profile);
                    
                    settingsTab.Content.Clear();
                    settingsTab.Content.Add(gui);

                    settingsTab.Button.tooltip = $"Editing: {profile.name}";
                }
            }
        }
        
        private void Create_Tab_Settings_Current()
        {
            var tab = _tabs.GetTab("settings__current");
        }

#endif
        
        private void Create_Tab_Settings_Editor()
        {
            var category = _tabs.GetTab("settings__editor");

            var categoryTabs = new TabView(
                buttonsContainer: category.Q("tab-buttons"),
                contentContainer: category.Q("tab-content")).Init();
            
            category.Content.Bind(_editorDataObj);
            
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
        }

        #endregion
        
        #endif
    }
}
