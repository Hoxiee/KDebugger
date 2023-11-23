using System;
using JetBrains.Annotations;
using UnityEditor;

namespace KDebugger.Editor
{
    [PublicAPI]
    internal static class KDebugEditorConst
    {
        public const string COMPILER_DEFINE = "KDEBUGGER";
        
        public const string KDEBUGGER_SITE = "https://hoshiza.github.io/kdebugger.github.io";
        public const string KDEBUGGER_DOCUMENTATION = KDEBUGGER_SITE + "/docs";
        
        public static string ProjectID { get; } = Guid.NewGuid().ToString();
        
        #region GUIDs
        
        private const string GUID_ROOT_ASMDEF = "6aaa4aeeee8fc104eb473050a4755249";
        private const string GUID_ROOT_ASMDEF_EDITOR = "c6bee3b6042f86047ab994bebf94bba6";
        
        private const string GUID_ROOT_FOLDER = "3005689e9448f7e4cb1eecb598251646";
        private const string GUID_MODULES_FOLDER = "2f7abd8c58be30b4391c1c21b03ce536";

        private const string GUID_REGISTRIES_JSON = "4262d81ec07141c1a18a2722f964c672";
        private const string GUID_MODULES_JSON = "d4c89a4b426b443baf2e036ff93c5a91";
        private const string GUID_CSC_RSP = "96606359f8ac4d149d7c019d3fdbe2c3";
        
        #endregion

        #region Paths

        public static string RootAsmdef => AssetDatabase.GUIDToAssetPath(GUID_ROOT_ASMDEF);
        public static string RootAsmdefEditor => AssetDatabase.GUIDToAssetPath(GUID_ROOT_ASMDEF_EDITOR);
        
        public static string RootFolder => AssetDatabase.GUIDToAssetPath(GUID_ROOT_FOLDER);
        public static string ModulesFolder => AssetDatabase.GUIDToAssetPath(GUID_MODULES_FOLDER);
        
        public static string RegistriesJson => AssetDatabase.GUIDToAssetPath(GUID_REGISTRIES_JSON);
        public static string ModulesJson => AssetDatabase.GUIDToAssetPath(GUID_MODULES_JSON);
        public static string CscRsp => AssetDatabase.GUIDToAssetPath(GUID_CSC_RSP);
        
        #endregion
    }
}