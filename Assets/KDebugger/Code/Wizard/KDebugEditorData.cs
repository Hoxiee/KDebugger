using System;
using JetBrains.Annotations;
using KDebugger.Editor.Workflow;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.Settings;
using KDebugger.Utilities;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace KDebugger.Editor
{
#if KDEBUGGER_DEV
    [CreateAssetMenu(menuName = "KDebugger/_Internal/Editor Data", fileName = "Editor Data", order = 51)]
#endif
    [DeclareTabGroup("Tabs")]
    [DeclareToggleGroup("Tabs/ResourceDisabling", Title = "Switch resources when disable KDebugger")]
    [HideMonoScript]
    [PublicAPI]
    public sealed class KDebugEditorData : WizardScriptableObject
    {
        internal const string RESOURCES_PATH = "KDebugger/Internal/Editor Data";
        
        private static KDebugEditorData _instance;
        
        internal static KDebugEditorData Instance
        {
            get
            {
                if (_instance) return _instance;
                
                _instance = Resources.Load<KDebugEditorData>(RESOURCES_PATH);
                
                return _instance ??= CreateInstance<KDebugEditorData>();
            }
        }

        [GroupNext("Tabs"), Tab("Main")]
        [ReadOnly]
        [LabelWidth(64)]
        [PropertySpace(SpaceAfter = 8, SpaceBefore = 0)]
        [SerializeField] private string _projectID = Guid.NewGuid().ToString();
        
        [GroupNext("Tabs/ResourceDisabling")]
        [SerializeField] private bool _switchResourcesWhenDisable = true;
        [SerializeField] private string[] _directoriesToDisable = new string[]
        {
            "KDebuggerContent"
        };
        
        [GroupNext("Tabs"), Tab("Refs")]
        [SerializeField] private Object _cscRsp;
        
        [Header("Asmdef")]
        [SerializeField] private Object _rootAsmdef;
        [SerializeField] private Object _rootEditorAsmdef;
        
        [Space]
        [SerializeField] private Object _pluginsAsmdef;
        [SerializeField] private Object _pluginsEditorAsmdef;
        
        [Header("Folders")]
        [SerializeField] private Object _rootFolder;
        
        [Header("Folders/User")]
        [SerializeField] private Object _userModulesFolder;
        [SerializeField] private Object _userRootFolder;
        [SerializeField] private Object _userUserFolder;
        
        [Header("Files")]
        [SerializeField] private Object _registriesJson;
        [SerializeField] private Object _modulesJson;
        
        [GroupNext("Tabs"), Tab("Extra")]
        [SerializeField] private string _debuggerSite = "https://hoshiza.github.io/kdebugger.github.io";
        [SerializeField] private string _debuggerDocs = "https://hoshiza.github.io/kdebugger.github.io/docs";

        private PreferencesData _preferences;
        
        public static string ProjectID => Instance._projectID;
        
        internal static bool SwitchResourcesWhenDisable
        {
            get => Instance._switchResourcesWhenDisable;
        }
        
        internal static string[] DirectoriesToDisable => Instance._directoriesToDisable;

        #region Paths
        
        public static ObjectRef CscRsp => Instance._cscRsp;

        public static ObjectRef RootAsmdef => Instance._rootAsmdef;
        public static ObjectRef RootEditorAsmdef => Instance._rootEditorAsmdef;

        public static ObjectRef PluginsAsmdef => Instance._pluginsAsmdef;
        public static ObjectRef PluginsEditorAsmdef => Instance._pluginsEditorAsmdef;

        public static ObjectRef RootFolder => Instance._rootFolder;
        public static ObjectRef UserModulesFolder => Instance._userModulesFolder;
        public static ObjectRef UserRootFolder => Instance._userRootFolder;
        public static ObjectRef UserUserFolder => Instance._userUserFolder;

        public static ObjectRef RegistriesJson => Instance._registriesJson;
        public static ObjectRef ModulesJson => Instance._modulesJson;

        #endregion
        
        public static string DebuggerSite => Instance._debuggerSite;
        public static string DebuggerDocs => Instance._debuggerDocs;
    }
    
    [Serializable]
    public sealed class PreferencesData
    {
        [SerializeField] private KSettings _selectedForEditing;
    }

    public readonly struct ObjectRef
    {
        internal ObjectRef(Object obj)
        {
            Obj = obj;
        }
        
        public Object Obj { get; }
        
        public string Guid => AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(Obj));
        public string Path => AssetDatabase.GetAssetPath(Obj);
        
        public string AbsPath
        {
            get
            {
                var path = System.IO.Path.GetDirectoryName(Application.dataPath);
                var assetPath = AssetDatabase.GetAssetPath(Obj);

                path = path == null ? assetPath : System.IO.Path.Combine(path, assetPath);

                return path;
            }
        }
        
        public static implicit operator ObjectRef(Object obj)
        {
            return new ObjectRef(obj);
        }
        
        public static implicit operator Object(ObjectRef obj)
        {
            return obj.Obj;
        }
    }
}