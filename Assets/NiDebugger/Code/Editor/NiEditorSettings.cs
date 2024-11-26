using System;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace NiDebugger.Editor
{
#if NI_DEBUGGER_DEV
    [CreateAssetMenu(
        menuName = Constants.Menu.INTERNAL + Constants.Resources.EDITOR_SETTINGS_NAME, 
        fileName = Constants.Resources.EDITOR_SETTINGS_NAME, 
        order = Constants.Menu.Order.INTERNAL)]
#endif
    internal sealed class NiEditorSettings : ScriptableObject
    {
        #region Singleton

        private static NiEditorSettings _instance;
        public static NiEditorSettings Instance
        {
            get
            {
                if (_instance) return _instance;
                
                _instance = UnityEngine.Resources.Load<NiEditorSettings>(Constants.Resources.EDITOR_SETTINGS_PATH);
                
                return _instance ??= CreateInstance<NiEditorSettings>();
            }
        }
        
        #endregion
        
        #region Inspector
        
        [SerializeField, HideInInspector] private string _projectID = Guid.NewGuid().ToString();
        
        [SerializeField] private Res _resources = new();
        [SerializeField] private Prefs _preferences = new();
        [SerializeField] private Refs _references = new();
        
        #endregion
        
        #region Properties
        
        public static string ProjectID => Instance._projectID;
        
        public static Res Resources => Instance._resources;
        public static Prefs Preferences => Instance._preferences;
        public static Refs References => Instance._references;
        
        #endregion
        
        #region Data Classes
        
        [Serializable]
        public sealed class Res
        {
            [SerializeField] private bool _switchWhenDisable = true;
            [SerializeField] private bool _switchAsync = true;
            [SerializeField] private string[] _directoriesToDisable = { "NiDebuggerContent" };
        
            public bool SwitchWhenDisable => _switchWhenDisable;
            public bool SwitchAsync => _switchAsync;
            public string[] DirectoriesToDisable => _directoriesToDisable;
        }
        
        [Serializable]
        public sealed class Prefs
        {
            [Header("Behaviour")]
            [SerializeField] public bool _saveSelectedTab;
        
            [Header("Links")]
            [SerializeField] private string _debuggerSite = "https://nidebugger.github.io/";
            [SerializeField] private string _debuggerDocs = "https://nidebugger.github.io/docs/";
        
            public bool SaveSelectedTab => _saveSelectedTab;
        
            public string DebuggerSite => _debuggerSite;
            public string DebuggerDocs => _debuggerDocs;
        }
        
        [Serializable]
        public sealed class Refs
        {
            [SerializeField] private DefaultAsset _cscRsp;

            [Header("Asmdef [Root]")] 
            [SerializeField] private Object _rootAsmdef;
            [SerializeField] private Object _rootEditorAsmdef;

            [Header("Asmdef [Internal]")] 
            [SerializeField] private Object _internalAsmdef;
            [SerializeField] private Object _internalEditorAsmdef;

            [Header("Asmdef [Plugins]")] 
            [SerializeField] private Object _pluginsAsmdef;
            [SerializeField] private Object _pluginsEditorAsmdef;

            [Header("Folders [Root]")] 
            [SerializeField] private Object _rootFolder;

            [Header("Folders [User]")] 
            [SerializeField] private Object _userModulesFolder;
            [SerializeField] private Object _userRootFolder;
            [SerializeField] private Object _userUserFolder;

            #region Paths

            public ObjectRef CscRsp => _cscRsp;

            public ObjectRef RootAsmdef => _rootAsmdef;
            public ObjectRef RootEditorAsmdef => _rootEditorAsmdef;

            public ObjectRef InternalAsmdef => _internalAsmdef;
            public ObjectRef InternalEditorAsmdef => _internalEditorAsmdef;

            public ObjectRef RootFolder => _rootFolder;
            
            public ObjectRef UserModulesFolder => _userModulesFolder;
            public ObjectRef UserRootFolder => _userRootFolder;
            public ObjectRef UserUserFolder => _userUserFolder;

            #endregion
        }
        
        #endregion
    }
}