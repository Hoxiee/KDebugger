using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build;

namespace NiDebugger.Editor
{
    internal static partial class NiDebugEditor
    {
        public static class Compiler
        {
            private static readonly Regex _defineRegex = new(@"-define:([\w_]*)", RegexOptions.Compiled | RegexOptions.Singleline);

            internal static void Recompile()
            {
                AssetDatabase.ImportAsset(NiEditorSettings.References.RootAsmdef.Path, ImportAssetOptions.ForceUpdate);
            }

            #region Compiler defines

            public static void AddDefine(string define)
            {
                foreach (var buildTarget in GetBuildTargets())
                {
                    var defines = PlayerSettings.GetScriptingDefineSymbols(buildTarget).Split(';').ToList();

                    if (!defines.Any(d => string.Equals(define, d, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        defines.Add(define);

                        var definesString = string.Join(";", defines.ToArray());
                        
                        PlayerSettings.SetScriptingDefineSymbols(buildTarget, definesString);
                    }
                }
            }

            public static void RemoveDefine(string define)
            {
                foreach (var buildTarget in GetBuildTargets())
                {
                    var defines = PlayerSettings.GetScriptingDefineSymbols(buildTarget).Split(';').ToList();

                    if (defines.Any(d => string.Equals(define, d, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        defines.RemoveAt(defines.IndexOf(define));

                        var definesString = string.Join(";", defines.ToArray());
                        
                        PlayerSettings.SetScriptingDefineSymbols(buildTarget, definesString);
                    }
                }
            }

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
                var input = File.ReadAllText(NiEditorSettings.References.CscRsp.Path);
                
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

                File.WriteAllText(NiEditorSettings.References.CscRsp.Path, content.ToString());

                if (assetDatabaseRefresh)
                {
                    AssetDatabase.Refresh();
                }
            }

            #endregion
        }
    }
}