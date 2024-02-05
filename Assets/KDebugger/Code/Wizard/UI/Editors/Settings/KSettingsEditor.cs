// #undef UNITY_2021_2_OR_NEWER
// #undef KDEBUGGER

using UnityEngine;
using UnityEngine.UIElements;

#if UNITY_2021_2_OR_NEWER
using System;
using System.Linq;
using System.Runtime.CompilerServices;
using KDebugger.Editor.Helpers.Extensions;
using KDebugger.Services.Panel.Tabs.About;
using KDebugger.Services.Panel.Tabs.Settings;
using KDebugger.Services.Settings;
using KDebugger.Services.Tabs;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UI;
using Button = UnityEngine.UIElements.Button;
using TabView = KDebugger.UI.Editor.Elements.TabView;
using Toggle = UnityEngine.UIElements.Toggle;
#endif

namespace KDebugger.Editor.UI.Editors
{
    public sealed class KSettingsEditor : ScriptableObject
    {
#if UNITY_2021_2_OR_NEWER && KDEBUGGER
        private static KSettingsEditor _instance;

        private static KSettingsEditor Instance => _instance ??= CreateInstance<KSettingsEditor>();
#endif
        
        [SerializeField] private VisualTreeAsset _visualTree;

        [SerializeField] private StyleSheet _commonStyleSheet;
        [SerializeField] private StyleSheet _styleSheet;

        [Space]
        [SerializeField] private VisualTreeAsset _shortcutTemplate;

#if UNITY_2021_2_OR_NEWER && KDEBUGGER
        public static void ShowWindow(KSettings settings)
        {
            Window.Show(settings);
        }
        
        [MenuItem("CONTEXT/KSettings/Show Editor Window")]
        public static void OpenEditor(MenuCommand command)
        {
            var settings = (KSettings)command.context;

            ShowWindow(settings);
        }
        
        [MethodImpl(256)]
        public static VisualElement CreateGUI(KSettings settings)
        {
            return CreateGUI(new SerializedObject(settings));
        }
        
