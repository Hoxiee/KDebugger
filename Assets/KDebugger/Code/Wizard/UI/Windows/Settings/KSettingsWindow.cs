using UnityEngine;
using UnityEngine.UIElements;

#if UNITY_2021_2_OR_NEWER
using System.Runtime.CompilerServices;
using KDebugger.Editor.Helpers.Extensions;
using KDebugger.Services.Settings;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UI;
using Button = UnityEngine.UIElements.Button;
using TabView = KDebugger.UI.Editor.Elements.TabView;
using Toggle = UnityEngine.UIElements.Toggle;
#endif

namespace KDebugger.Editor.UI.Windows.Settings
{
    public sealed class KSettingsWindow : ScriptableObject
    {
#if UNITY_2021_2_OR_NEWER
        private static KSettingsWindow _instance;
        
        private static KSettingsWindow Instance => _instance ??= CreateInstance<KSettingsWindow>();
#endif
        
        [SerializeField] private VisualTreeAsset _visualTree;
        
        [SerializeField] private StyleSheet _commonStyleSheet;
        [SerializeField] private StyleSheet _preferencesStyleSheet;
        [SerializeField] private StyleSheet _styleSheet;

#if UNITY_2021_2_OR_NEWER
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
                var tree = Instance._visualTree.Instantiate();
                
                tree.style.flexGrow = 1;
                
                root.styleSheets.Add(Instance._commonStyleSheet);
                root.styleSheets.Add(Instance._preferencesStyleSheet);
                root.styleSheets.Add(Instance._styleSheet);
                
                root.Add(tree);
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
            
#if UNITY_2021_2_OR_NEWER
            [MethodImpl(256)]
#endif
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
            
#if UNITY_2021_2_OR_NEWER
            [MethodImpl(256)]
#endif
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
            
#if UNITY_2021_2_OR_NEWER
            [MethodImpl(256)]
#endif
            void Category_Tabs()
            {
                var category = tabs.GetTab("tabs");
                
                
            }
            
#if UNITY_2021_2_OR_NEWER
            [MethodImpl(256)]
#endif
            void Category_UI()
            {
                var category = tabs.GetTab("ui");
                
                var categoryTabs = new TabView(
                    buttonsContainer: category.Q("tab-buttons"),
                    contentContainer: category.Q("tab-content")).Init();
                
                SubCategory_Main();
                SubCategory_Styling();
                SubCategory_OpenTrigger();
                SubCategory_InfoPanel();
                SubCategory_Setup();
                
                return;
                
#if UNITY_2021_2_OR_NEWER
                [MethodImpl(256)]
#endif
                void SubCategory_Main()
                {
                    var subCategory = categoryTabs.GetTab("main");
                }
                
#if UNITY_2021_2_OR_NEWER
                [MethodImpl(256)]
#endif
                void SubCategory_Styling()
                {
                    var subCategory = categoryTabs.GetTab("styling");
                }
                
#if UNITY_2021_2_OR_NEWER
                [MethodImpl(256)]
#endif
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
                
#if UNITY_2021_2_OR_NEWER
                [MethodImpl(256)]
#endif
                void SubCategory_InfoPanel()
                {
                    var subCategory = categoryTabs.GetTab("info-panel");
                }
                
#if UNITY_2021_2_OR_NEWER
                [MethodImpl(256)]
#endif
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
                    
#if UNITY_2021_2_OR_NEWER
                    [MethodImpl(256)]
#endif
                    void SubSubCategory_Behaviour()
                    {
                        var subSubCategory = subCategoryTabs.GetTab("behaviour");
                    }
                    
#if UNITY_2021_2_OR_NEWER
                    [MethodImpl(256)]
#endif
                    void SubSubCategory_Graphic()
                    {
                        var subSubCategory = subCategoryTabs.GetTab("graphic");
                    }
                    
#if UNITY_2021_2_OR_NEWER
                    [MethodImpl(256)]
#endif
                    void SubSubCategory_Canvas()
                    {
                        var subSubCategory = subCategoryTabs.GetTab("canvas");
                    }
                    
#if UNITY_2021_2_OR_NEWER
                    [MethodImpl(256)]
#endif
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
                        
#if UNITY_2021_2_OR_NEWER
                        [MethodImpl(256)]
#endif
                        void ShowRequiredSubSubCategories()
                        {
                            modeConstantPixelSize.SetDisplay(settings.UI.Setup.CanvasScaler.ScaleMode == CanvasScaler.ScaleMode.ConstantPixelSize);
                            modeScaleWithScreenScale.SetDisplay(settings.UI.Setup.CanvasScaler.ScaleMode == CanvasScaler.ScaleMode.ScaleWithScreenSize);
                            modeConstantPhysicalSize.SetDisplay(settings.UI.Setup.CanvasScaler.ScaleMode == CanvasScaler.ScaleMode.ConstantPhysicalSize);
                        }
                    }
                }
            }
            
#if UNITY_2021_2_OR_NEWER
            [MethodImpl(256)]
#endif
            void Category_Shortcuts()
            {
                var category = tabs.GetTab("shortcuts");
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
                
                window.rootVisualElement.Add(gui);
            }
        }
#endif
    }
}
