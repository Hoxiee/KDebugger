using System;
using JetBrains.Annotations;
using UnityEditor;

namespace NiDebugger.Editor
{
    [PublicAPI]
    internal static partial class NiDebugEditor
    {
        public const bool ENABLED =
#if NI_DEBUGGER
            true;
#else
            false;
#endif
        
        public static bool IsAssetsInstall => NiEditorSettings.References.RootFolder.Path.StartsWith("Assets");
        public static bool IsPackagesInstall => NiEditorSettings.References.RootFolder.Path.StartsWith("Packages");
        
        [InitializeOnLoadMethod]
        public static void Init()
        {
#if !NI_DEBUGGER
            var playerPrefsKey = Constants.DEBUGGER_NAME + ".Init_" + NiDebugEditorData.ProjectID;
            var initialized = EditorPrefs.GetBool(playerPrefsKey, false);
            
            if (initialized) return;
            
// #if !NI_DEBUGGER_DEV
//             NiDebug.ImportUserData();
// #endif
            
            SetEnable(true);
            
            EditorPrefs.SetBool(playerPrefsKey, true);
#else
            NiBootSettings.ProjectID = NiEditorSettings.ProjectID;
#endif
        }
        
        public static void Disable()
        {
            SetEnable(false);
        }
        
        public static void Enable()
        {
            SetEnable(true);
        }
        
        public static async void SetEnable(bool enable)
        {
            try
            {
                if (EditorApplication.isPlaying || EditorApplication.isCompiling)
                {
                    throw new InvalidOperationException(
                        Constants.DEBUGGER_NAME + 
                        $" can't {(enable ? "enable" : "disable")} while in play mode or compiling.");
                }
            
#if NI_DEBUGGER
                AssetDatabase.SaveAssets();
            
                GC.Collect();
                EditorUtility.UnloadUnusedAssetsImmediate(true);
#endif
            
                AssetDatabase.ReleaseCachedFileHandles();

                if (enable)
                {
                    Compiler.AddDefine(Constants.Compiler.DEFINE);

                    if (NiEditorSettings.Resources.SwitchAsync)
                    {
                        await Resources.SetActiveResourcesAsync(true);
                    }
                    else
                    {
                        Resources.SetActiveResources(true);
                    }
                }
                else
                {
                    Compiler.RemoveDefine(Constants.Compiler.DEFINE);
                
                    if (NiEditorSettings.Resources.SwitchWhenDisable)
                    {
                        if (NiEditorSettings.Resources.SwitchAsync)
                        {
                            await Resources.SetActiveResourcesAsync(false);
                        }
                        else
                        {
                            Resources.SetActiveResources(false);
                        }
                    }
                }
                
                Compiler.Recompile();
            }
            catch
            {
                throw;
            }
        }
    }
}