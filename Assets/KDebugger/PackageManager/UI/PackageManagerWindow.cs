using System.Collections.Generic;
using System.IO;
using KDebugger.Editor;
using KDebugger.PackageManager.AddonCreator;
using Newtonsoft.Json;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace KDebugger.PackageManager
{
    public sealed class PackageManagerWindow : EditorWindow
    {
        [Header("Base")]
        [SerializeField] private VisualTreeAsset _visualTree;
        [SerializeField] private StyleSheet _styleSheet;
        
        [Header("Elements")]
        [SerializeField] private VisualTreeAsset _addonListContainer;
        [SerializeField] private VisualTreeAsset _addonDetailsContainer;
        [SerializeField] private VisualTreeAsset _addonElement;
        
        [MenuItem("KDebugger/Package Manager")]
        public static void ShowWindow()
        {
            var window = GetWindow<PackageManagerWindow>();
            window.minSize = new Vector2(800, 415);
        
            window.titleContent = new GUIContent("KDebugger Package Manager");
        }
        
        public void CreateGUI()
        {
            var root = rootVisualElement;

            #region Root
            {
                var tree = _visualTree.Instantiate();
                
                tree.style.flexGrow = 1;

                root.Add(tree);
                root.styleSheets.Add(_styleSheet);
            }
            #endregion

            #region Create basic containters
            {
                var mainContainer = root.Q("mainContainer");

                var splitView = new TwoPaneSplitView(0, 300, TwoPaneSplitViewOrientation.Horizontal)
                {
                    name = "visual-splitter"
                };

                splitView.Add(_addonListContainer.Instantiate());
                splitView.Add(_addonDetailsContainer.Instantiate());
                
                splitView[0].style.minWidth = 300;
                splitView[1].style.minWidth = 400;
                
                splitView.Q("unity-dragline-anchor").AddToClassList("border__background-color");
                
                mainContainer.Add(splitView);
            }
            #endregion
            
            #region Init action elements
            {
                var addToolbarMenu = root.Q<ToolbarMenu>("addon-add");
                
                addToolbarMenu.menu.AppendAction("Install module from disk...", action =>
                {
                    var file = EditorUtility.OpenFilePanelWithFilters(
                        "Select module on disc", "Assets", 
                        new[] { "kpackage.json", "json" });
                    
                    if (string.IsNullOrEmpty(file)) return;
                    
                    InstallModuleFromJson(file);
                });
                addToolbarMenu.menu.AppendAction("Install module from git URL...", action =>
                {
                    // TODO: Implement
                    
                    var file = string.Empty;
                    
                    InstallModuleFromJson(file);
                });
                
                root.Q<Button>("addon-create").clicked += AddonCreatorWindow.ShowWindow;
                root.Q<Button>("kdebugger-docs").clicked += () => 
                    Application.OpenURL(KDebuggerEditorConst.KDEBUGGER_DOCUMENTATION_SITE);

                root.Q("controls").Q<Button>("update").clicked += () =>
                {
                    KPackageManager.List();
                };
            }
            #endregion
        }
        
        private Dictionary<string, string> GetInstalledAddons()
        {
            var modules = JsonConvert.DeserializeObject<Dictionary<string, string>>(
                File.ReadAllText(KDebuggerEditorConst.ModulesJson));
            
            
            
            return modules;
        }
        
        // private Dictionary<string, string> GetAllAddons()
        // {
        //     var addons = JsonConvert.DeserializeObject<Dictionary<string, string>>(
        //         File.ReadAllText(KDebuggerEditorConst.AddonsJson));
        //     
        //     return addons;
        // }
        
        private static void InstallModuleFromJson(string kAddonJson)
        {
            var directory = Path.GetDirectoryName(kAddonJson);

            var addon = JsonConvert.DeserializeObject<KDebuggerModule>(File.ReadAllText(kAddonJson));
            
            if (addon == null) return;
            
            Debug.Log(addon.ToString());
            
            if (Directory.Exists($"{KDebuggerEditorConst.AddonsFolder}/{Path.GetFileName(directory)}")) return;
            
            FileUtil.CopyFileOrDirectory(directory, KDebuggerEditorConst.AddonsFolder);
        }
        
        private void SelectAddon(string package)
        {
            
        }
    }
}