using UnityEngine;

namespace KDebugger.Tabs.Utilities
{
    public static class ConsoleTabUtility
    {
        public static Sprite GetLogIcon(LogType logType)
        {
            switch (logType)
            {
                case LogType.Error:
                case LogType.Assert:
                case LogType.Exception:
                    return KDebug.Tabs.Console.TabSettings.ErrorIcon;
                case LogType.Warning:
                    return KDebug.Tabs.Console.TabSettings.WarnIcon;
                case LogType.Log:
                default:
                    return KDebug.Tabs.Console.TabSettings.InfoIcon;
            }
        }
    }
}