        public static VisualElement CreateGUI(SerializedObject settingsObj)
        {
            if (!(settingsObj.targetObject as KSettings)) return null;

            var settings = (KSettings)settingsObj.targetObject;
            
            #region Root

            var root = new VisualElement
            {
                style =
                {
                    flexGrow = 1f
                }
            };

            {
                Instance._visualTree.CloneTree(root);
                
                root.styleSheets.Add(Instance._styleSheet);
                root.styleSheets.Add(Instance._commonStyleSheet);
            }
            
            root.Bind(settingsObj);
            
            #endregion
            
            var tabs = new TabView(
                buttonsContainer: root.Q("tab-buttons"),
                contentContainer: root.Q("tab-content")).Init();

            ConfigureSelectedForEditing();
            
            Category_Project();
            Category_Tabs();
            Category_UI();
            Category_Shortcuts();
            
            return root;
            
            [MethodImpl(256)]
            void ConfigureSelectedForEditing()
            {
                var bottomBar = root.Q("bottom-bar");
                
                var selectedForEditingSettings = bottomBar.Q<ObjectField>("selected-for-editing-settings");
                var selectTargetPlatformSettingsButton = bottomBar.Q<Button>("select-target-platform-settings");

                selectedForEditingSettings.RegisterValueChangedCallback(evt =>
                {
                    var gui = CreateGUI(evt.newValue as KSettings);
                    
                    root.Clear();
                    root.Add(gui);
                });

                selectTargetPlatformSettingsButton.clicked += () =>
                {
                    if (!KBootSettings.CurrentSettings) return;
                    if (KBootSettings.CurrentSettings == selectedForEditingSettings.value as KSettings) return;

                    var gui = CreateGUI(KBootSettings.CurrentSettings);
                    
                    root.Clear();
                    root.Add(gui);
                };
                
                selectedForEditingSettings.value = settingsObj.targetObject;
            }
            
            [MethodImpl(256)]
            void Category_Project()
            {
                var category = tabs.GetTab("project");

                var enableSettingsTab = category.Q<Toggle>("enable-settings-tab");
                var enabledSettingGroups = category.Q<EnumFlagsField>("enabled-setting-groups");

                enableSettingsTab.RegisterValueChangedCallback(evt =>
                {
                    enabledSettingGroups.SetDisplay(evt.newValue);
                });
            }
            
            [MethodImpl(256)]
            void Category_Tabs()
            {
                var category = tabs.GetTab("tabs");

                var categoryTabs = new KDebugger.UI.Editor.Elements.TabView(
                    category.Q("tab-buttons"), 
                    category.Q("tab-content")).Init();

                {
                    var subCategoryEnableTabs = categoryTabs.GetTab("enable-tabs");
                    var subCategoryConfigureTabs = categoryTabs.GetTab("configure-tabs");
                    
                    var enableTabsContent = subCategoryEnableTabs.Q("group__enable-tabs").Q("content");
                    
                    var tabAssets = AssetDatabase.FindAssets("t:Prefab")
                        .Select(AssetDatabase.GUIDToAssetPath)
                        .Select(AssetDatabase.LoadAssetAtPath<GameObject>)
                        .Where(t => t.GetComponent<DebugTab>())
                        .Select(t => t.GetComponent<DebugTab>())
                        .OrderBy(t => t.name)
                        .ToArray();

                    foreach (var tabAsset in tabAssets)
                    {
                        if (tabAsset is SettingsTab || tabAsset is AboutTab) continue;
                        
                        var toggle = new Toggle()
                        {
                            userData = tabAsset,
                            text = $"   {tabAsset.Title}",
                            style =
                            {
                                marginLeft = 0,
                                marginRight = 0,
                            }
                        };
                        
                        var tabUserData = (DebugTab)toggle.userData;
                        
                        toggle.RegisterValueChangedCallback(evt =>
                        {
                            var foundTab = settings.Tabs.FirstOrDefault(t => t.Tab == tabUserData);

                            ref var tabArray = ref settings.TabsRef;
                            if (evt.newValue)
                            {
                                ArrayUtility.Add(ref tabArray, new DebugTabDefinition(tabUserData));
                            }
                            else
                            {
                                if (foundTab == null) return;
                                
                                ArrayUtility.Remove(ref tabArray, foundTab);
                            }
                            
                            Array.Sort(settings.TabsRef, (t1, t2) => 
                                string.CompareOrdinal(t1.Tab.name, t2.Tab.name));
                            
                            settingsObj.Update();
                            
                            subCategoryConfigureTabs.Content.Clear();
                            CreateConfigureTabs(new SerializedObject(settings), subCategoryConfigureTabs.Content);
                        });
                        
                        toggle.SetValueWithoutNotify(settings.Tabs.Any(def => def.Tab == tabUserData));
                        
                        enableTabsContent.Add(toggle);
                    }
                    
                    CreateConfigureTabs(settingsObj, subCategoryConfigureTabs.Content);
                }
                
                return;
                
                void CreateConfigureTabs(SerializedObject serializedObject, VisualElement configureTabsContent)
                {
                    for (var index = 0; index < settings.Tabs.Length; index++)
                    {
                        var tab = settings.Tabs[index];
                        
                        if (tab.TabSettings == null) continue;
                        
                        var groupName = $"settings__{tab.Tab.name}";
                        
                        var group = CreateGroup(groupName, tab.Tab.Title);
                        
                        var tabSettings = serializedObject.FindProperty("_tabs")
                            .GetArrayElementAtIndex(index)
                            .FindPropertyRelative("_tabSettings");
                        
                        foreach (var child in tabSettings.Children())
                        {
                            var childProp = new PropertyField();
                            childProp.Bind(serializedObject);
                            childProp.BindProperty(child);
                            
                            group.Content.Add(childProp);
                        }
                        
                        if (configureTabsContent.childCount > 0)
                        {
                            configureTabsContent.Add(new VisualElement { name = "__space--double" });
                        }
                        
                        configureTabsContent.Add(group.Root);
                    }
                }
            }
            
            [MethodImpl(256)]
            void Category_UI()
            {
                var category = tabs.GetTab("ui");
                
                var categoryTabs = new KDebugger.UI.Editor.Elements.TabView(
                    buttonsContainer: category.Q("tab-buttons"),
                    contentContainer: category.Q("tab-content")).Init();
                
                SubCategory_Main();
                SubCategory_Styling();
                SubCategory_OpenTrigger();
                SubCategory_InfoPanel();
                SubCategory_Setup();
                
                return;
                
                [MethodImpl(256)]
                void SubCategory_Main()
                {
                    var subCategory = categoryTabs.GetTab("main");

                    var autoGenEventSystem = subCategory.Q<Toggle>("auto-gen-event-system");
                    var eventSystemType = subCategory.Q<EnumField>("gen-event-system-type");
                    
                    autoGenEventSystem.RegisterValueChangedCallback(evt =>
                    {
                        eventSystemType.SetDisplay(evt.newValue);
                    });
                    
                    eventSystemType.SetDisplay(autoGenEventSystem.value);
                    
#if (ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER) || (!ENABLE_INPUT_SYSTEM && ENABLE_LEGACY_INPUT_MANAGER)
                    eventSystemType.SetEnabled(false);
#endif
                }
                
                [MethodImpl(256)]
                void SubCategory_Styling()
                {
                    var subCategory = categoryTabs.GetTab("styling");
                }
                
                [MethodImpl(256)]
                void SubCategory_OpenTrigger()
                {
                    var subCategory = categoryTabs.GetTab("open-trigger");

                    var triggerType = subCategory.Q<EnumFlagsField>("trigger-type");
                    var overrideOnMobileTriggerType = subCategory.Q<EnumFlagsField>("override-on-mobile-trigger-type");
                    
                    var configScreenButtonGroup = subCategory.Q("group__trigger__screen-button");
                    var configTapOnCornerGroup = subCategory.Q("group__trigger__tap-on-corner");

                    triggerType.RegisterValueChangedCallback(evt =>
                    {
                        ShowRequiredCategories();
                    });
                    overrideOnMobileTriggerType.RegisterValueChangedCallback(evt =>
                    {
                        ShowRequiredCategories();
                    });
                    
                    ShowRequiredCategories();
                    
                    return;
                    
                    void ShowRequiredCategories()
                    {
                        configScreenButtonGroup.SetDisplay(
                            (settings.UI.OpenTrigger.SelectedTypes & 
                             KSettings.UISettings.OpenTriggerSettings.SelectedTriggerTypes.ScreenButton) != 0);
                        
                        configTapOnCornerGroup.SetDisplay(
                            (settings.UI.OpenTrigger.SelectedTypes & 
                             KSettings.UISettings.OpenTriggerSettings.SelectedTriggerTypes.TapOnCorner) != 0);
                    }
                }
                
                [MethodImpl(256)]
                void SubCategory_InfoPanel()
                {
                    var subCategory = categoryTabs.GetTab("info-panel");
                }
                
                [MethodImpl(256)]
                void SubCategory_Setup()
                {
                    var subCategory = categoryTabs.GetTab("setup");
                    
                    var subCategoryTabs = new TabView(
                        buttonsContainer: subCategory.Q("tab-buttons"),
                        contentContainer: subCategory.Q("tab-content")).Init();
                    
                    SubSubCategory_Behaviour();
                    SubSubCategory_Graphic();
                    SubSubCategory_Canvas();
                    SubSubCategory_CanvasScaler();
                    
                    return;
                    
                    [MethodImpl(256)]
                    void SubSubCategory_Behaviour()
                    {
                        var subSubCategory = subCategoryTabs.GetTab("behaviour");
                    }
                    
                    [MethodImpl(256)]
                    void SubSubCategory_Graphic()
                    {
                        var subSubCategory = subCategoryTabs.GetTab("graphic");
                    }
                    
                    [MethodImpl(256)]
                    void SubSubCategory_Canvas()
                    {
                        var subSubCategory = subCategoryTabs.GetTab("canvas");
                    }
                    
                    [MethodImpl(256)]
                    void SubSubCategory_CanvasScaler()
                    {
                        var subSubCategory = subCategoryTabs.GetTab("canvas-scaler");
                        
                        var scaleMode = subSubCategory.Q<EnumField>("scale-mode");
                        
                        var modeConstantPixelSize = subSubCategory.Q("mode__constant-pixel-size");
                        var modeScaleWithScreenScale = subSubCategory.Q("mode__scale-with-screen-scale");
                        var modeConstantPhysicalSize = subSubCategory.Q("mode__constant-physical-size");
                        
                        scaleMode.RegisterValueChangedCallback(_ =>
                        {
                            ShowRequiredSubSubCategories();
                        });
                        
                        ShowRequiredSubSubCategories();
                        
                        return;
                        
                        [MethodImpl(256)]
                        void ShowRequiredSubSubCategories()
                        {
                            modeConstantPixelSize.SetDisplay(settings.UI.Setup.CanvasScaler.ScaleMode == CanvasScaler.ScaleMode.ConstantPixelSize);
                            modeScaleWithScreenScale.SetDisplay(settings.UI.Setup.CanvasScaler.ScaleMode == CanvasScaler.ScaleMode.ScaleWithScreenSize);
                            modeConstantPhysicalSize.SetDisplay(settings.UI.Setup.CanvasScaler.ScaleMode == CanvasScaler.ScaleMode.ConstantPhysicalSize);
                        }
                    }
                }
            }

            [MethodImpl(256)]
            void Category_Shortcuts()
            {
                var category = tabs.GetTab("shortcuts");

                var group = category.Q("group__shortcuts").Q("content");

                var choices = KBootSettings.Commands.Commands
                    .ToDictionary(k => k.Name, v => v.Alias);

                var list = new ListView(settings.Shortcuts.AllShortcuts, 26,
                    makeItem: () => Instance._shortcutTemplate.Instantiate(),
                    bindItem: (element, i) =>
                    {
                        var alt = element.Q<Button>("alt");
                        var ctrl = element.Q<Button>("ctrl");
                        var shift = element.Q<Button>("shift");

                        var key = element.Q<EnumField>("key");
                        var action = element.Q<DropdownField>("action");

                        var shortcut = settings.Shortcuts.AllShortcuts[i];

                        action.choices = choices.Keys.ToList();

                        alt.clicked += () => SetModifierButtonState(alt, KSettings.ShortcutSettings.KeyboardShortcut.Modifiers.Alt);
                        ctrl.clicked += () => SetModifierButtonState(ctrl, KSettings.ShortcutSettings.KeyboardShortcut.Modifiers.Ctrl);
                        shift.clicked += () => SetModifierButtonState(shift, KSettings.ShortcutSettings.KeyboardShortcut.Modifiers.Shift);

                        key.RegisterValueChangedCallback(evt => shortcut.Key = (KeyCode)evt.newValue);
                        action.RegisterValueChangedCallback(evt => shortcut.Action = choices[evt.newValue]);

                        SetModButtonVisual(alt, shortcut.Alt);
                        SetModButtonVisual(ctrl, shortcut.Ctrl);
                        SetModButtonVisual(shift, shortcut.Shift);

                        key.SetValueWithoutNotify(shortcut.Key);
                        action.SetValueWithoutNotify(choices.FirstOrDefault(t => t.Value == shortcut.Action).Key);
                        
                        return;

                        void SetModifierButtonState(Button btn, KSettings.ShortcutSettings.KeyboardShortcut.Modifiers modifier)
                        {
                            shortcut.Modifier = (shortcut.Modifier & modifier) != 0
                                ? shortcut.Modifier & ~modifier
                                : shortcut.Modifier ^ modifier;

                            SetModButtonVisual(btn, (shortcut.Modifier & modifier) != 0);
                        }

                        [MethodImpl(256)]
                        void SetModButtonVisual(Button btn, bool enable)
                        {
                            btn.EnableInClassList("button__clicked", enable);
                        }
                    })
                {
                    name = "shortcut-list",
                    bindingPath = "_shortcuts._allShortcuts",
                    reorderable = true,
                    virtualizationMethod = CollectionVirtualizationMethod.FixedHeight,
                    showAlternatingRowBackgrounds = AlternatingRowBackground.None,
                    allowRemove = true,
                    allowAdd = true,
                    showAddRemoveFooter = true,
                    showBorder = true,
                };
                
                {
                    var scrollView = list.Q<ScrollView>();
                
                    scrollView.style.backgroundColor = new StyleColor(StyleKeyword.None);
                }
                
                group.Add(list);
            }
        }
        
