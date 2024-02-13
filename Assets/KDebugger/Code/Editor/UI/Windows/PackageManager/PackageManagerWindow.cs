using System.Collections.Generic;
using System.IO;
using KDebugger.Editor.UI.ModuleCreator;
using KDebugger.Editor;
using KDebugger.Editor.PackageManager;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace KDebugger.Editor.UI.PackageManager
{
    public sealed class PackageManagerWindow : EditorWindow
    {
        [Header("Base")]
        [SerializeField] private VisualTreeAsset _visualTree;
        
        [Header("Elements")]
        [SerializeField] private VisualTreeAsset _moduleEntry;

        private KDebuggerModule[] _visibleModules;
        
        [MenuItem("KDebugger/Package Manager")]
        public static void ShowWindow()
        {
            var window = GetWindow<PackageManagerWindow>();
            window.minSize = new Vector2(800, 415);
            
            window.titleContent = new GUIContent("KDebugger Package Manager");
            
            if (window._visibleModules == null)
            {
                window.ReloadModuleList();
            }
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
                var mainContainer = root.Q("mainContainer");
                
                mainContainer.Q("unity-dragline-anchor").AddToClassList("border__background-color");    
            }
            #endregion
            
            #region Init action elements
            {
                var addToolbarMenu = root.Q<ToolbarMenu>("mod__add");
                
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
                
                root.Q<Button>("mod__create").clicked += ModuleCreatorWindow.ShowWindow;
                root.Q<Button>("kdebugger__docs").clicked += 
                    () => Application.OpenURL(KDebugEditorData.DebuggerDocs);

                var controls = root.Q("controls");
                
                controls.Q<Button>("update").clicked += () =>
                {
                    // KPackageManager.List();
                };
            }
            #endregion
        }
        
        private Dictionary<string, string> GetInstalledModules()
        {
            var modules = JsonUtility.FromJson<Dictionary<string, string>>(
                File.ReadAllText(KDebugEditorData.Refs.ModulesJson.AbsPath));
            
            
            
            return modules;
        }
        
        // private Dictionary<string, string> GetAllModules()
        // {
        //     var addons = JsonConvert.DeserializeObject<Dictionary<string, string>>(
        //         File.ReadAllText(KDebugEditorReferences.AddonsJson));
        //     
        //     return addons;
        // }
        
        private static void InstallModuleFromJson(string moduleJson)
        {
            var directory = Path.GetDirectoryName(moduleJson);
            
            var module = JsonUtility.FromJson<KDebuggerModule>(File.ReadAllText(moduleJson));
            
            if (string.IsNullOrEmpty(module.package)) return;
            
            Debug.Log(module.ToString());
            
            if (Directory.Exists($"{KDebugEditorData.Refs.UserModulesFolder}/{Path.GetFileName(directory)}")) return;
            
            FileUtil.CopyFileOrDirectory(directory, KDebugEditorData.Refs.UserModulesFolder.AbsPath);
        }

        private void ReloadModuleList()
        {
            
        }
        
        private void SelectModule(string package)
        {
            Debug.Log($"Selected: {package}");
        }
    }
}