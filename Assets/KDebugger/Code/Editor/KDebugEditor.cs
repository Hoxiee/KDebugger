using System;
using JetBrains.Annotations;
using UnityEditor;

namespace KDebugger.Editor
{
    public static partial class KDebugEditor
    {
        public const bool ENABLED =
#if KDEBUGGER
            true;
#else
            false;
#endif
        
        [PublicAPI]
        public static bool IsAssetsInstall => KDebugEditorData.Refs.RootFolder.Path.StartsWith("Assets");
        
        [PublicAPI]
        public static bool IsPackagesInstall => KDebugEditorData.Refs.RootFolder.Path.StartsWith("Packages");
        
        [InitializeOnLoadMethod]
        public static void Init()
        {
#if !KDEBUGGER
            var playerPrefsKey = $"KDebugger.Init_{KDebugEditorData.ProjectID}";
            var initialized = EditorPrefs.GetBool(playerPrefsKey, false);
            
            if (initialized) return;

#if !KDEBUGGER_DEV
            KDebug.ImportUserData();
#endif
            
            SetEnable(true);
            
            EditorPrefs.SetBool(playerPrefsKey, true);
#else
            Core.KBootSettings.ProjectID = KDebugEditorData.ProjectID;
#endif
        }
        
#if KDEBUGGER && !UNITY_2021_2_OR_NEWER
        [MenuItem("KDebugger/Disable", priority = 999)]
#else
        [UsedImplicitly]
#endif
        public static void DisableKDebugger()
        {
            SetEnable(false);
        }
        
#if !KDEBUGGER && !UNITY_2021_2_OR_NEWER
        [MenuItem("KDebugger/Enable", priority = 999)]
#else
        [UsedImplicitly]
#endif
        public static void EnableKDebugger()
        {
            SetEnable(true);
        }
        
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
                Compiler.AddDefine(Compiler.COMPILER_DEFINE);
                
                Resources.SetEnableResources(true);
            }
            else
            {
                Compiler.RemoveDefine(Compiler.COMPILER_DEFINE);
                
                if (KDebugEditorData.SwitchResourcesWhenDisable)
                {
                    Resources.SetEnableResources(false);
                }
            }
            
            Compiler.Recompile();
        }
    }
}