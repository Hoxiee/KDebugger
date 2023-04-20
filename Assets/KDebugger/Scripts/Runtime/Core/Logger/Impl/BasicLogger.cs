using System;
using System.Text;
using UnityEngine;

namespace KDebugger.Core.Logger
{
    [Serializable]
    internal sealed class BasicLogger : IDebugLogger
    {
        [field: SerializeField] public string Prefix { get; private set; } = "KDEBUGGER";
        [field: SerializeField] public Color PrefixColor { get; private set; } = Color.green;

        private string PrefixColorHex => ColorUtility.ToHtmlStringRGB(PrefixColor);
        
        public void Log(params object[] args)
        {
            LogInternal(LogType.Log, args);
        }

        public void Log(Color color, params object[] args)
        {
            LogInternal(LogType.Log, args, color);
        }

        public void LogWarning(params object[] args)
        {
            LogInternal(LogType.Warning, args);
        }

        public void LogWarning(Color color, params object[] args)
        {
            LogInternal(LogType.Warning, args, color);
        }

        public void LogError(params object[] args)
        {
            LogInternal(LogType.Error, args);
        }

        public void LogError(Color color, params object[] args)
        {
            LogInternal(LogType.Error, args, color);
        }
        
        private void LogInternal(LogType logType, object[] args, Color color = default)
        {
            var hasColor = color != default;
            var hexColor = ColorUtility.ToHtmlStringRGB(color);
            var sb = new StringBuilder();

            if (hasColor)
            {
                sb.Append($"<color={hexColor}>");
            }
            
            sb.Append($"[<color={PrefixColorHex}>{Prefix}</color>]");
            
            foreach (var msg in args)
            {
                sb.Append($" {msg}");
            }
            
            if (hasColor)
            {
                sb.Append("</color>");
            }

            var message = sb.ToString();
            
            switch (logType)
            {
                case LogType.Log:
                    Debug.Log(message);
                    break;
                case LogType.Warning:
                    Debug.LogWarning(message);
                    break;
                case LogType.Error:
                    Debug.LogError(message);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(logType), logType, null);
            }
        }
    }
}