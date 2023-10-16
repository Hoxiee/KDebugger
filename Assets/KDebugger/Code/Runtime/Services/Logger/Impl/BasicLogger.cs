using System;
using System.Text;
using KDebugger.Plugins.TriInspector;
using UnityEngine;

namespace KDebugger.Services.Logger
{
    [DeclareToggleGroup("Override Colors")]
    [Serializable]
    public sealed class BasicLogger : IDebugLogger
    {
        [field: SerializeField] public string Prefix { get; private set; } = "KDEBUGGER";
        [field: SerializeField] public Color PrefixColor { get; private set; } = Color.green;
        
        [Space]
        [SerializeField] private Color _logColor = Color.white;
        [SerializeField] private Color _warningColor = Color.yellow;
        [SerializeField] private Color _errorColor = Color.red;
        
        private string PrefixColorHex => ColorUtility.ToHtmlStringRGB(PrefixColor);
        private string LogColorHex => ColorUtility.ToHtmlStringRGB(_logColor);
        private string WarningColorHex => ColorUtility.ToHtmlStringRGB(_warningColor);
        private string ErrorColorHex => ColorUtility.ToHtmlStringRGB(_errorColor);

        public void Log(object arg)
        {
            LogInternal(LogType.Log, arg.ToString());
        }
        
        public void Log(params object[] args)
        {
            LogInternal(LogType.Log, args);
        }

        public void Log(Color color, params object[] args)
        {
            LogInternal(LogType.Log, args, color);
        }

        public void LogWarning(object arg)
        {
            LogInternal(LogType.Warning, arg.ToString());
        }

        public void LogWarning(params object[] args)
        {
            LogInternal(LogType.Warning, args);
        }

        public void LogWarning(Color color, params object[] args)
        {
            LogInternal(LogType.Warning, args, color);
        }

        public void LogError(object arg)
        {
            LogInternal(LogType.Error, arg.ToString());
        }

        public void LogError(params object[] args)
        {
            LogInternal(LogType.Error, args);
        }

        public void LogError(Color color, params object[] args)
        {
            LogInternal(LogType.Error, args, color);
        }
        
        private void LogInternal(LogType logType, object[] args, Color? color = null)
        {
            var sb = new StringBuilder();
            
            sb.Append($"<color=#{PrefixColorHex}>[<b>{Prefix}</b>]</color>");
            
            foreach (var msg in args)
            {
                sb.Append($" {msg}");
            }
            
            var message = sb.ToString();
            
            LogInternal(logType, message, color);
        }

        private void LogInternal(LogType logType, string message, Color? color = null)
        {
            if (color.HasValue)
            {
                message = message.Insert(0, $"<color=#{ColorUtility.ToHtmlStringRGB(color.Value)}>");
                message = message.Insert(message.Length - 1, "</color>");
            }
            
            switch (logType)
            {
                case LogType.Log:
                    Debug.Log($"<color=#{LogColorHex}>{message}</color>");
                    break;
                case LogType.Warning:
                    Debug.LogWarning($"<color=#{WarningColorHex}>{message}</color>");
                    break;
                case LogType.Error:
                case LogType.Assert:
                case LogType.Exception:
                    Debug.LogError($"<color=#{ErrorColorHex}>{message}</color>");
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(logType), logType, null);
            }
        }
    }
}