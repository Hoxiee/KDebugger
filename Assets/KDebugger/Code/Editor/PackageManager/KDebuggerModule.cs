using System;
using System.Collections.Generic;
using KDebugger.Editor.Helpers;
using UnityEngine;
using KDebugger.Plugins.UnityJSON;
using TinyJson;
using SemVer = KDebugger.Plugins.Artees.UnitySemVer.SemVer;

// ReSharper disable UnassignedReadonlyField
// ReSharper disable InconsistentNaming
namespace KDebugger.Editor.PackageManager
{
    [JSONObject]
    [Serializable]
    public class KDebuggerModule
    {
        [JSONNode(key = "package")]
        public string Package;
        
        [JSONNode(key = "displayName")]
        public string DisplayName;
        
        [JSONNode(key = "define")]
        public string RawDefine;
        
        [JSONNode(key = "version")] 
        public string Version;
        
        [JSONNode(key = "unity")] 
        public string Unity;
        
        [JSONNode(key = "description")]
        public string Description;
        
        [JSONNode(key = "dependencies")]
        public Dictionary<string, string> Dependencies;
        
        [JSONNode(key = "optionalDependencies")]
        public Dictionary<string, string> OptionalDependencies;
        
        [JSONNode(key = "author")] 
        public AuthorInfo Author;
        
        [JSONNode(key = "links")] 
        public Dictionary<string, string> Links;
        
        public string Define => FormatDefine(RawDefine, Package);
        public SemVer SemVer => SemVer.Parse(Version);
        public UnityVer UnityVer => UnityVer.Parse(Unity);
        public bool IsCompatibleWithCurrentUnityVersion => UnityVer.Parse(Application.unityVersion) >= UnityVer;
        
        public bool IsValid =>
            !Equals(default) &&
            !string.IsNullOrEmpty(Package) &&
            !string.IsNullOrEmpty(Version);
        
        [JSONConstructor]
        public KDebuggerModule(string package, string displayName, string unity, string version, string define, 
            string description, Dictionary<string, string> dependencies, Dictionary<string, string> optionalDependencies, 
            AuthorInfo author, Dictionary<string, string> links) 
            // : this()
        {
            Package = package;
            DisplayName = displayName;
            RawDefine = define;
            Version = version;
            Unity = UnityVer.Parse(unity) == null ? null : unity;
            Description = description;
            Dependencies = dependencies ?? new Dictionary<string, string>();
            OptionalDependencies = optionalDependencies ?? new Dictionary<string, string>();
            Author = author;
            Links = links ?? new Dictionary<string, string>();
        }

        public string ToJson()
        {
            return JSON.Serialize(this);
        }

        public static KDebuggerModule FromJson(string json)
        {
            return JSON.Deserialize<KDebuggerModule>(json);
        }

        public override string ToString() => $"{DisplayName} ({Package}@{Version}" + (!string.IsNullOrEmpty(Author.Name)
            ? $" by {Author.Name}"
            : string.Empty) + ")";

        public static string FormatDefine(string define, string package)
        {
            if (string.IsNullOrEmpty(define))
            {
                define = package;
            }
            
            define = define.Replace('.', '_');
            
            define = define.ToUpper();
            
            if (!define.StartsWith("KDBG__"))
            {
                define = $"KDBG__{define}";
            }
            
            return define;
        }

        [JSONObject]
        [Serializable]
        public class AuthorInfo
        {
            [JSONNode(key = "name")]
            public string Name;
            
            [JSONNode(key = "email")]
            public string Email;
            
            [JSONNode(key = "url")]
            public string Url;
            
            [JSONConstructor]
            public AuthorInfo(string name, string email, string url)
            {
                Name = name;
                Email = email;
                Url = url;
            }
        }
    }

    [Serializable]
    public class ModuleCollection : List<KDebuggerModule>
    {
    }
}