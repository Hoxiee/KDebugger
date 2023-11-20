using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace KDebugger.PackageManager
{
    [JsonObject(MissingMemberHandling = MissingMemberHandling.Ignore)]
    [Serializable]
    public sealed class KDebuggerRegistry
    {
        [JsonExtensionData]
        public List<RegistryInfo> Registry { get; private set; } = new();
        
        public RegistryInfo GetRepositoryByName(string name)
        {
            return Registry.FirstOrDefault(t => t.Name == name);
        }
        
        [JsonObject]
        [Serializable]
        public sealed class RegistryInfo
        {
            [JsonProperty("name")]
            public string Name { get; private set; }
            
            [JsonProperty("repository")]
            public RepositoryInfo Repository { get; private set; }
            
            [JsonObject]
            [Serializable]
            public sealed class RepositoryInfo
            {
                [JsonProperty("type")]
                public string Type { get; private set; }

                [JsonProperty("url")]
                public string Url { get; private set; }

                [JsonProperty("header")]
                public Dictionary<string, string> Header { get; private set; }

                [JsonProperty("args")]
                public Dictionary<string, string> Args { get; private set; }
                
                private string _formattedUrl;
                
                public string FormattedUrl => string.IsNullOrEmpty(_formattedUrl)
                    ? _formattedUrl = Args.Aggregate(Url, (current, arg) 
                        => current.Replace($"{{{arg.Key}}}", arg.Value))
                    : _formattedUrl;
            }
        }
    }
}