using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace KDebugger.PackageManager
{
    [JsonObject]
    [Serializable]
    public readonly struct RegistryInfo
    {
        [JsonProperty("name")] 
        public readonly string Name;

        [JsonProperty("repository")] 
        public readonly RepositoryInfo Repository;
    }
    
    [JsonObject]
    [Serializable]
    public readonly struct RepositoryInfo
    {
        [JsonProperty("type")] 
        public readonly string Type;

        [JsonProperty("url")] 
        public readonly string UrlTemplate;

        [JsonProperty("header")] 
        public readonly Dictionary<string, string> Header;

        [JsonProperty("args")] 
        public readonly Dictionary<string, string> Args;
                
        public string Url => FormatTemplate(UrlTemplate);
                
        public string FormatTemplate(string input)
        {
            return Args.Aggregate(UrlTemplate, (current, arg) 
                => current.Replace($"{{{arg.Key}}}", arg.Value));
        }
    }
    
    [Serializable]
    public class RegistryCollection : List<RegistryInfo>
    {
        public RegistryInfo GetRegistryByName(string name)
        {
            return this.FirstOrDefault(t => t.Name == name);
        }
        
        public RepositoryInfo GetRepositoryByName(string name)
        {
            return this.FirstOrDefault(t => t.Name == name).Repository;
        }
    }
}