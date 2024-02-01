using System;
using System.Collections.Generic;
using System.Linq;

// ReSharper disable UnassignedReadonlyField
// ReSharper disable InconsistentNaming
namespace KDebugger.Editor.PackageManager
{
    [Serializable]
    public class RegistryInfo
    {
        public readonly string name;
        public readonly RepositoryInfo repository;
    }
    
    [Serializable]
    public class RepositoryInfo
    {
        public readonly string type;
        public readonly string urlTemplate;
        public readonly Dictionary<string, string> header;
        public readonly Dictionary<string, string> args;
        
        public string Url => FormatTemplate(urlTemplate);
                
        public string FormatTemplate(string input)
        {
            return args.Aggregate(input, (current, arg) 
                => current.Replace($"{{{arg.Key}}}", arg.Value));
        }
    }
    
    [Serializable]
    public class RegistryCollection : List<RegistryInfo>
    {
        public RegistryInfo GetRegistryByName(string name)
        {
            return this.FirstOrDefault(t => t.name == name);
        }
        
        public RepositoryInfo GetRepositoryByName(string name)
        {
            return this.FirstOrDefault(t => t.name == name).repository;
        }
    }
}