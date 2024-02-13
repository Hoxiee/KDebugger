using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace KDebugger.Editor.PackageManager
{
    public static class KPackageManager
    {
        public static void Install(string moduleInfoPath)
        {
            var module = GetModuleFromPackageInfo(moduleInfoPath);
            
            Install(module);
        }
        
        public static void Install(KDebuggerModule module)
        {
            if (module == null) return;
            
            KDebugEditor.Compiler.AddDefineToCscRsp(GetFormattedDefine(module));
        }
        
        public static void Uninstall(string moduleInfoPath)
        {
            var module = GetModuleFromPackageInfo(moduleInfoPath);
            
            if (module == null) return;
            
            Uninstall(module);
        }
        
        public static void Uninstall(KDebuggerModule module)
        {
            KDebugEditor.Compiler.RemoveDefineFromCscRsp(GetFormattedDefine(module));
        }
        
        [RuntimeInitializeOnLoadMethod]
        [MenuItem("KDebugger/Validate Defines")]
        public static void ValidateInstalls()
        {
            var defines = AssetDatabase
                .FindAssets("kdbg_package")
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(t => t.EndsWith("kdbg_package.json"))
                .Select(GetModuleFromPackageInfo)
                .Select(GetFormattedDefine)
                .ToArray();
            
            KDebugEditor.Compiler.WriteDefinesToCscRsp(defines);
        }
        
        public static KDebuggerModule GetModuleFromPackageInfo(string assetPath)
        {
            var path = Path.GetDirectoryName(Application.dataPath);
            path = path == null ? assetPath : Path.Combine(path, assetPath);
            
            var rawModuleInfo = File.ReadAllText(path);
            var moduleInfo = JsonUtility.FromJson<KDebuggerModule>(rawModuleInfo);
            
            return moduleInfo == null || moduleInfo.Equals(default) ? null : moduleInfo;
        }

        private static string GetFormattedDefine(KDebuggerModule module)
        {
            return module.define.ToLower().StartsWith("kdbg__") ? module.define : $"kdbg__{module.define}";
        }
    }
}