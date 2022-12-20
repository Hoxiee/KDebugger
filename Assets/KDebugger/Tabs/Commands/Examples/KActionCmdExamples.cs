using System.Collections;
using System.Linq;
using KDebugger.Tabs.Commands.View.Commands;
using KDebugger.Tabs.Commands.View.Commands.Cmd.Base;
using UnityEngine;

namespace KDebugger.Tabs.Commands.Examples
{
    public sealed class KActionCmdExamples : KExample
    {
        private const string MethodsGroup = "Example - Methods";
        private const int MethodsSortOrder = 998;

        private KCmdEntry _cmdEntryStartCoroutine;
        private KCmdEntry _cmdEntryStopCoroutine;

        private Coroutine _startedRoutine;

        public override void Initialize()
        {
            var cmdAction = 
                KCmdEntry.FromMethod("Action", () => Debug.LogWarning("[KDebugger][Example][Commands] Action"), MethodsGroup, MethodsSortOrder);
            
            var cmdMethodPrivate = 
                KCmdEntry.FromMethod("Private Method", Cmd_PrivateMethod, MethodsGroup, MethodsSortOrder);
            
            var cmdMethodPrivateStatic = 
                KCmdEntry.FromMethod("Private Static Method", Cmd_PrivateStaticMethod, MethodsGroup, MethodsSortOrder);
            
            var cmdMethodPublic =
                KCmdEntry.FromMethod("Public Method", Cmd_PublicMethod, MethodsGroup, MethodsSortOrder);
            
            var cmdMethodPublicStatic =
                KCmdEntry.FromMethod("Public Static Method", Cmd_PublicStaticMethod, MethodsGroup, MethodsSortOrder);
            
            var methodReturnsValue =
                KCmdEntry.FromMethod("Method Returns Value", this, nameof(Cmd_MethodReturnsValue), MethodsGroup, MethodsSortOrder);
            
            var cmdMethodAcceptParams =
                KCmdEntry.FromMethod("Method Accept Params", this, nameof(Cmd_MethodAcceptsParams), MethodsGroup, MethodsSortOrder);
            
            _cmdEntryStartCoroutine =
                KCmdEntry.FromMethod("Start Coroutine", Cmd_StartCoroutine, MethodsGroup, MethodsSortOrder);
            
            _cmdEntryStopCoroutine =
                KCmdEntry.FromMethod("Stop Coroutine", Cmd_StopCoroutine, MethodsGroup, MethodsSortOrder);
            
            KDebug.Tabs.GetCommands().AddCmdEntry(cmdAction);
            KDebug.Tabs.GetCommands().AddCmdEntry(cmdMethodPrivate);
            KDebug.Tabs.GetCommands().AddCmdEntry(cmdMethodPrivateStatic);
            KDebug.Tabs.GetCommands().AddCmdEntry(cmdMethodPublic);
            KDebug.Tabs.GetCommands().AddCmdEntry(cmdMethodPublicStatic);
            KDebug.Tabs.GetCommands().AddCmdEntry(methodReturnsValue);
            KDebug.Tabs.GetCommands().AddCmdEntry(cmdMethodAcceptParams);
            KDebug.Tabs.GetCommands().AddCmdEntry(_cmdEntryStartCoroutine);
        }

        private void Cmd_PrivateMethod()
        {
            Debug.LogWarning($"[KDebugger][Example][Commands] Private Method");
        }

        private static void Cmd_PrivateStaticMethod()
        {
            Debug.LogWarning($"[KDebugger][Example][Commands] Private Static Method");
        }

        public void Cmd_PublicMethod()
        {
            Debug.LogWarning($"[KDebugger][Example][Commands] Public Method");
        }

        public static void Cmd_PublicStaticMethod()
        {
            Debug.LogWarning($"[KDebugger][Example][Commands] Public Static Method");
        }

        private string Cmd_MethodReturnsValue()
        {
            return "Example of a method that returns some value";
        }

        public void Cmd_MethodAcceptsParams(string text, string separator, int repeatCount = 2, bool repeat = true)
        {
            if (repeat)
            {
                Debug.LogWarning($"[KDebugger][Example][Commands] Method accepts parameters: " +
                                 $"{string.Join(separator, Enumerable.Repeat(text, repeatCount))}");
            }
            else
            {
                Debug.LogWarning($"[KDebugger][Example][Commands] Method accepts parameters: " +
                                 $"[text={text}, separator={separator}, repeatCount={repeatCount}]");
            }
        }

        private void Cmd_StartCoroutine()
        {
            Debug.LogWarning($"[KDebugger][Example][Commands] Coroutine Started");

            _startedRoutine = StartCoroutine(Cmd_Coroutine());

            KDebug.Tabs.GetCommands().ReplaceCmdEntry(_cmdEntryStartCoroutine, _cmdEntryStopCoroutine);
        }

        private void Cmd_StopCoroutine()
        {
            Debug.LogWarning($"[KDebugger][Example][Commands] Coroutine Stopped");

            StopCoroutine(_startedRoutine);

            _startedRoutine = null;

            KDebug.Tabs.GetCommands().ReplaceCmdEntry(_cmdEntryStopCoroutine, _cmdEntryStartCoroutine);
        }

        private IEnumerator Cmd_Coroutine()
        {
            uint seconds = 0;

            while (true)
            {
                Debug.Log($"[KDebugger][Example][Commands] Coroutine running {seconds} seconds");

                seconds++;

                yield return new WaitForSeconds(1f);

                if (seconds >= 1000)
                {
                    Cmd_StopCoroutine();
                    
                    yield break;
                }
            }
        }
    }
}