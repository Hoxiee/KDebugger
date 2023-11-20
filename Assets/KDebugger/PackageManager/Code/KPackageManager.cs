using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

namespace KDebugger.PackageManager
{
    public static class KPackageManager
    {
        public static void Add(string package)
        {
            
        }
        
        public static List<KDebuggerModule> List()
        {
            var modules = new List<KDebuggerModule>();

            var path = Path.Combine(
                Path.GetDirectoryName(Application.dataPath) ?? Path.Combine(Application.dataPath, ".."), 
                "Temp", "KDebugger");
            var pathModules = Path.Combine(path, "module-cache.json");
            
            if (!File.Exists(pathModules))
            {
                Directory.CreateDirectory(path);
                
                using (File.CreateText(pathModules))
                {
                }
            }

            var registry = JsonConvert.DeserializeObject<List<KDebuggerRegistry.RegistryInfo>>(File.ReadAllText(pathModules));

            foreach (var reg in registry)
            {
                
            }
            
            return modules;
        }
    }
    
    internal static class KDebuggerModuleDownloader
    {
        public static void DownloadModule(KDebuggerRegistry.RegistryInfo registry, string module)
        {
            var request = UnityWebRequest.Get(registry.Repository.FormattedUrl);
            
            request.SetRequestHeader("User-Agent", "UnityWebRequest");
            
            foreach (var header in registry.Repository.Header)
            {
                var formattedValue = registry.Repository.Args.Aggregate(header.Value, 
                    (current, arg) => current.Replace($"{{{arg.Key}}}", arg.Value));
                
                request.SetRequestHeader(header.Key, formattedValue);
            }
            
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
    }
}