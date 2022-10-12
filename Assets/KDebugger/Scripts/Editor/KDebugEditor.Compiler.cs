using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;

namespace KDebugger.Editor
{
    public static partial class KDebugEditor
    {
        private static void Recompile()
        {
            AssetDatabase.ImportAsset(RootAssembly, ImportAssetOptions.ForceUpdate);
        }
        
        private static void AddDefine(string define)
        {
            foreach (var group in GetBuildTargetGroups())
            {
                var defines = PlayerSettings.GetScriptingDefineSymbolsForGroup(group).Split(';').ToList();

                if (!defines.Any(d => string.Equals(define, d, StringComparison.InvariantCultureIgnoreCase)))
                {
                    defines.Add(define);
                        
                    PlayerSettings.SetScriptingDefineSymbolsForGroup(group, string.Join(";", defines.ToArray()));
                }
            }
        }

        private static void RemoveDefine(string define)
        {
            foreach (var group in GetBuildTargetGroups())
            {
                var defines = PlayerSettings.GetScriptingDefineSymbolsForGroup(group).Split(';').ToList();

                if (defines.Any(d => string.Equals(define, d, StringComparison.InvariantCultureIgnoreCase)))
                {
                    defines.RemoveAt(defines.IndexOf(define));
                    
                    PlayerSettings.SetScriptingDefineSymbolsForGroup(group, string.Join(";", defines.ToArray()));
                }
            }
        }

        private static IEnumerable<BuildTargetGroup> GetBuildTargetGroups()
        {
            var type = typeof(BuildTargetGroup);
            var names = Enum.GetNames(type);
            var values = Enum.GetValues(type);

            for (var i = 0; i < names.Length; i++)
            {
                var value = (BuildTargetGroup) values.GetValue(i);
                
                if (value == BuildTargetGroup.Unknown) continue;

                var entry = type.GetMember(names[i]).FirstOrDefault(p => p.DeclaringType == type);

                if (entry == null) continue;
                if (entry.GetCustomAttributes(typeof(ObsoleteAttribute), true).Length != 0) continue;

                yield return value;
            }
        }
    }
}