using System;
using JetBrains.Annotations;
using KDebugger.Editor.Workflow;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace KDebugger.Editor
{
#if KDEBUGGER_DEV
    [CreateAssetMenu(menuName = "KDebugger/_Internal/Editor Data", fileName = "Editor Data", order = 51)]
#endif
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
        
        [SerializeField, HideInInspector] private string _projectID = Guid.NewGuid().ToString();
        
        [SerializeField] private bool _switchResourcesWhenDisable = true;
        [SerializeField] private string[] _directoriesToDisable = new string[]
        {
            "KDebuggerContent"
        };
        [SerializeField] private References _refs;
        
        [SerializeField] private string _debuggerSite = "https://hoshiza.github.io/kdebugger.github.io/";
        [SerializeField] private string _debuggerDocs = "https://hoshiza.github.io/kdebugger.github.io/docs/";
        
        public static string ProjectID => Instance._projectID;
        
        internal static bool SwitchResourcesWhenDisable => Instance._switchResourcesWhenDisable;
        internal static string[] DirectoriesToDisable => Instance._directoriesToDisable;
        
        internal static References Refs => Instance._refs;
        
        public static string DebuggerSite => Instance._debuggerSite;
        public static string DebuggerDocs => Instance._debuggerDocs;
    }

    [Serializable]
    public sealed class References
    {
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
        
        #region Paths
        
        public ObjectRef CscRsp => _cscRsp;

        public ObjectRef RootAsmdef => _rootAsmdef;
        public ObjectRef RootEditorAsmdef => _rootEditorAsmdef;

        public ObjectRef PluginsAsmdef => _pluginsAsmdef;
        public ObjectRef PluginsEditorAsmdef => _pluginsEditorAsmdef;

        public ObjectRef RootFolder => _rootFolder;
        public ObjectRef UserModulesFolder => _userModulesFolder;
        public ObjectRef UserRootFolder => _userRootFolder;
        public ObjectRef UserUserFolder => _userUserFolder;

        public ObjectRef RegistriesJson => _registriesJson;
        public ObjectRef ModulesJson => _modulesJson;

        #endregion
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