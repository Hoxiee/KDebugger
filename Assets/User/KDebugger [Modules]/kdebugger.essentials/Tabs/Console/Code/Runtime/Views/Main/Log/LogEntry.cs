using UnityEngine;

namespace KDebugger.Tabs.Console.Views.Main.Log
{
    public sealed class LogEntry
    {
        public readonly LogType LogType;
        public readonly string Message;
        public readonly string StackTrace;
        
        public int Count { get; private set; }
        
        public LogEntry(LogType logType, string message, string stackTrace, int count = 1)
        {
            LogType = logType;
            Message = message;
            StackTrace = stackTrace;
            Count = count > 1 ? count : 1;
        }

        public void Increase(int amount = 1) => Count += amount;
        public void Decrease(int amount = 1) => Count -= amount;

        public void Reset() => Count = 1;
    }
}