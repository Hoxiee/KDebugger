using System;
using System.Collections.Generic;

// ReSharper disable UnassignedReadonlyField
// ReSharper disable InconsistentNaming
namespace KDebugger.Editor.PackageManager
{
    [Serializable]
    public class KDebuggerModule
    {
        public string package;
        public string displayName;
        public string version;
        public string define;
        public string description;
        public Dictionary<string, string> dependencies;
        public AuthorInfo author;
        public Dictionary<string, string> links = new Dictionary<string, string>();

        public override string ToString() => $"{displayName} ({package}@{version}" + (!string.IsNullOrEmpty(author.name)
            ? $" by {author.name}"
            : string.Empty) + ")";

        [Serializable]
        public class AuthorInfo
        {
            public string name;
            public string email;
            public string url;
            
            internal AuthorInfo(string name)
            {
                this.name = name;
            }
        }

        internal KDebuggerModule(string package, string displayName, string version, string define)
        {
            this.package = package;
            this.displayName = displayName;
            this.version = version;
            this.define = define;
        }
    }

    [Serializable]
    public class ModuleCollection : List<KDebuggerModule>
    {
    }
}