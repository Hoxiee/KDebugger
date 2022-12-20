using System;
using System.Diagnostics;
using KDebugger.Tabs.Commands;
using KDebugger.Tabs.Commands.View.Commands;
using KDebugger.Tabs.Commands.View.Commands.Cmd.Base;
using Debug = UnityEngine.Debug;
using Random = UnityEngine.Random;

namespace KDebugger.Tabs.Console.Examples
{
    public sealed class KConsoleExamples : KExample
    {
        private const string ConsoleGroup = "Example - Console";
        private const int ConsoleSortOrder = 1000;
        
        private static readonly string[] SampleLogs = 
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

            KDebug.Tabs.GetCommands().AddCmdEntry(cmdTestConsole);
            KDebug.Tabs.GetCommands().AddCmdEntry(cmdTestLongMessage);
            KDebug.Tabs.GetCommands().AddCmdEntry(cmdLogInfo);
            KDebug.Tabs.GetCommands().AddCmdEntry(cmdLogWarning);
            KDebug.Tabs.GetCommands().AddCmdEntry(cmdLogError);
            KDebug.Tabs.GetCommands().AddCmdEntry(cmdRichText);
            KDebug.Tabs.GetCommands().AddCmdEntry(cmdThrowException);
        }

        private void Cmd_TestConsole(uint testQuantity = 200, bool log = true, bool warning = true, bool error = true)
        {
            var stopwatch = new Stopwatch();

            stopwatch.Start();
            for (var i = 0; i < testQuantity; i++)
            {
                var sample = SampleLogs[Random.Range(0, SampleLogs.Length)];

                var mode = Random.Range(0, 3);

                switch (mode)
                {
                    case 0:
                        Debug.Log(sample);
                        break;
                    case 1:
                        Debug.LogWarning(sample);
                        break;
                    case 2:
                        Debug.LogError(sample);
                        break;
                }
            }
            stopwatch.Stop();

            Debug.Log($"[KDebugger][Example][Console] Posted {testQuantity} log messages in {stopwatch.Elapsed.TotalSeconds} seconds");
        }

        public void Cmd_TestLongMessage()
        {
            var l = SampleLogs[0];

            for (var i = 0; i < 2; ++i)
            {
                l += l;
            }

            var s = l;

            for (var i = 0; i < 13; ++i)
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
    }
}