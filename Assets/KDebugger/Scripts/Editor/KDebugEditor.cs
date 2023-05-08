using System;
using System.IO;
using System.Linq;
using UnityEditor;

namespace KDebugger.Editor
{
    public static partial class KDebugEditor
    {
        public const string COMPILER_DEFINE = "KDEBUGGER";

        public static bool Enabled =>
#if KDEBUGGER
            true;
#else
            false;
#endif

        public static string RootAssembly => AssetDatabase
            .FindAssets("KDEBUGGER")
            .Select(AssetDatabase.GUIDToAssetPath)
            .First(s => s.Contains("KDebugger/KDebugger.asmdef"));

        public static string RootPath => Path.GetDirectoryName(RootAssembly);

#if !KDEBUGGER
        private const string InitializedPrefsKey = "ShizoGames.KDebugger.Initialized";

        [InitializeOnLoadMethod]
        public static void Initialize()
        {
            var initialized = EditorPrefs.GetBool(InitializedPrefsKey, false);

            if (initialized) return;
            
            SetEnable(true);
                
            EditorPrefs.SetBool(InitializedPrefsKey, true);
        }
#endif

#if KDEBUGGER
        [MenuItem("KDebugger/Disable", priority = 999)]
        public static void DisableKDebugger()
        {
            SetEnable(false);
        }
#else
        [MenuItem("KDebugger/Enable", priority = 999)]
        public static void EnableKDebugger()
        {
            SetEnable(true);
        }
#endif

        public static void SetEnable(bool enable)
        {
            if (EditorApplication.isPlaying || EditorApplication.isCompiling)
            {
                throw new InvalidOperationException($"KDebugger can't {(enable ? "enable" : "disable")} while in play mode or compiling");
            }

#if KDEBUGGER
            AssetDatabase.SaveAssets();
            
            GC.Collect();
            EditorUtility.UnloadUnusedAssetsImmediate(true);
#endif
            
            AssetDatabase.ReleaseCachedFileHandles();

            if (enable)
            {
                AddDefine(COMPILER_DEFINE);
                SetEnableResources(true);
            }
            else
            {
                RemoveDefine(COMPILER_DEFINE);
                SetEnableResources(false);
            }
            
            Recompile();
        }
    }
}