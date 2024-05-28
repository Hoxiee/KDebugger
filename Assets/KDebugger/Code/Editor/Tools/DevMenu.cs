#if KDEBUGGER
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.IO.Compression;
using KDebugger.Core;
using KDebugger.Editor.PackageManager;
using UnityEditor;
using UnityEngine;
#endif

namespace KDebugger.Editor.Tools
{
#if !KDEBUGGER
    [JetBrains.Annotations.UsedImplicitly]
#endif
    public static class DevMenu
    {
#if KDEBUGGER
        [MenuItem("KDebugger/Dev/Pack Selected Directory into a Module", true)]
        private static bool Validate_PackModule() => 
            Selection.activeObject != null && EditorUtility.IsPersistent(Selection.activeObject);
        
        [MenuItem("KDebugger/Dev/Update All Providers")]
        [SuppressMessage("ReSharper", "Unity.NoNullPropagation")]
        internal static void UpdateAllProviders()
        {
            KBootSettings.Editor_UpdateCustomServiceProviders();
            
            KBootSettings.Commands?.Editor_UpdateProviders();
            KBootSettings.VisualParameters?.Editor_UpdateProviders();
            KBootSettings.ThemeDatabase?.Editor_RefreshAllThemes();
        }

        [MenuItem("KDebugger/Dev/Validate Module Defines")]
        public static void ValidateModuleDefines()
        {
            KPackageManager.ValidateInstalls();
        }
        
        [MenuItem("KDebugger/Dev/Pack Selected Directory into a Module")]
        private static void PackModule(MenuCommand command)
        {
            var objects = new ObjectRef[Selection.instanceIDs.Length];

            for (var i = 0; i < objects.Length; i++)
            {
                objects[i] = AssetDatabase.LoadAssetAtPath<Object>(AssetDatabase.GetAssetPath(Selection.instanceIDs[i]));
            }

            if (objects.Length == 0)
            {
                Debug.LogError("[KDebugger Package Manager] No directory is selected for packing");

                return;
            }

            if (objects.Length == 1)
            {
                Pack(objects[0], true);
                
                return;
            }

            foreach (var obj in objects)
            {
                Pack(obj, false);
            }

            AssetDatabase.Refresh();
            
            return;

            void Pack(ObjectRef obj, bool showSavePanel)
            {
                var modInfoPath = Path.Combine(obj.AbsPath, KPackageManager.PACKAGE_DEFINITION_FILE_NAME);
                
                if (!File.Exists(modInfoPath))
                {
                    Debug.LogError($"[KDebugger Package Manager] Can't pack `{obj.Obj.name}` directory into module because it's has not `{KPackageManager.PACKAGE_DEFINITION_FILE_NAME}` file.");
                    
                    return;
                }
                
                var mod = KDebuggerModule.FromJson(File.ReadAllText(modInfoPath));
                
                if (!mod.IsValid)
                {
                    Debug.LogError($"[KDebugger Package Manager] Can't pack `{obj.Obj.name}` directory into module because it's not valid.");
                    
                    return;
                }

#if KDEBUGGER_DEV
                var path = Path.Combine(KDebugEditorData.Refs.RootFolder.Path, "Packages", "Built In Modules");
#else
                var path = "Assets/KDebugger Packed Modules";
#endif
                
                var destFile = showSavePanel 
                    ? EditorUtility.SaveFilePanel("Pack Module", path, obj.Obj.name, "zip") 
                    : Path.Combine(path, $"{obj.Obj.name}.zip");

                if (string.IsNullOrEmpty(destFile)) return;
                
                if (File.Exists(destFile))
                {
                    File.Delete(destFile);
                }
                
                ZipFile.CreateFromDirectory(obj.AbsPath, destFile);
                
                Debug.Log($"[KDebugger Package Manager] Module packed to: {destFile}");
                
                AssetDatabase.Refresh();
            }
        }
#endif
    }
}