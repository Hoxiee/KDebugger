using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using KDebugger.Editor.Helpers;
using KDebugger.Editor.PackageManager;
using KDebugger.Editor.Tools;
using KDebugger.EditorUI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using SemVer = KDebugger.Plugins.Artees.UnitySemVer.SemVer;

namespace KDebugger.Editor.UI.Windows
{
    public sealed class ModuleCreatorWindow : EditorWindow
    {
        [SerializeField] private VisualTreeAsset _visualTree;
        
        [SerializeField] private StyleSheet _commonStyleSheet;

        [SerializeField] private VisualTreeAsset _depListItemTemplate;
        [SerializeField] private VisualTreeAsset _linkListItemTemplate;
        
        [SerializeField] private Texture2D _moduleInfoIcon;
        [SerializeField] private Texture2D _moduleElementsIcon;
        [SerializeField] private Texture2D _providersIcon;
        [SerializeField] private Texture2D _tabsIcon;
        [SerializeField] private Texture2D _docsIcon;
        [SerializeField] private Texture2D _linkIcon;
        
        private TabView _tabs;
        
        private VisualElement _categoryContainer;
        private VisualElement _contentContainer;

        private bool _lockCreateButton;
        
        [MenuItem("KDebugger/Module Creator")]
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
            Create_SideBar_Links();
            
            Create_Tab_ModuleInfo();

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

            _categoryContainer.Q("module-elements").Q("icon").style.backgroundImage = new StyleBackground(_moduleElementsIcon);
            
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
            var define = tab.Q<TextField>("define");

            package.RegisterValueChangedCallback(evt =>
            {
                package.SetValueWithoutNotify(evt.newValue.ToLower());
                
                define.textEdition.placeholder = KDebuggerModule
                    .FormatDefine(evt.newValue, evt.newValue)
                    .Remove(0, 6);
            });
            
            define.RegisterValueChangedCallback(evt =>
            {
                define.EnableInClassList(KDebuggerCommonStyleConst.INPUT_FIELD_INVALID_INPUT, 
                    !string.IsNullOrEmpty(evt.newValue) && evt.newValue.Length < 3);
            });
            
            var ver = tab.Q("version");
            var verMajor = ver.Q<UnsignedIntegerField>("major");
            var verMinor = ver.Q<UnsignedIntegerField>("minor");
            var verPatch = ver.Q<UnsignedIntegerField>("patch");

            verMajor.RegisterValueChangedCallback(_ => ValidateVersionInput());
            verMinor.RegisterValueChangedCallback(_ => ValidateVersionInput());
            verPatch.RegisterValueChangedCallback(_ => ValidateVersionInput());
            
            var unityVersion = tab.Q<TextField>("unity-version");
            
            unityVersion.RegisterValueChangedCallback(evt =>
            {
                unityVersion.EnableInClassList(
                    KDebuggerCommonStyleConst.INPUT_FIELD_INVALID_INPUT, 
                    !string.IsNullOrEmpty(unityVersion.value) && !UnityVer.Regex.IsMatch(evt.newValue));
            });
            
            tab.Q<Button>("unity-version_set-current").clicked += () =>
            {
                unityVersion.value = Application.unityVersion;
            };
            
            var deps = tab.Q<ScrollView>("deps");
            var optDeps = tab.Q<ScrollView>("opt-deps");
            var links = tab.Q<ScrollView>("links");
            
            ConfigureDepList(deps);
            ConfigureDepList(optDeps);

            tab.Q<Button>("links_add-button").clicked += () =>
            {
                var elem = _linkListItemTemplate.Instantiate().Q();
                
                var remove = elem.Q("remove");
                
                remove.RegisterCallback<ClickEvent>(evt => 
                {
                    links.contentContainer.Remove(elem);
                });
                
                links.contentContainer.Add(elem);
            };
            
            return;
            
            void ValidateVersionInput()
            {
                var invalid = verMajor.value == 0 && verMinor.value == 0 && verPatch.value == 0;
                
                verMajor.EnableInClassList(KDebuggerCommonStyleConst.INPUT_FIELD_INVALID_INPUT, invalid);
                verMinor.EnableInClassList(KDebuggerCommonStyleConst.INPUT_FIELD_INVALID_INPUT, invalid);
                verPatch.EnableInClassList(KDebuggerCommonStyleConst.INPUT_FIELD_INVALID_INPUT, invalid);
            }
            
