using System;
using System.Collections.Generic;

namespace KDebugger.Editor.PackageManager
{
    [Serializable]
    public readonly struct KDebuggerModule
    {
        public readonly string Package;
        public readonly string DisplayName;
        public readonly string Version;
        public readonly string Define;
        public readonly string Description;
        public readonly Dictionary<string, string> Dependencies;
        public readonly AuthorInfo Author;
        public readonly Dictionary<string, string> Links;
        
        public override string ToString() => $"{DisplayName} ({Package}@{Version}" + (!string.IsNullOrEmpty(Author.Name) 
            ? $" by {Author.Name}" 
            : string.Empty) + ")";
        
        [Serializable]
        public readonly struct AuthorInfo
        {
            public readonly string Name;
            public readonly string Email;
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