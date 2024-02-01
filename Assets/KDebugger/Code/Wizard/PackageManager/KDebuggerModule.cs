using System;
using System.Collections.Generic;

// ReSharper disable UnassignedReadonlyField
// ReSharper disable InconsistentNaming
namespace KDebugger.Editor.PackageManager
{
    [Serializable]
    public class KDebuggerModule
    {
        public readonly string package;
        public readonly string displayName;
        public readonly string version;
        public readonly string define;
        public readonly string description;
        public readonly Dictionary<string, string> dependencies;
        public readonly AuthorInfo author;
        public readonly Dictionary<string, string> links;
        
        public override string ToString() => $"{displayName} ({package}@{version}" + (!string.IsNullOrEmpty(author.name) 
            ? $" by {author.name}" 
            : string.Empty) + ")";
        
        [Serializable]
        public class AuthorInfo
        {
            public readonly string name;
            public readonly string email;
            public readonly string url;

            internal AuthorInfo(string name, string email, string url)
            {
                this.name = name;
                this.email = email;
                this.url = url;
            }
        }

        internal KDebuggerModule(string package, string displayName, string version, string define, string description, 
            Dictionary<string, string> dependencies, AuthorInfo author, Dictionary<string, string> links)
        {
            this.package = package;
            this.displayName = displayName;
            this.version = version;
            this.define = define;
            this.description = description;
            this.dependencies = dependencies;
            this.author = author;
            this.links = links;
        }
    }

    [Serializable]
    public class ModuleCollection : List<KDebuggerModule>
    {
    }
}