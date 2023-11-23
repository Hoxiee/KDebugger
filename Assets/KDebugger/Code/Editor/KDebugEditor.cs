using System;
using UnityEditor;

namespace KDebugger.Editor
{
    public static partial class KDebugEditor
    {
        public static bool Enabled =>
#if KDEBUGGER
            true;
#else
            false;
#endif
        
#if !KDEBUGGER
        private const string INIT_PREFS_KEY = "ShizoGames.KDebugger.Init";

        [InitializeOnLoadMethod]
        public static void Initialize()
        {
            var initialized = EditorPrefs.GetBool(INIT_PREFS_KEY, false);

            if (initialized) return;
            
            SetEnable(true);
                
            EditorPrefs.SetBool(INIT_PREFS_KEY, true);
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
                throw new InvalidOperationException(
                    $"KDebugger can't {(enable ? "enable" : "disable")} while in play mode or compiling");
            }

#if KDEBUGGER
            AssetDatabase.SaveAssets();
            
            GC.Collect();
            EditorUtility.UnloadUnusedAssetsImmediate(true);
#endif
            
            AssetDatabase.ReleaseCachedFileHandles();

            if (enable)
            {
                AddDefine(KDebugEditorConst.COMPILER_DEFINE);
                // SetEnableResources(true);
            }
            else
            {
                RemoveDefine(KDebugEditorConst.COMPILER_DEFINE);
                // SetEnableResources(false);
            }
            
            Recompile();
        }
    }
}