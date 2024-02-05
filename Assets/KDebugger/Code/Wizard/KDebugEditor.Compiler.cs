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
            
            public static bool HasDefine(string define)
            {
                // TODO: Remove obsolete code
#pragma warning disable CS0618 // Type or member is obsolete
                PlayerSettings.GetScriptingDefineSymbolsForGroup(
                    BuildPipeline.GetBuildTargetGroup(EditorUserBuildSettings.activeBuildTarget), 
                    out var defines);
#pragma warning restore CS0618 // Type or member is obsolete
                
                return defines.Any(d => string.Equals(define, d, StringComparison.CurrentCultureIgnoreCase));
            }

#if UNITY_2021_2_OR_NEWER
            private static IEnumerable<NamedBuildTarget> GetBuildTargets()
            {
                var type = typeof(NamedBuildTarget);
                var names = Enum.GetNames(type);
                var values = Enum.GetValues(type);

                for (var i = 0; i < names.Length; i++)
                {
                    var value = (NamedBuildTarget)values.GetValue(i);

                    if (value == NamedBuildTarget.Unknown) continue;

                    var entry = type.GetMember(names[i]).FirstOrDefault(p => p.DeclaringType == type);

                    if (entry == null) continue;
                    if (entry.GetCustomAttributes(typeof(ObsoleteAttribute), true).Length != 0) continue;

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

            public static bool AddDefineToCscRsp(string define)
            {
                var defines = ReadDefinesFromCscRsp();

                if (defines.Contains(define))
                {
                    return false;
                }

                Array.Resize(ref defines, defines.Length + 1);

                defines[defines.Length - 1] = define;

                Array.Sort(defines);

                WriteDefinesToCscRsp(defines);

                return true;
            }

            public static bool RemoveDefineFromCscRsp(string define)
            {
                var defines = ReadDefinesFromCscRsp();

                if (defines.Contains(define))
                {
                    return false;
                }

                var index = Array.IndexOf(defines, define);

                Array.Clear(defines, index, 1);
                Array.Sort(defines);

                WriteDefinesToCscRsp(defines);

                return true;
            }
            
            private static string[] ReadDefinesFromCscRsp()
            {
                var input = File.ReadAllText(KDebugEditorData.Refs.CscRsp.AbsPath);
                
                var matches = _defineRegex.Matches(input);
                
                var result = new string[matches.Count];
                for (var i = 0; i < matches.Count; i++)
                {
                    result[i] = matches[i].Groups[1].Value;
                }

                return result;
            }
            
            private static void WriteDefinesToCscRsp(string[] defines)
            {
                var content = new StringBuilder();

                foreach (var def in defines)
                {
                    content.AppendFormat("-define:{0}\n", def.ToUpper());
                }

                File.WriteAllText(KDebugEditorData.Refs.CscRsp.AbsPath, content.ToString());

                AssetDatabase.Refresh();
            }

            #endregion
        }
    }
}