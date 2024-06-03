using System.Collections.Generic;
using System.IO;
using KDebugger.Editor.Helpers;
using UnityEditor;

namespace KDebugger.Editor.Tools
{
    internal static class AsmdefRefsCreator
    {
        [MenuItem("Assets/Create/KDebugger/Dev/Asmref/KDebugger [Runtime]", true)]
        private static bool Validate_Create_Debugger_Reference() => 
            Selection.activeObject != null && EditorUtility.IsPersistent(Selection.activeObject);

        [MenuItem("Assets/Create/KDebugger/Dev/Asmref/KDebugger [Editor]", true)]
        private static bool Validate_Create_DebuggerEditor_Reference() => 
            Selection.activeObject != null && EditorUtility.IsPersistent(Selection.activeObject);
        
        [MenuItem("Assets/Create/KDebugger/Dev/Asmref/KDebugger Plugins [Runtime]", true)]
        private static bool Validate_Create_Plugins_Reference() =>
            Selection.activeObject != null && EditorUtility.IsPersistent(Selection.activeObject);
        
        [MenuItem("Assets/Create/KDebugger/Dev/Asmref/KDebugger Plugins [Editor]", true)]
        private static bool Validate_Create_PluginsEditor_Reference() =>
            Selection.activeObject != null && EditorUtility.IsPersistent(Selection.activeObject);

        [MenuItem("Assets/Create/KDebugger/Dev/Asmref/KDebugger [Runtime]")]
        public static void Create_Debugger_Reference(MenuCommand command)
        {
            CreateAsmref(
                AssetDatabase.GetAssetPath(Selection.activeInstanceID), 
                "KDebugger.Reference", 
                KDebugEditorData.Refs.RootAsmdef.Guid);
            
            AssetDatabase.Refresh();
        }

        [MenuItem("Assets/Create/KDebugger/Dev/Asmref/KDebugger [Editor]")]
        public static void Create_DebuggerEditor_Reference(MenuCommand command)
        {
            CreateAsmref(
                AssetDatabase.GetAssetPath(Selection.activeInstanceID), 
                "KDebugger.Reference.Editor", 
                KDebugEditorData.Refs.RootEditorAsmdef.Guid);
            
            AssetDatabase.Refresh();
        }
        
        [MenuItem("Assets/Create/KDebugger/Dev/Asmref/KDebugger Plugins [Runtime]")]
        public static void Create_Plugins_Reference(MenuCommand command)
        {
            CreateAsmref(
                AssetDatabase.GetAssetPath(Selection.activeInstanceID), 
                "KDebugger.Plugins.Reference", 
                KDebugEditorData.Refs.PluginsAsmdef.Guid);
            
            AssetDatabase.Refresh();
        }
        
        [MenuItem("Assets/Create/KDebugger/Dev/Asmref/KDebugger Plugins [Editor]")]
        public static void Create_PluginsEditor_Reference(MenuCommand command)
        {
            CreateAsmref(
                AssetDatabase.GetAssetPath(Selection.activeInstanceID), 
                "KDebugger.Plugins.Editor.Reference", 
                KDebugEditorData.Refs.PluginsEditorAsmdef.Guid);
            
            AssetDatabase.Refresh();
        }
        
        public static void Create_Debugger_Reference(string path)
        {
            CreateAsmref(
                Path.Combine("Assets", path), 
                "KDebugger.Reference", 
                KDebugEditorData.Refs.RootAsmdef.Guid);
        }
        
        public static void Create_DebuggerEditor_Reference(string path)
        {
            CreateAsmref(
                Path.Combine("Assets", path), 
                "KDebugger.Reference.Editor", 
                KDebugEditorData.Refs.RootEditorAsmdef.Guid);
        }
        
        public static void Create_Plugins_Reference(string path)
        {
            CreateAsmref(
                Path.Combine("Assets", path), 
                "KDebugger.Plugins.Reference", 
                KDebugEditorData.Refs.PluginsAsmdef.Guid);
        }
        
        public static void Create_PluginsEditor_Reference(string path)
        {
            CreateAsmref(
                Path.Combine("Assets", path), 
                "KDebugger.Plugins.Editor.Reference", 
                KDebugEditorData.Refs.PluginsEditorAsmdef.Guid);
        }
        
        private static void CreateAsmref(string path, string assetName, string asmdefGuid)
        {
            if (string.IsNullOrEmpty(path)) return;
            
            var assetPath = Path.Combine(path, $"{assetName}.asmref");

            var content = KJsonSerializer.Serialize(new Dictionary<string, string>
            {
                {"reference", $"GUID:{asmdefGuid}"}
            });
            // var content = $"{{\n    \"reference\": \"GUID:{asmdefGuid}\"\n}}";
            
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
        }
    }
}