        private static (VisualElement Root, VisualElement Content) CreateGroup(string groupName, string groupLabel)
        {
            var groupRoot = new VisualElement
            {
                name = $"group__{groupName}",
            };
            var header = new VisualElement
            {
                name = "header",
            };
            var content = new VisualElement
            {
                name = "content"
            };
            groupRoot.Add(header);
            groupRoot.Add(content);

            var label = new Label(groupLabel)
            {
                name = "label",
                style =
                {
                    unityTextAlign = new StyleEnum<TextAnchor>(TextAnchor.MiddleCenter),
                    fontSize = 14,
                    unityFontStyleAndWeight = new StyleEnum<FontStyle>(FontStyle.Bold),
                    paddingTop = 2,
                    paddingBottom = 4
                }
            };
            header.Add(label);

            return (groupRoot, content);
        }
        
        #region Classes
        
        [CustomEditor(typeof(KSettings))]
        private sealed class Editor : UnityEditor.Editor
        {
            public override VisualElement CreateInspectorGUI()
            {
                var gui = CreateGUI(serializedObject);

                gui.style.marginLeft = -15;
                gui.style.marginRight = -6;
                
                gui.Q("bottom-bar").SetDisplay(false);
                
                return gui;
            }
        }
        
        private sealed class Window : EditorWindow
        {
            public static void Show(KSettings settings)
            {
                var window = GetWindow<Window>();
                
                window.minSize = new Vector2(500, 415);
                window.titleContent = new GUIContent($"KSettings - {settings.name}", EditorGUIUtility.IconContent("Settings").image);
                
                window.rootVisualElement.Clear();
                
                var gui = CreateGUI(settings);

                var bgColor = EditorGUIUtility.isProSkin 
                    ? new Color32(43, 41, 43, 255) 
                    : new Color32(213, 213, 213, 255);
                
                gui.style.backgroundColor = new StyleColor(bgColor);
                
                gui.Q("bottom-bar").SetEnabled(false);
                gui.Q("select-target-platform-settings").SetDisplay(false);
                gui.Q<ObjectField>("selected-for-editing-settings").label = string.Empty;
                
                window.rootVisualElement.Add(gui);
            }
        }
        
        #endregion
#endif
    }
}