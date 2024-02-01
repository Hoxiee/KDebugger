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
                KDebugEditorData.RootAsmdef.Guid);
        }
        
        [MenuItem("Assets/Create/KDebugger/Dev/Asmrefs/KDebugger [Editor]")]
        public static void Create_DebuggerEditor_Reference(MenuCommand command)
        {
            CreateAssemblyReferenceAssetInActiveFolder("KDebugger.Reference.Editor.asmref", 
                KDebugEditorData.RootEditorAsmdef.Guid);
        }
        
        [MenuItem("Assets/Create/KDebugger/Dev/Asmrefs/KDebugger Plugins [Runtime]")]
        public static void Create_Plugins_Reference(MenuCommand command)
        {
            CreateAssemblyReferenceAssetInActiveFolder("KDebugger.Plugins.Reference.asmref", 
                KDebugEditorData.PluginsAsmdef.Guid);
        }
        
        [MenuItem("Assets/Create/KDebugger/Dev/Asmrefs/KDebugger Plugins [Editor]")]
        public static void Create_PluginsEditor_Reference(MenuCommand command)
        {
            CreateAssemblyReferenceAssetInActiveFolder("KDebugger.Plugins.Editor.Reference.asmref", 
                KDebugEditorData.PluginsEditorAsmdef.Guid);
        }
        
        public static void Create_Debugger_Reference(string path)
        {
            CreateAssemblyReferenceAssetInActiveFolder("KDebugger.Reference.asmref", 
                KDebugEditorData.RootAsmdef.Guid);
        }
        
        public static void Create_DebuggerEditor_Reference(string path)
        {
            CreateAssemblyReferenceAssetInActiveFolder("KDebugger.Reference.Editor.asmref", 
                KDebugEditorData.RootEditorAsmdef.Guid);
        }
        
        public static void Create_Plugins_Reference(string path)
        {
            CreateAssemblyReferenceAssetInActiveFolder("KDebugger.Plugins.Reference.asmref", 
                KDebugEditorData.PluginsAsmdef.Guid);
        }
        
        public static void Create_PluginsEditor_Reference(string path)
        {
            CreateAssemblyReferenceAssetInActiveFolder("KDebugger.Plugins.Editor.Reference.asmref", 
                KDebugEditorData.PluginsEditorAsmdef.Guid);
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
            
            if (AssetDatabase.AssetPathExists(assetPath)) return;
            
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
            
            if (AssetDatabase.AssetPathExists(assetPath)) return;
            
            using (var writer = File.CreateText(assetPath))
            {
                writer.Write(content);
            }
            
            AssetDatabase.Refresh();
        }
        
        #endregion
    }
}
