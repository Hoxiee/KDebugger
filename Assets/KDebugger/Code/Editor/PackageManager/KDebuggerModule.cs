using System;
using System.Collections.Generic;
using System.Text;
using KDebugger.Editor.Helpers;
using UnityEngine;
using UnityEngine.Serialization;

// ReSharper disable UnassignedReadonlyField
// ReSharper disable InconsistentNaming
namespace KDebugger.Editor.PackageManager
{
    [Serializable]
    public struct KDebuggerModule
    {
        public const string DEFINE_PREFIX = "KDBG__";
        
        [JsonNode("package")]
        public string Package;
        
        [JsonNode("displayName")]
        public string DisplayName;
        
        [JsonNode("define")]
        public string RawDefine;
        
        [JsonNode("version")] 
        public string RawVersion;
        
        [JsonNode("unity")] 
        public string RawUnity;
        
        [JsonNode("description")]
        public string Description;
        
        [JsonNode("dependencies")]
        public Dictionary<string, string> Dependencies;
        
        [JsonNode("optionalDependencies")]
        public Dictionary<string, string> OptionalDependencies;
        
        [JsonNode("author")]
        public AuthorInfo Author;
        
        [JsonNode("links")]
        public Dictionary<string, string> Links;
        
        public string Define => FormatDefine(RawDefine, Package);
        public KSemVer Version => KSemVer.Parse(RawVersion);
        public KUnityVer Unity => KUnityVer.Parse(RawUnity);
        
        public bool IsCompatibleWithCurrentUnityVersion => 
            KUnityVer.Parse(Application.unityVersion) >= KUnityVer.Parse(RawUnity);
        
        public bool IsValid =>
            !Equals(default) &&
            !string.IsNullOrEmpty(Package) &&
            !string.IsNullOrEmpty(RawVersion);
        
        public KDebuggerModule(string package, string displayName, string unity, string version, string define, 
            string description, Dictionary<string, string> dependencies, Dictionary<string, string> optionalDependencies, 
            AuthorInfo author, Dictionary<string, string> links) 
            : this()
        {
            Package = package;
            DisplayName = displayName;
            RawDefine = define;
            
            var rawVersion = KSemVer.Parse(version);
            RawVersion = string.IsNullOrEmpty(version) ? null : rawVersion.ToString();
            
            var rawUnity = KUnityVer.Parse(unity);
            RawUnity = string.IsNullOrEmpty(unity) ? null : rawUnity.ToString();
            
            Description = description;
            Dependencies = dependencies ?? new Dictionary<string, string>();
            OptionalDependencies = optionalDependencies ?? new Dictionary<string, string>();
            Author = author;
            Links = links ?? new Dictionary<string, string>();
        }
        
        public string ToJson()
        {
            return KJson.Serialize(this, true);
        }
        
        public static KDebuggerModule FromJson(string json)
        {
            return KJson.Deserialize<KDebuggerModule>(json);
        }
        
        public override string ToString()
        {
            return new StringBuilder()
                .Append(DisplayName)
                .Append(" (")
                .Append(Package)
                .Append("@")
                .Append(RawVersion)
                .Append(!string.IsNullOrEmpty(Author.Name)
                    ? $" by {Author.Name}"
                    : string.Empty)
                .Append(")")
                .ToString();
        }

        public static string FormatDefine(string define, string package, bool withoutPrefix = false)
        {
            if (string.IsNullOrEmpty(define))
            {
                define = package;
            }
            
            define = define.Replace('.', '_').ToUpper();
            
            if (define.StartsWith(DEFINE_PREFIX))
            {
                define = withoutPrefix ? define.Remove(0, 5) : define;
            }
            else
            {
                define = withoutPrefix ? define : $"{DEFINE_PREFIX}{define}";
            }
            
            return define;
        }

        [Serializable]
        public struct AuthorInfo
        {
            [JsonNode("name")]
            public string Name;
            
            [JsonNode("email")]
            public string Email;
            
            [JsonNode("url")]
            public string Url;
            
            public AuthorInfo(string name, string email, string url)
            {
                Name = name;
                Email = email;
                Url = url;
            }
            
            public override string ToString() => $"{Name} (Email: {Email}, Url: {Url})";
        }
    }

    [Serializable]
    public class ModuleCollection : List<KDebuggerModule>
    {
    }
}