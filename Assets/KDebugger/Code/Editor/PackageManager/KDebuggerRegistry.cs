using System;
using System.Collections.Generic;
using System.Linq;

namespace KDebugger.Editor.PackageManager
{
    [Serializable]
    public readonly struct RegistryInfo
    {
        public readonly string Name;
        public readonly RepositoryInfo Repository;
    }
    
    [Serializable]
    public readonly struct RepositoryInfo
    {
        public readonly string Type;
        public readonly string UrlTemplate;
        public readonly Dictionary<string, string> Header;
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