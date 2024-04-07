using System;
using System.Collections.Generic;
using KDebugger.Plugins.Artees.UnitySemVer;
using UnityEngine;
using KDebugger.Plugins.UnityJSON;

// ReSharper disable UnassignedReadonlyField
// ReSharper disable InconsistentNaming
namespace KDebugger.Editor.PackageManager
{
    [Serializable]
    [JSONObject(ObjectOptions.IgnoreUnknownKey)]
    public struct KDebuggerModule
    {
        private string _define;

        public string Package { get; }
        public string DisplayName { get; }
        public string Unity { get; }
        public string Version { get; }
        public string Define => GetFormattedDefine();
        public string Description { get; }
        public Dictionary<string, string> Dependencies { get; }
        public Dictionary<string, string> OptionalDependencies { get; }
        public AuthorInfo Author { get; }
        public Dictionary<string, string> Links { get; }
        
        public SemVer SemVer => SemVer.Parse(Version);
        public string RawDefine => _define;

        public bool IsCompatibleWithCurrentUnityVersion => 
            SemVer.Parse(Application.unityVersion) >= SemVer.Parse(Unity);

        public bool IsValid =>
            !Equals(default) &&
            !string.IsNullOrEmpty(Package) &&
            !string.IsNullOrEmpty(Unity) &&
            !string.IsNullOrEmpty(Version);

        [JSONConstructor]
        public KDebuggerModule(string package, string displayName, string unity, string version, string define, 
            string description, Dictionary<string, string> dependencies, Dictionary<string, string> optionalDependencies, 
            AuthorInfo author, Dictionary<string, string> links) 
            : this()
        {
            Package = package;
            DisplayName = displayName;
            Unity = string.IsNullOrEmpty(unity) ? Application.unityVersion : unity;
            Version = version;
            _define = define;
            Description = description;
            Dependencies = dependencies ?? new Dictionary<string, string>();
            OptionalDependencies = optionalDependencies ?? new Dictionary<string, string>();
            Author = author;
            Links = links ?? new Dictionary<string, string>();
        }

        public static KDebuggerModule Deserialize(string json)
        {
            return JSON.Deserialize<KDebuggerModule>(json);
        }

        public override string ToString() => $"{DisplayName} ({Package}@{Version}" + (!string.IsNullOrEmpty(Author.Name)
            ? $" by {Author.Name}"
            : string.Empty) + ")";

        private string GetFormattedDefine()
        {
            if (string.IsNullOrEmpty(_define))
            {
                _define = Package.Replace('.', '_');
            }
            
            _define = _define.ToUpper();
            
            if (!_define.StartsWith("KDBG__"))
            {
                _define = $"KDBG__{_define}";
            }
            
            return _define;
        }

        [Serializable]
        [JSONObject(ObjectOptions.IgnoreUnknownKey)]
        public readonly struct AuthorInfo
        {
            public string Name { get; }
            public string Email { get; }
            public string Url { get; }
            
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