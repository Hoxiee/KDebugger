using System.IO;
using JetBrains.Annotations;
using UnityEditor;

namespace NiDebugger.Editor.Tools
{
    [PublicAPI]
    internal static class AsmdefRefCreator
    {
        private const string ROOT = "Assets";
        private const string PATH_ROOT = ROOT + "/Create/" + Constants.DEBUGGER_NAME + "/Dev/Asmref/";
        private const string PATH_ROOT_ASMDEF = PATH_ROOT + Constants.DEBUGGER_NAME;
        
        #region Validation
        
        [MenuItem(PATH_ROOT_ASMDEF + " [Runtime]", true)]
        private static bool Validate_Create_Debugger_Reference() => 
            Selection.activeObject != null && EditorUtility.IsPersistent(Selection.activeObject);

        [MenuItem(PATH_ROOT_ASMDEF + " [Editor]", true)]
        private static bool Validate_Create_DebuggerEditor_Reference() => 
            Selection.activeObject != null && EditorUtility.IsPersistent(Selection.activeObject);

#if NI_DEBUGGER_DEV
        [MenuItem(PATH_ROOT_ASMDEF + " Internal [Runtime]", true)]
        private static bool Validate_Create_Internal_Reference() =>
            Selection.activeObject != null && EditorUtility.IsPersistent(Selection.activeObject);
        
        [MenuItem(PATH_ROOT_ASMDEF + " Internal [Editor]", true)]
        private static bool Validate_Create_InternalEditor_Reference() =>
            Selection.activeObject != null && EditorUtility.IsPersistent(Selection.activeObject);
#endif

        #endregion
        
        #region Create (MenuCommand)
        
        [MenuItem(PATH_ROOT_ASMDEF + " [Runtime]")]
        public static void Create_Debugger_Reference(MenuCommand command)
        {
            Create(
                AssetDatabase.GetAssetPath(Selection.activeInstanceID), 
                Constants.Assembly.RUNTIME + ".Ref", 
                NiEditorSettings.References.RootAsmdef.Guid);
            
            AssetDatabase.Refresh();
        }

        [MenuItem(PATH_ROOT_ASMDEF + " [Editor]")]
        public static void Create_DebuggerEditor_Reference(MenuCommand command)
        {
            Create(
                AssetDatabase.GetAssetPath(Selection.activeInstanceID), 
                Constants.Assembly.EDITOR + ".Ref", 
                NiEditorSettings.References.RootEditorAsmdef.Guid);
            
            AssetDatabase.Refresh();
        }

#if NI_DEBUGGER_DEV
        /// <summary>Dev mode only! </summary>
        [MenuItem(PATH_ROOT_ASMDEF + " Internal [Runtime]")]
        public static void Create_Internal_Reference(MenuCommand command)
        {
            Create(
                AssetDatabase.GetAssetPath(Selection.activeInstanceID), 
                Constants.Assembly.Internal.RUNTIME + ".Ref", 
                NiEditorSettings.References.InternalAsmdef.Guid);
            
            AssetDatabase.Refresh();
        }
        
        /// <summary>Dev mode only! </summary>
        [MenuItem(PATH_ROOT_ASMDEF + " Internal [Editor]")]
        public static void Create_InternalEditor_Reference(MenuCommand command)
        {
            Create(
                AssetDatabase.GetAssetPath(Selection.activeInstanceID), 
                Constants.Assembly.Internal.EDITOR + ".Ref", 
                NiEditorSettings.References.InternalEditorAsmdef.Guid);
            
            AssetDatabase.Refresh();
        }
#endif
        
        #endregion
        
        #region Create (Path)
        
        public static void Create_Debugger_Reference(string path)
        {
            Create(
                Path.Combine(ROOT, path), 
                Constants.Assembly.RUNTIME + ".Ref", 
                NiEditorSettings.References.RootAsmdef.Guid);
        }
        
        public static void Create_DebuggerEditor_Reference(string path)
        {
            Create(
                Path.Combine(ROOT, path), 
                Constants.Assembly.EDITOR + ".Ref", 
                NiEditorSettings.References.RootEditorAsmdef.Guid);
        }

#if NI_DEBUGGER_DEV
        /// <summary>Dev mode only! </summary>
        public static void Create_Internal_Reference(string path)
        {
            Create(
                Path.Combine(ROOT, path), 
                Constants.Assembly.Internal.RUNTIME + ".Ref", 
                NiEditorSettings.References.InternalAsmdef.Guid);
        }
        
        /// <summary>Dev mode only! </summary>
        public static void Create_InternalEditor_Reference(string path)
        {
            Create(
                Path.Combine(ROOT, path), 
                Constants.Assembly.Internal.EDITOR + ".Ref", 
                NiEditorSettings.References.InternalEditorAsmdef.Guid);
        }
#endif
        
        #endregion
        
        private static void Create(string path, string name, string guid)
        {
            if (string.IsNullOrEmpty(path)) return;
            
            var assetPath = Path.Combine(path, $"{name}.asmref");
            var content = $"{{\n    \"reference\": \"GUID:{guid}\"\n}}";
            
#if UNITY_2023_1_OR_NEWER
            if (AssetDatabase.AssetPathExists(assetPath))
#else
            if (AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(assetPath))
#endif
            {
                EditorUtility.DisplayDialog(
                    "Error when adding asmref", 
                    "Failed to add asmref because it already exists in this folder.", 
                    "Ok");
                
                return;
            }
            
            using var writer = File.CreateText(assetPath);
            
            writer.Write(content);
        }
    }
}
