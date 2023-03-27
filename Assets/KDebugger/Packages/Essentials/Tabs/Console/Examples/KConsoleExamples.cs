using System;
using System.Collections.Generic;
using System.Diagnostics;
using KDebugger.Packages.Essentials.Tabs.Commands;
using KDebugger.Packages.Essentials.Tabs.Commands.View.Commands;
using Debug = UnityEngine.Debug;
using Random = UnityEngine.Random;

namespace KDebugger.Packages.Essentials.Tabs.Console.Examples
{
    public sealed class KConsoleExamples : KExample
    {
        private const string ConsoleGroup = "Example - Console";
        private const int ConsoleSortOrder = 1000;
        
        private static readonly string[] Sample = 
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
        
        public override void Initialize()
        {
            if (!KDebug.DebugPanel.TabController.HasTabControl("kdebugger.commands")) return;

            var cmdTestConsole =
                KCmdEntry.FromMethod("Test Console", this, nameof(Cmd_TestConsole), ConsoleGroup, ConsoleSortOrder);
            
            var cmdTestLongMessage =
                KCmdEntry.FromMethod("Test Long Message", Cmd_TestLongMessage, ConsoleGroup, ConsoleSortOrder);

            var cmdLogInfo =
                KCmdEntry.FromMethod("Log Info", Cmd_LogInfo, ConsoleGroup, ConsoleSortOrder);
            
            var cmdLogWarning =
                KCmdEntry.FromMethod("Log Warning", Cmd_LogWarning, ConsoleGroup, ConsoleSortOrder);
            
            var cmdLogError =
                KCmdEntry.FromMethod("Log Error", Cmd_LogError, ConsoleGroup, ConsoleSortOrder);
            
            var cmdRichText =
                KCmdEntry.FromMethod("Test Rich Text", Cmd_TestRichText, ConsoleGroup, ConsoleSortOrder);
            
            var cmdThrowException =
                KCmdEntry.FromMethod("Throw Exception", Cmd_ThrowException, ConsoleGroup, ConsoleSortOrder);

            KDebug.Tabs.GetCommands().AddCmd(cmdTestConsole);
            KDebug.Tabs.GetCommands().AddCmd(cmdTestLongMessage);
            KDebug.Tabs.GetCommands().AddCmd(cmdLogInfo);
            KDebug.Tabs.GetCommands().AddCmd(cmdLogWarning);
            KDebug.Tabs.GetCommands().AddCmd(cmdLogError);
            KDebug.Tabs.GetCommands().AddCmd(cmdRichText);
            KDebug.Tabs.GetCommands().AddCmd(cmdThrowException);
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
                var sample = Sample[Random.Range(0, Sample.Length)];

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

            Debug.Log($"[KDebugger][Example][Console] Posted {testQuantity} log messages in {stopwatch.Elapsed.TotalSeconds} seconds");
        }

        public void Cmd_TestLongMessage()
        {
            var l = Sample[0];

            for (var i = 0; i < 2; ++i)
            {
                l += l;
            }

            var s = l;

            for (var i = 0; i < 15; ++i)
            {
                s = s + "\n" + l;
            }

            Debug.Log(s);
        }

        public void Cmd_LogInfo()
        {
            Debug.Log("[KDebugger][Example][Console] Example Log Info");
        }

        public void Cmd_LogWarning()
        {
            Debug.LogWarning("[KDebugger][Example][Console] Example Log Warning");
        }

        public void Cmd_LogError()
        {
            Debug.LogError("[KDebugger][Example][Console] Example Log Error");
        }

        public void Cmd_TestRichText()
        {
            Debug.Log("[KDebugger][Example][Console] <b>Example</b> <color=orange>Rich</color> <color=yellow>text</color> <b><i>usage</i></b> in console");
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