using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using KDebugger.Core;
using KDebugger.Services.Panel;
using Debug = UnityEngine.Debug;
using Random = UnityEngine.Random;

// ReSharper disable once CheckNamespace
namespace KDebugger.Tabs.Examples
{
    internal sealed class ConsoleExample : KExample
    {
        private const string CONSOLE_GROUP = "Example - Console";
        private const int CONSOLE_SORT_ORDER = 1000;
        
        private static readonly string[] _sample = 
        {
            "Lorem ipsum dolor sit amet, consectetur adipiscing elit.",
            "Mauris id mauris interdum tellus luctus posuere.",
            "Donec eget velit nec risus bibendum condimentum ut in velit.",
            "Aenean et augue non eros interdum fringilla.",
            "Nam vulputate justo quis nulla ultricies placerat.",
            "Etiam id libero sed quam elementum suscipit.",
            "Nulla sollicitudin purus nec mauris congue tincidunt.",
            "Nam sit amet neque vestibulum, vehicula lorem sed, ultricies dui.",
            "Aenean a eros fringilla, luctus est et, bibendum lorem.",
            "Integer bibendum metus in lectus finibus sagittis.",
            "Quisque a lacus ac massa interdum sagittis nec id sapien.",
            "Phasellus a ipsum volutpat, lobortis velit eu, consectetur nunc.",
            "Nulla elementum justo malesuada lacus mollis lobortis.",
            "Nullam sodales nisi vitae tortor lacinia, in pulvinar mauris accumsan.",
            "Nullam maximus dolor suscipit magna lobortis, eu finibus felis ornare.",
            "Sed eget nisl ac lorem eleifend fermentum ac quis nunc.",
            "Fusce vitae sapien quis turpis faucibus aliquet sit amet et risus.",
            "Nunc faucibus arcu ut purus fringilla bibendum.",
            "Phasellus pretium justo vel eros facilisis varius.",
            "In efficitur quam dapibus nulla commodo, in aliquam nulla bibendum.",
        };
        
        private static readonly string[] _consoleCategories = { "Example", "Console" };
        
        public override void Setup()
        {
            if (!KDebug.Services.Resolve<IDebugPanel>().Tabs.Has<ConsoleTab>()) return;
            
            // if (!KDebug.DebugPanel.TabController.HasTabControl("kdebugger.commands")) return;
            //
            // var cmdTestConsole =
            //     KCmdEntry.FromMethod("Test Console", this, nameof(Cmd_TestConsole), CONSOLE_GROUP, CONSOLE_SORT_ORDER);
            //
            // var cmdTestLongMessage =
            //     KCmdEntry.FromMethod("Test Long Message", Cmd_TestLongMessage, CONSOLE_GROUP, CONSOLE_SORT_ORDER);
            //
            // var cmdLogInfo =
            //     KCmdEntry.FromMethod("Log Info", Cmd_LogInfo, CONSOLE_GROUP, CONSOLE_SORT_ORDER);
            //
            // var cmdLogWarning =
            //     KCmdEntry.FromMethod("Log Warning", Cmd_LogWarning, CONSOLE_GROUP, CONSOLE_SORT_ORDER);
            //
            // var cmdLogError =
            //     KCmdEntry.FromMethod("Log Error", Cmd_LogError, CONSOLE_GROUP, CONSOLE_SORT_ORDER);
            //
            // var cmdRichText =
            //     KCmdEntry.FromMethod("Test Rich Text", Cmd_TestRichText, CONSOLE_GROUP, CONSOLE_SORT_ORDER);
            //
            // var cmdThrowException =
            //     KCmdEntry.FromMethod("Throw Exception", Cmd_ThrowException, CONSOLE_GROUP, CONSOLE_SORT_ORDER);
            //
            // KDebug.Tabs.GetCommands().AddCmd(cmdTestConsole);
            // KDebug.Tabs.GetCommands().AddCmd(cmdTestLongMessage);
            // KDebug.Tabs.GetCommands().AddCmd(cmdLogInfo);
            // KDebug.Tabs.GetCommands().AddCmd(cmdLogWarning);
            // KDebug.Tabs.GetCommands().AddCmd(cmdLogError);
            // KDebug.Tabs.GetCommands().AddCmd(cmdRichText);
            // KDebug.Tabs.GetCommands().AddCmd(cmdThrowException);
        }
        
        public override void Dispose()
        {
        }

        private void Cmd_TestConsole(uint testQuantity = 200, bool log = true, bool warning = true, bool error = true)
        {
            var stopwatch = new Stopwatch();

            var modeList = new List<LogType>(3);
            
            if (warning) modeList.Add(LogType.Warning);
            if (error) modeList.Add(LogType.Error);
            if (log || modeList.Count == 0) modeList.Add(LogType.Log);

            var modeArray = modeList.ToArray();

            stopwatch.Start();
            for (var i = 0; i < testQuantity; i++)
            {
                var sample = _sample[Random.Range(0, _sample.Length)];

                var mode = modeArray[new System.Random().Next(0, modeArray.Length)];

                switch (mode)
                {
                    case LogType.Log:
                        Debug.Log(sample);
                        break;
                    case LogType.Warning:
                        Debug.LogWarning(sample);
                        break;
                    case LogType.Error:
                        Debug.LogError(sample);
                        break;
                }
            }
            stopwatch.Stop();

            KDebug.Log(string.Format("Posted {0} log messages in {1} seconds", 
                    testQuantity.ToString(),
                    stopwatch.Elapsed.TotalSeconds.ToString(CultureInfo.CurrentCulture)), 
                _consoleCategories);
        }

        public void Cmd_TestLongMessage()
        {
            var l = _sample[0];

            for (var i = 0; i < 2; ++i)
            {
                l += l;
            }

            var s = l;

            for (var i = 0; i < 15; ++i)
            {
                s = s + "\n" + l;
            }

            KDebug.Log(s, _consoleCategories);
        }

        public void Cmd_LogInfo()
        {
            KDebug.Log("Example Log Info", _consoleCategories);
        }

        public void Cmd_LogWarning()
        {
            KDebug.LogWarning("Example Log Warning", _consoleCategories);
        }

        public void Cmd_LogError()
        {
            KDebug.LogError("Example Log Error", _consoleCategories);
        }

        public void Cmd_TestRichText()
        {
            KDebug.Log("<b>Example</b> <color=orange>Rich</color> <color=yellow>text</color> <b><i>usage</i></b> in console", _consoleCategories);
        }

        private void Cmd_ThrowException()
        {
            throw new Exception("[KDebugger][Example][Console] Example exception");
        }
        
        private enum LogType
        {
            Log,
            Warning,
            Error,
        }
    }
}