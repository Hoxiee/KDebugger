using System.Linq;
using Kato.KDebugger.Runtime;
using UnityEngine;

namespace Kato.KDebugger.Tabs.Commands.Examples
{
    public sealed class KActionsCmdExamples : KExample
    {
        private const string MethodsCategory = "Example Methods";
        private const int MethodsSortOrder = 998;
        
        public override void Initialize()
        {
            var cmdAction = 
                KCmdEntry.FromMethod("Action", () => Debug.LogWarning("[KDebugger][Example] Action"), MethodsCategory, MethodsSortOrder);
            var cmdMethodPrivate = 
                KCmdEntry.FromMethod("Private Method", Cmd_PrivateMethod, MethodsCategory, MethodsSortOrder);
            var cmdMethodPrivateStatic = 
                KCmdEntry.FromMethod("Private Static Method", Cmd_PrivateStaticMethod, MethodsCategory, MethodsSortOrder);
            var cmdMethodPublic =
                KCmdEntry.FromMethod("Public Method", Cmd_PublicMethod, MethodsCategory, MethodsSortOrder);
            var cmdMethodPublicStatic =
                KCmdEntry.FromMethod("Public Static Method", Cmd_PublicStaticMethod, MethodsCategory, MethodsSortOrder);
            var methodReturnsValue =
                KCmdEntry.FromMethod("Method Returns Value", this, nameof(Cmd_MethodReturnsValue), MethodsCategory, MethodsSortOrder);
            var cmdMethodAcceptParams =
                KCmdEntry.FromMethod("Method Accept Params", this, nameof(Cmd_MethodAcceptsParams), MethodsCategory, MethodsSortOrder);
            
            KDebug.Instance.Commands().AddCmdEntry(cmdAction);
            KDebug.Instance.Commands().AddCmdEntry(cmdMethodPrivate);
            KDebug.Instance.Commands().AddCmdEntry(cmdMethodPrivateStatic);
            KDebug.Instance.Commands().AddCmdEntry(cmdMethodPublic);
            KDebug.Instance.Commands().AddCmdEntry(cmdMethodPublicStatic);
            KDebug.Instance.Commands().AddCmdEntry(methodReturnsValue);
            KDebug.Instance.Commands().AddCmdEntry(cmdMethodAcceptParams);
        }
        
        private void Cmd_PrivateMethod()
        {
            Debug.LogWarning($"[KDebugger][Example] Private Method");
        }

        private static void Cmd_PrivateStaticMethod()
        {
            Debug.LogWarning($"[KDebugger][Example] Private Static Method");
        }

        public void Cmd_PublicMethod()
        {
            Debug.LogWarning($"[KDebugger][Example] Public Method");
        }

        public static void Cmd_PublicStaticMethod()
        {
            Debug.LogWarning($"[KDebugger][Example] Public Static Test Method");
        }

        private string Cmd_MethodReturnsValue()
        {
            return "Some value returned";
        }

        public void Cmd_MethodAcceptsParams(string text, string separator, int repeatCount = 2, bool repeat = true)
        {
            if (repeat)
            {
                Debug.LogWarning($"[KDebugger][Example] Method accepts parameters: " +
                                 $"{string.Join(separator, Enumerable.Repeat(text, repeatCount))}");
            }
            else
            {
                Debug.LogWarning($"[KDebugger][Example] Method accepts parameters: " +
                                 $"[text={text}, separator={separator}, repeatCount={repeatCount}]");
            }
        }
    }
}