            void ConfigureDepList(ScrollView view)
            {
                var id = tab.Q<TextField>($"{view.name}_package-id");
                var button = tab.Q<Button>($"{view.name}_add-button");
                
                button.SetEnabled(false);
                
                id.RegisterValueChangedCallback(evt =>
                {
                    var valid = 
                        !string.IsNullOrWhiteSpace(evt.newValue) && evt.newValue.Length > 3 &&
                        view.contentContainer.Q(evt.newValue) == null;
                    
                    var invalidInput = !valid && evt.newValue != string.Empty;
                    
                    id.EnableInClassList(KDebuggerCommonStyleConst.INPUT_FIELD_INVALID_INPUT, invalidInput);
                    button.SetEnabled(valid);
                });
                
                button.clicked += () =>
                {
                    var elem = _depListItemTemplate.Instantiate().Q();
                    
                    elem.name = id.value;
                    
                    var remove = elem.Q<Button>("remove");
                    var version = elem.Q<TextField>("version");
                    
                    elem.Q<Label>("package").text = id.value;
                    version.RegisterValueChangedCallback(evt =>
                    {
                        var isValid = SemVer.Parse(evt.newValue).Validate().IsValid;
                        
                        version.EnableInClassList(KDebuggerCommonStyleConst.INPUT_FIELD_INVALID_INPUT, isValid);
                    });
                    remove.clicked += () => 
                    {
                        view.contentContainer.Remove(elem);
                    };
                    
                    view.contentContainer.Add(elem);
                    
                    id.value = string.Empty;
                };
            }
        }

        #endregion

        private void Create_CreateModuleButton()
        {
            var button = rootVisualElement.Q<Button>("create-button");
            
            var modInfoTab = _tabs.GetTab("module-info");
            
            var package = modInfoTab.Q<TextField>("package");
            var displayName = modInfoTab.Q<TextField>("display-name");
            var define = modInfoTab.Q<TextField>("define");
            
            var ver = modInfoTab.Q("version");
            var verMajor = ver.Q<UnsignedIntegerField>("major");
            var verMinor = ver.Q<UnsignedIntegerField>("minor");
            var verPatch = ver.Q<UnsignedIntegerField>("patch");
            var verPreRelease = ver.Q<TextField>("pre-release");
            var verBuild = ver.Q<TextField>("build");
            
            var unityVersion = modInfoTab.Q<TextField>("unity-version");
            
            var description = modInfoTab.Q<TextField>("description");
            
            var authorName = modInfoTab.Q<TextField>("author-name");
            var authorEmail = modInfoTab.Q<TextField>("author-email");
            var authorUrl = modInfoTab.Q<TextField>("author-url");
            
            var depDict = modInfoTab.Q<ScrollView>("deps").Children().ToDictionary(
                k => k.Q<Label>("package").text, 
                v => v.Q<TextField>("version").value);
            
            var optDepDict = modInfoTab.Q<ScrollView>("opt-deps").Children().ToDictionary(
                k => k.Q<Label>("package").text, 
                v => v.Q<TextField>("version").value);
            
            var linkDict = modInfoTab.Q<ScrollView>("links").Children().ToDictionary(
                    k => k.Q<TextField>("name").value.ToCamelCase(),
                    v => v.Q<TextField>("url").value);

            button.clicked += () =>
            {
                var version = new SemVer
                {
                    major = verMajor.value,
                    minor = verMinor.value,
                    patch = verPatch.value,
                    preRelease = string.IsNullOrWhiteSpace(verPreRelease.value) ? null : verPreRelease.value,
                    Build = string.IsNullOrWhiteSpace(verBuild.value) ? null : verBuild.value,
                };
                
                var mod = new KDebuggerModule(
                    package.value, displayName.value, unityVersion.value, version, 
                    define.value, description.value, depDict, optDepDict, 
                    new KDebuggerModule.AuthorInfo(authorName.value, authorEmail.value, authorUrl.value), 
                    linkDict);
                
                ModuleTemplateCreator.Create_Module(mod.Package, mod);
                
                AssetDatabase.Refresh();
                
                GetWindow<ModuleCreatorWindow>().Close();
            };
            
            rootVisualElement.schedule.Execute(() =>
            {
                var enabled =
                    !_lockCreateButton &&
                    !string.IsNullOrWhiteSpace(package.value) && package.value.Length > 2 &&
                    !string.IsNullOrWhiteSpace(displayName.value) && displayName.value.Length > 2 &&
                    !(verMajor.value == 0 && verMinor.value == 0 && verPatch.value == 0) &&
                    (string.IsNullOrWhiteSpace(define.value) || define.value.Length > 2) &&
                    !string.IsNullOrWhiteSpace(authorName.value) && authorName.value.Length >= 2;
                
                button.SetEnabled(enabled);
            }).Every(250);
        }
    }
}
