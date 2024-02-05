using System.IO;
using UnityEditor;

namespace KDebugger.Editor.Helpers
{
    internal static class AsmdefRefsCreator
    {
        [MenuItem("Assets/Create/KDebugger/Dev/Asmrefs/KDebugger [Runtime]")]
        public static void Create_Debugger_Reference(MenuCommand command)
        {
            CreateAssemblyReferenceAssetInActiveFolder("KDebugger.Reference.asmref", 
                KDebugEditorData.Refs.RootAsmdef.Guid);
        }
        
        [MenuItem("Assets/Create/KDebugger/Dev/Asmrefs/KDebugger [Editor]")]
        public static void Create_DebuggerEditor_Reference(MenuCommand command)
        {
            CreateAssemblyReferenceAssetInActiveFolder("KDebugger.Reference.Editor.asmref", 
                KDebugEditorData.Refs.RootEditorAsmdef.Guid);
        }
        
        [MenuItem("Assets/Create/KDebugger/Dev/Asmrefs/KDebugger Plugins [Runtime]")]
        public static void Create_Plugins_Reference(MenuCommand command)
        {
            CreateAssemblyReferenceAssetInActiveFolder("KDebugger.Plugins.Reference.asmref", 
                KDebugEditorData.Refs.PluginsAsmdef.Guid);
        }
        
        [MenuItem("Assets/Create/KDebugger/Dev/Asmrefs/KDebugger Plugins [Editor]")]
        public static void Create_PluginsEditor_Reference(MenuCommand command)
        {
            CreateAssemblyReferenceAssetInActiveFolder("KDebugger.Plugins.Editor.Reference.asmref", 
                KDebugEditorData.Refs.PluginsEditorAsmdef.Guid);
        }
        
        public static void Create_Debugger_Reference(string path)
        {
            CreateAssemblyReferenceAssetInActiveFolder("KDebugger.Reference.asmref", 
                KDebugEditorData.Refs.RootAsmdef.Guid);
        }
        
        public static void Create_DebuggerEditor_Reference(string path)
        {
            CreateAssemblyReferenceAssetInActiveFolder("KDebugger.Reference.Editor.asmref", 
                KDebugEditorData.Refs.RootEditorAsmdef.Guid);
        }
        
        public static void Create_Plugins_Reference(string path)
        {
            CreateAssemblyReferenceAssetInActiveFolder("KDebugger.Plugins.Reference.asmref", 
                KDebugEditorData.Refs.PluginsAsmdef.Guid);
        }
        
        public static void Create_PluginsEditor_Reference(string path)
        {
            CreateAssemblyReferenceAssetInActiveFolder("KDebugger.Plugins.Editor.Reference.asmref", 
                KDebugEditorData.Refs.PluginsEditorAsmdef.Guid);
        }
        
        #region Private
        
        private static void CreateAssemblyReferenceAssetInActiveFolder(string assetName, string asmdefGuid)
        {
            var content = $"{{\n    \"reference\": \"GUID:{asmdefGuid}\"\n}}";
            
            CreateAssetInActiveFolder(assetName, content);
        }
        
        private static void CreateAssetInActiveFolder(string assetName, string content)
        {
            var path = AssetDatabase.GetAssetPath(Selection.activeInstanceID);
            
            if (string.IsNullOrEmpty(path)) return;
            
            var assetPath = Path.Combine(path, assetName);

#if UNITY_2023_1_OR_NEWER
            if (AssetDatabase.AssetPathExists(assetPath))
#else
            if (AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(assetPath))
#endif
            {
                EditorUtility.DisplayDialog("Error when adding asmref", 
                    "Failed to add asmref because it already exists in this folder.", "Ok");
                
                return;
            }
            
            using (var writer = File.CreateText(assetPath))
            {
                writer.Write(content);
            }
            
            AssetDatabase.Refresh();
        }
        
        private static void CreateAssetInFolder(string assetName, string content)
        {
            var path = AssetDatabase.GetAssetPath(Selection.activeInstanceID);
            
            if (string.IsNullOrEmpty(path)) return;
            
            var assetPath = Path.Combine(path, assetName);
            
#if UNITY_2023_1_OR_NEWER
            if (AssetDatabase.AssetPathExists(assetPath))
#else
            if (AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(assetPath))
#endif
            {
                EditorUtility.DisplayDialog("Error when adding asmref", 
                    "Failed to add asmref because it already exists in this folder.", "Ok");
                
                return;
            }
            
            using (var writer = File.CreateText(assetPath))
            {
                writer.Write(content);
            }
            
            AssetDatabase.Refresh();
        }
        
        #endregion
    }
}
