using System.Collections;
using System.Linq;
using KDebugger.Core;
using UnityEngine;

// ReSharper disable once CheckNamespace
namespace KDebugger.Tabs.Examples
{
    internal sealed class ActionCmdExample : KExample
    {
        private const string GROUP = "Example - Methods";
        private const int SORT_ORDER = 998;
        
        private static readonly string[] _logCategories = { "Example", "Commands" };

        private bool _coroutineIsRunning;
        private Coroutine _runningCoroutine;
        
        private DebugCmdData _cmdAction;
        private DebugCmdData _cmdMethodPrivate;
        private DebugCmdData _cmdMethodPrivateStatic;
        private DebugCmdData _cmdMethodPublic;
        private DebugCmdData _cmdMethodPublicStatic;
        private DebugCmdData _methodReturnsValue;
        private DebugCmdData _cmdMethodAcceptParams;
        private DebugCmdData _cmdStartStopCoroutine;

                public override void Setup()
        {
            _cmdAction = DebugCmdData.FromMethod("Action", 
                () => KDebug.LogWarning("Action", "Example", "Commands"), 
                GROUP, SORT_ORDER);
            
            _cmdMethodPrivate = DebugCmdData.FromMethod("Private Method", Cmd_PrivateMethod, GROUP, 
                SORT_ORDER);
            
            _cmdMethodPrivateStatic = DebugCmdData.FromMethod("Private Static Method", Cmd_PrivateStaticMethod, GROUP, 
                SORT_ORDER);
            
            _cmdMethodPublic = DebugCmdData.FromMethod("Public Method", Cmd_PublicMethod, GROUP, 
                SORT_ORDER);
            
            _cmdMethodPublicStatic = DebugCmdData.FromMethod("Public Static Method", Cmd_PublicStaticMethod, GROUP, 
                SORT_ORDER);
            
            _methodReturnsValue = DebugCmdData.FromMethod("Method Returns Value", this, nameof(Cmd_MethodReturnsValue), GROUP, 
                SORT_ORDER);
            
            _cmdMethodAcceptParams = DebugCmdData.FromMethod("Method Accept Params", this, nameof(Cmd_MethodAcceptsParams), GROUP, 
                SORT_ORDER);
            
            _cmdStartStopCoroutine = DebugCmdData.FromMethod("Start Coroutine", Cmd_StartStopCoroutine, GROUP, 
                SORT_ORDER);
            
            KDebug.Tabs.Commands.Cmd.Add(_cmdAction);
            KDebug.Tabs.Commands.Cmd.Add(_cmdMethodPrivate);
            KDebug.Tabs.Commands.Cmd.Add(_cmdMethodPrivateStatic);
            KDebug.Tabs.Commands.Cmd.Add(_cmdMethodPublic);
            KDebug.Tabs.Commands.Cmd.Add(_cmdMethodPublicStatic);
            KDebug.Tabs.Commands.Cmd.Add(_methodReturnsValue);
            KDebug.Tabs.Commands.Cmd.Add(_cmdMethodAcceptParams);
            KDebug.Tabs.Commands.Cmd.Add(_cmdStartStopCoroutine);
        }
        
        public override void Dispose()
        {
            KDebug.Tabs.Commands.Groups.Remove(GROUP);
        }

        private void Cmd_PrivateMethod()
        {
            KDebug.LogWarning("Private Method", _logCategories);
        }
        
        private static void Cmd_PrivateStaticMethod()
        {
            KDebug.LogWarning($"Private Static Method", _logCategories);
        }

        public void Cmd_PublicMethod()
        {
            KDebug.LogWarning($"Public Method", _logCategories);
        }

        public static void Cmd_PublicStaticMethod()
        {
            KDebug.LogWarning($"Public Static Method", _logCategories);
        }

        private string Cmd_MethodReturnsValue()
        {
            return "Example of a method that returns some value";
        }

        public void Cmd_MethodAcceptsParams(string text, string separator, int repeatCount = 2, bool repeat = true)
        {
            if (repeat)
            {
                var @params = string.Join(separator, Enumerable.Repeat(text, repeatCount));
                
                KDebug.LogWarning($"Method accepts parameters: {@params}", _logCategories);
            }
            else
            {
                KDebug.LogWarning(
                    $"Method accepts parameters: [text=\"{text}\", separator=\"{separator}\", repeatCount={repeatCount}]");
            }
        }

        private void Cmd_StartStopCoroutine()
        {
            string cmdTitle;
            
            if (!_coroutineIsRunning)
            {
                KDebug.LogWarning($"Coroutine Started", _logCategories);

                _runningCoroutine = StartCoroutine(Cmd_Coroutine());
                _coroutineIsRunning = true;

                cmdTitle = "Stop Coroutine";
            }
            else
            {
                KDebug.LogWarning($"Coroutine Stopped", _logCategories);

                StopCoroutine(_runningCoroutine);

                _runningCoroutine = null;
                _coroutineIsRunning = false;

                cmdTitle = "Start Coroutine";
            }
            
            KDebug.Tabs.Commands.Cmd.Rename(_cmdStartStopCoroutine, cmdTitle);
        }

        private IEnumerator Cmd_Coroutine()
        {
            uint seconds = 0;

            while (true)
            {
                KDebug.Log($"Coroutine running {seconds} seconds", _logCategories);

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