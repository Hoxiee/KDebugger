using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace KDebugger.PackageManager
{
    [JsonObject(MissingMemberHandling = MissingMemberHandling.Ignore)]
    [Serializable]
    public sealed class KDebuggerModule
    {
        [JsonProperty("package")]
        public string Package { get; set; }

        [JsonProperty("displayName")]
        public string DisplayName { get; set; }

        [JsonProperty("version")]
        public string Version { get; set; }

        [JsonProperty("define")]
        public string Define { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("dependencies")]
        public Dictionary<string, string> Dependencies { get; set; }
        
        [JsonProperty("author")]
        public AuthorInfo Author { get; set; }
        
        [JsonProperty("links")]
        public Dictionary<string, string> Links { get; set; }
        
        public override string ToString() => $"{DisplayName} ({Package}@{Version}" + (Author != null ? $" by {Author.Name}" : string.Empty) + ")";
        
        [JsonObject]
        [Serializable]
        public sealed class AuthorInfo
        {
            [JsonProperty("name")]
            public string Name { get; set; }

            [JsonProperty("email")]
            public string Email { get; set; }

            [JsonProperty("url")]
            public string Url { get; set; }
        }
    }
}