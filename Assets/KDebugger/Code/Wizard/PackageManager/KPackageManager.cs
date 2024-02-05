using System;
using System.Collections.Generic;
using System.IO;
using KDebugger.Editor.Workflow;
using UnityEngine;
using UnityEngine.Networking;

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
            
            var def = module.define.ToLower().StartsWith("kdbg__") 
                ? module.define 
                : $"kdbg__{module.define}";
            
            KDebugEditor.Compiler.AddDefineToCscRsp(def);
        }
        
        public static void Uninstall(string moduleInfoPath)
        {
            var module = GetModuleFromPackageInfo(moduleInfoPath);
            
            if (module == null) return;
            
            Uninstall(module);
        }
        
        public static void Uninstall(KDebuggerModule module)
        {
            var def = module.define.ToLower().StartsWith("kdbg__") 
                ? module.define 
                : $"kdbg__{module.define}";

            KDebugEditor.Compiler.RemoveDefineFromCscRsp(def);
        }
        
        public static void Add(string package)
        {
            
        }
        
        public static List<KDebuggerModule> List()
        {
            var modules = new List<KDebuggerModule>();

            var path = Path.Combine(
                Path.GetDirectoryName(Application.dataPath) ?? Path.Combine(Application.dataPath, ".."), 
                "Library", "KDebuggerCache");
            var pathModules = Path.Combine(path, "available-modules.json");
            
            if (!File.Exists(pathModules))
            {
                Directory.CreateDirectory(path);
                
                using (File.CreateText(pathModules))
                {
                }
            }

            var registry = JsonUtility.FromJson<RegistryCollection>(File.ReadAllText(pathModules));
            
            // var registry = JsonConvert.DeserializeObject<RegistryCollection>(File.ReadAllText(pathModules));
            
            foreach (var reg in registry)
            {
                
            }
            
            return modules;
        }
        
        public static KDebuggerModule GetModuleFromPackageInfo(string assetPath)
        {
            var path = Path.GetDirectoryName(Application.dataPath);
            path = path == null ? assetPath : Path.Combine(path, assetPath);
            
            var rawModuleInfo = File.ReadAllText(path);
            var moduleInfo = JsonUtility.FromJson<KDebuggerModule>(rawModuleInfo);
            
            return moduleInfo == null || moduleInfo.Equals(default) ? null : moduleInfo;
        }
    }
    
    internal static class KDebuggerModuleDownloader
    {
        public static void FetchAllModuleHeaders()
        {
                    
        }
        
        public static void DownloadModule(RegistryInfo registry, string module, 
            Action<AsyncOperation> onComplete)
        {
            var request = MakeRequest(registry);
            
            var operation = request.SendWebRequest();
            operation.completed += _ =>
            {
                if (request.result == UnityWebRequest.Result.Success)
                {
                    var responseJson = request.downloadHandler.text;

                    Debug.Log(responseJson);
                }
                else
                {
                    Debug.LogError($"[KDebugger Package Manager] Error when downloading module: {request.error}");
                }
            };
        }

        public static KDebuggerModule[] FetchModuleList(RegistryInfo registry)
        {
            var modules = new List<KDebuggerModule>();
            
            
            
            return modules.ToArray();
        }
        
        private static UnityWebRequest MakeRequest(RegistryInfo registry)
        {
            var request = UnityWebRequest.Get(registry.repository.Url);
            
            request.SetRequestHeader("User-Agent", "UnityWebRequest");
            
            foreach (var header in registry.repository.header)
            {
                var formattedValue = registry.repository.FormatTemplate(header.Value);
                
                request.SetRequestHeader(header.Key, formattedValue);
            }
            
            return request;
        }
    }
}