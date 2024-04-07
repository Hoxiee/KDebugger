#undef UNITY_2021_2_OR_NEWER
#pragma warning disable CS0618 // Type or member is obsolete

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build;

namespace KDebugger.Editor
{
    public static partial class KDebugEditor 
    {
        public static class Compiler
        {
            public const string COMPILER_DEFINE = "KDEBUGGER";
            public const string COMPILER_DEV_MODE_DEFINE = "KDEBUGGER_DEV";
            public const string COMPILER_PLUGINS_ENABLED_DEFINE = "KDEBUGGER_PLUGINS_ENABLED";

            private static readonly Regex _defineRegex = new Regex(@"-define:([\w_]*)",
                RegexOptions.Compiled | RegexOptions.Singleline);

            internal static void Recompile()
            {
                AssetDatabase.ImportAsset(KDebugEditorData.Refs.RootAsmdef.Path, ImportAssetOptions.ForceUpdate);
            }

            #region Compiler defines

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
                var type = typeof(BuildTargetGroup);
                var values = Enum.GetValues(type);

                for (var i = 0; i < values.Length; i++)
                {
                    var value = NamedBuildTarget.FromBuildTargetGroup((BuildTargetGroup)values.GetValue(i));

                    if (value == NamedBuildTarget.Unknown) continue;
                    
                    yield return value;
                }
            }
#else
            private static IEnumerable<BuildTargetGroup> GetBuildTargets()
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

            #endregion
            
            #region Csc.rsp defines

            public static bool AddDefineToCscRsp(string define, bool assetDatabaseRefresh = true)
            {
                define = define.ToUpper();
                
                var defines = ReadDefinesFromCscRsp();

                if (defines.Contains(define))
                {
                    return false;
                }

                Array.Resize(ref defines, defines.Length + 1);

                defines[defines.Length - 1] = define;

                WriteDefinesToCscRsp(defines, assetDatabaseRefresh);

                return true;
            }

            public static bool RemoveDefineFromCscRsp(string define, bool assetDatabaseRefresh = true)
            {
                define = define.ToUpper();
                
                var defines = ReadDefinesFromCscRsp();

                if (defines.Contains(define))
                {
                    return false;
                }

                var index = Array.IndexOf(defines, define);

                Array.Clear(defines, index, 1);

                WriteDefinesToCscRsp(defines, assetDatabaseRefresh);

                return true;
            }
            
            internal static string[] ReadDefinesFromCscRsp()
            {
                var input = File.ReadAllText(KDebugEditorData.Refs.CscRsp.AbsPath);
                
                var matches = _defineRegex.Matches(input);
                
                var result = new string[matches.Count];
                for (var i = 0; i < matches.Count; i++)
                {
                    result[i] = matches[i].Groups[1].Value.ToUpper();
                }

                return result;
            }
            
            internal static void WriteDefinesToCscRsp(string[] defines, bool assetDatabaseRefresh = true)
            {
                var content = new StringBuilder();
                
                Array.Sort(defines);

                foreach (var def in defines)
                {
                    content.AppendFormat("-define:{0}\n", def.ToUpper());
                }

                File.WriteAllText(KDebugEditorData.Refs.CscRsp.AbsPath, content.ToString());

                if (assetDatabaseRefresh)
                {
                    AssetDatabase.Refresh();
                }
            }

            #endregion
        }
    }
}