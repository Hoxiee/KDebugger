using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;

#if UNITY_2021_2_OR_NEWER
using UnityEditor.Build;
#endif

namespace KDebugger.Editor
{
    public static partial class KDebugEditor
    {
        private static void Recompile()
        {
            AssetDatabase.ImportAsset(KDebugEditorConst.RootAsmdef, ImportAssetOptions.ForceUpdate);
        }
        
        public static void AddDefine(string define)
        {
            foreach (var buildTarget in GetBuildTargets())
            {
                var defines =
#if UNITY_2021_2_OR_NEWER
                    PlayerSettings.GetScriptingDefineSymbols(buildTarget).Split(';').ToList();
#else
                    PlayerSettings.GetScriptingDefineSymbolsForGroup(buildTarget).Split(';').ToList();
#endif

                if (!defines.Any(d => string.Equals(define, d, StringComparison.InvariantCultureIgnoreCase)))
                {
                    defines.Add(define);

                    var definesString = string.Join(";", defines.ToArray());
                    
#if UNITY_2021_2_OR_NEWER
                    PlayerSettings.SetScriptingDefineSymbols(buildTarget, definesString);
#else
                    PlayerSettings.SetScriptingDefineSymbolsForGroup(buildTarget, definesString);
#endif
                        
                }
            }
        }

        public static void RemoveDefine(string define)
        {
            foreach (var buildTarget in GetBuildTargets())
            {
                var defines =
#if UNITY_2021_2_OR_NEWER
                    PlayerSettings.GetScriptingDefineSymbols(buildTarget).Split(';').ToList();
#else
                    PlayerSettings.GetScriptingDefineSymbolsForGroup(buildTarget).Split(';').ToList();
#endif
                
                if (defines.Any(d => string.Equals(define, d, StringComparison.InvariantCultureIgnoreCase)))
                {
                    defines.RemoveAt(defines.IndexOf(define));
                    
                    var definesString = string.Join(";", defines.ToArray());
                    
#if UNITY_2021_2_OR_NEWER
                    PlayerSettings.SetScriptingDefineSymbols(buildTarget, definesString);
#else
                    PlayerSettings.SetScriptingDefineSymbolsForGroup(buildTarget, definesString);
#endif
                }
            }
        }

#if UNITY_2021_2_OR_NEWER
        private static IEnumerable<NamedBuildTarget> GetBuildTargets()
        {
            var type = typeof(NamedBuildTarget);
            var names = Enum.GetNames(type);
            var values = Enum.GetValues(type);

            for (var i = 0; i < names.Length; i++)
            {
                var value = (NamedBuildTarget) values.GetValue(i);
                
                if (value == NamedBuildTarget.Unknown) continue;

                var entry = type.GetMember(names[i]).FirstOrDefault(p => p.DeclaringType == type);

                if (entry == null) continue;
                if (entry.GetCustomAttributes(typeof(ObsoleteAttribute), true).Length != 0) continue;

                yield return value;
            }
        }
#else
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
#endif
    }
}