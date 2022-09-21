using UnityEngine;

namespace Kato.KDebugger.Tabs.Console
{
    public readonly struct KLogEntry
    {
        public readonly LogType LogType;
        public readonly string Message;
        public readonly string StackTrace;

        public KLogEntry(LogType logType, string message, string stackTrace)
        {
            LogType = logType;
            Message = message;
            StackTrace = stackTrace;
        }
    }
}