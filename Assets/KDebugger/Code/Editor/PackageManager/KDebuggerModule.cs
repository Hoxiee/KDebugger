using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace KDebugger.PackageManager
{
    [JsonObject(MissingMemberHandling = MissingMemberHandling.Ignore)]
    [Serializable]
    public readonly struct KDebuggerModule
    {
        [JsonProperty("package")] 
        public readonly string Package;

        [JsonProperty("displayName")] 
        public readonly string DisplayName;

        [JsonProperty("version")] 
        public readonly string Version;

        [JsonProperty("define")] 
        public readonly string Define;

        [JsonProperty("description")] 
        public readonly string Description;

        [JsonProperty("dependencies")] 
        public readonly Dictionary<string, string> Dependencies;

        [JsonProperty("author")] 
        public readonly AuthorInfo Author;

        [JsonProperty("links")] 
        public readonly Dictionary<string, string> Links;
        
        public override string ToString() => $"{DisplayName} ({Package}@{Version}" + (!string.IsNullOrEmpty(Author.Name) 
            ? $" by {Author.Name}" 
            : string.Empty) + ")";
        
        [JsonObject]
        [Serializable]
        public readonly struct AuthorInfo
        {
            [JsonProperty("name")]
            public readonly string Name;

            [JsonProperty("email")] 
            public readonly string Email;

            [JsonProperty("url")] 
            public readonly string Url;

            internal AuthorInfo(string name, string email, string url)
            {
                Name = name;
                Email = email;
                Url = url;
            }
        }

        internal KDebuggerModule(string package, string displayName, string version, string define, string description, 
            Dictionary<string, string> dependencies, AuthorInfo author, Dictionary<string, string> links)
        {
            Package = package;
            DisplayName = displayName;
            Version = version;
            Define = define;
            Description = description;
            Dependencies = dependencies;
            Author = author;
            Links = links;
        }
    }

    [Serializable]
    public class ModuleCollection : List<KDebuggerModule>
    {
    }
}