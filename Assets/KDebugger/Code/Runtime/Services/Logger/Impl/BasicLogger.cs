using System;
using System.Text;
using KDebugger.Services.Settings;
using UnityEngine;

namespace KDebugger.Services.Logger
{
    [Serializable]
    public sealed class BasicLogger : IDebugLogger
    {
        [field: SerializeField] public string Prefix { get; private set; } = "KDEBUGGER";
        [field: SerializeField] public Color PrefixColor { get; private set; } = Color.green;

        private KSettings _settings;

        private string PrefixColorHex => ColorUtility.ToHtmlStringRGB(PrefixColor);

        public void Log(object arg)
        {
            LogInternal(LogType.Log, arg);
        }

        public void Log(params object[] arg)
        {
            LogInternal(LogType.Log, arg);
        }

        public void LogWarning(object arg)
        {
            LogInternal(LogType.Warning, arg);
        }

        public void LogWarning(params object[] args)
        {
            LogInternal(LogType.Warning, args);
        }

        public void LogError(object arg)
        {
            LogInternal(LogType.Error, arg);
        }

        public void LogError(params object[] args)
        {
            LogInternal(LogType.Error, args);
        }

        private void LogInternal(LogType logType, params object[] args)
        {
            var sb = new StringBuilder();

            foreach (var msg in args)
            {
                sb.Append(string.Format(" {0}", msg));
            }

            var message = sb.ToString();
            
            LogInternalViaType(logType, message);
        }

        private void LogInternalViaType(LogType logType, string message)
        {
            _settings ??= KDebug.Services.Resolve<KSettings>();

            var logText = $"<color=#{PrefixColorHex}>[{Prefix}]</color>{message}";

            switch (logType)
            {
                case LogType.Log:
                    if (_settings && (_settings.LogLevel & KSettings.LogTypeLevel.Log) == 0) break;

                    Debug.Log(logText);
                    break;
                case LogType.Warning:
                    if (_settings && (_settings.LogLevel & KSettings.LogTypeLevel.Warning) == 0) break;

                    Debug.LogWarning(logText);
                    break;
                case LogType.Error:
                case LogType.Assert:
                case LogType.Exception:
                    if (_settings && (_settings.LogLevel & KSettings.LogTypeLevel.Error) == 0) break;

                    Debug.LogError(logText);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(logType), logType, null);
            }
        }
    }
}