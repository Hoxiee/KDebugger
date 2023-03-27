using System.Collections;
using System.Linq;
using KDebugger.Packages.Essentials.Tabs.Commands.View.Commands;
using UnityEngine;

namespace KDebugger.Packages.Essentials.Tabs.Commands.Examples
{
    public sealed class KActionCmdExamples : KExample
    {
        private const string MethodsGroup = "Example - Methods";
        private const int MethodsSortOrder = 998;
        
        private KCmdEntry _cmdEntryStartStopCoroutine;

        private bool _coroutineIsRunning;
        private Coroutine _runningRoutine;
        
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
            
            _cmdEntryStartStopCoroutine = 
                KCmdEntry.FromMethod("Start Coroutine", Cmd_StartStopCoroutine, MethodsGroup, MethodsSortOrder);
            
            KDebug.Tabs.GetCommands().AddCmd(cmdAction);
            KDebug.Tabs.GetCommands().AddCmd(cmdMethodPrivate);
            KDebug.Tabs.GetCommands().AddCmd(cmdMethodPrivateStatic);
            KDebug.Tabs.GetCommands().AddCmd(cmdMethodPublic);
            KDebug.Tabs.GetCommands().AddCmd(cmdMethodPublicStatic);
            KDebug.Tabs.GetCommands().AddCmd(methodReturnsValue);
            KDebug.Tabs.GetCommands().AddCmd(cmdMethodAcceptParams);
            KDebug.Tabs.GetCommands().AddCmd(_cmdEntryStartStopCoroutine);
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
                                 $"[text=\"{text}\", separator=\"{separator}\", repeatCount={repeatCount}]");
            }
        }

        private void Cmd_StartStopCoroutine()
        {
            string cmdTitle;
            
            if (!_coroutineIsRunning)
            {
                Debug.LogWarning($"[KDebugger][Example][Commands] Coroutine Started");

                _runningRoutine = StartCoroutine(Cmd_Coroutine());
                _coroutineIsRunning = true;

                cmdTitle = "Stop Coroutine";
            }
            else
            {
                Debug.LogWarning($"[KDebugger][Example][Commands] Coroutine Stopped");

                StopCoroutine(_runningRoutine);

                _runningRoutine = null;
                _coroutineIsRunning = false;

                cmdTitle = "Start Coroutine";
            }
            
            KDebug.Tabs.GetCommands().RenameCmd(_cmdEntryStartStopCoroutine, cmdTitle);
        }

        private IEnumerator Cmd_Coroutine()
        {
            uint seconds = 0;

            while (true)
            {
                Debug.Log($"[KDebugger][Example][Commands] Coroutine running {seconds} seconds");

                seconds++;

                yield return new WaitForSeconds(1f);

                if (seconds >= 10)
                {
                    Cmd_StartStopCoroutine();
                    
                    yield break;
                }
            }
        }
    }
}