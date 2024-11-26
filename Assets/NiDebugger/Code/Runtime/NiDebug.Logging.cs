using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

namespace NiDebugger
{
    public static partial class NiDebug
    {
        private const string CATEGORY_OPEN = "[<color=" + Constants.Colors.LOG + ">";
        private const string CATEGORY_CLOSE = "</color>]";
        private const string CATEGORY_PREFIX = CATEGORY_OPEN + Constants.DEBUGGER_NAME + CATEGORY_CLOSE;
        
        private static StringBuilder _logStringBuilderCache = new(128);
        
        #region Log
        
        /// <summary>
        /// Displays a message in the console with the added categories.
        /// </summary>
        /// <param name="message">Message to output.</param>
        /// <param name="category">Category to add before output.</param>
        [HideInCallstack]
        public static void Log(string message, string category)
        {
            if ((NiSettings.Current.Project.LogLevel & NiSettings.LogLevelMask.Log) == 0) return;
            
            var logMessage = GetFormattedMessage(message, category);
            
            Debug.Log(logMessage);
        }
        
        /// <summary>
        /// Displays a message in the console with the added categories.
        /// </summary>
        /// <param name="message">Message to output.</param>
        /// <param name="category1">First category to add before output.</param>
        /// <param name="category2">Second category to add before output.</param>
        [HideInCallstack]
        public static void Log(string message, string category1, string category2)
        {
            if ((NiSettings.Current.Project.LogLevel & NiSettings.LogLevelMask.Log) == 0) return;
            
            var logMessage = GetFormattedMessage(message, category1, category2);
            
            Debug.Log(logMessage);
        }
        
        /// <summary>
        /// Displays a message in the console with the added categories.
        /// </summary>
        /// <param name="message">Message to output.</param>
        /// <param name="categories">Categories to add before output.</param>
        [HideInCallstack]
        public static void Log(string message, params string[] categories)
        {
            if ((NiSettings.Current.Project.LogLevel & NiSettings.LogLevelMask.Log) == 0) return;
            
            var logMessage = GetFormattedMessage(message, categories);
            
            Debug.Log(logMessage);
        }
        
        #endregion
        
        #region Warning

        /// <summary>
        /// Displays a warning message in the console with the added categories.
        /// </summary>
        /// <param name="message">Message to output.</param>
        /// <param name="category">Category to add before output.</param>
        [HideInCallstack]
        public static void LogWarning(string message, string category)
        {
            if ((NiSettings.Current.Project.LogLevel & NiSettings.LogLevelMask.Warning) == 0) return;
            
            var logMessage = GetFormattedMessage(message, category);
            
            Debug.LogWarning(logMessage);
        }

        /// <summary>
        /// Displays a warning message in the console with the added categories.
        /// </summary>
        /// <param name="message">Message to output.</param>
        /// <param name="category1">First category to add before output.</param>
        /// <param name="category2">Second category to add before output.</param>
        [HideInCallstack]
        public static void LogWarning(string message, string category1, string category2)
        {
            if ((NiSettings.Current.Project.LogLevel & NiSettings.LogLevelMask.Warning) == 0) return;
            
            var logMessage = GetFormattedMessage(message, category1, category2);
            
            Debug.LogWarning(logMessage);
        }

        /// <summary>
        /// Displays a warning message in the console with the added categories.
        /// </summary>
        /// <param name="message">Message to output.</param>
        /// <param name="categories">Categories to add before output.</param>
        [HideInCallstack]
        public static void LogWarning(string message, params string[] categories)
        {
            if ((NiSettings.Current.Project.LogLevel & NiSettings.LogLevelMask.Warning) == 0) return;
            
            var logMessage = GetFormattedMessage(message, categories);
            
            Debug.LogWarning(logMessage);
        }
        
        #endregion
        
        #region Error

        /// <summary>
        /// Displays an error message in the console with the added categories.
        /// </summary>
        /// <param name="message">Message to output.</param>
        /// <param name="categories">Categories to add before output.</param>
        [HideInCallstack]
        public static void LogError(string message, params string[] categories)
        {
            if ((NiSettings.Current.Project.LogLevel & NiSettings.LogLevelMask.Error) == 0) return;
            
            var logMessage = GetFormattedMessage(message, categories);
            
            Debug.LogError(logMessage);
        }

        /// <summary>
        /// Displays an error message in the console with the added categories.
        /// </summary>
        /// <param name="message">Message to output.</param>
        /// <param name="category">Category to add before output.</param>
        [HideInCallstack]
        public static void LogError(string message, string category)
        {
            if ((NiSettings.Current.Project.LogLevel & NiSettings.LogLevelMask.Error) == 0) return;
            
            var logMessage = GetFormattedMessage(message, category);
            
            Debug.LogError(logMessage);
        }

        /// <summary>
        /// Displays an error message in the console with the added categories.
        /// </summary>
        /// <param name="message">Message to output.</param>
        /// <param name="category1">First category to add before output.</param>
        /// <param name="category2">Second category to add before output.</param>
        [HideInCallstack]
        public static void LogError(string message, string category1, string category2)
        {
            if ((NiSettings.Current.Project.LogLevel & NiSettings.LogLevelMask.Error) == 0) return;
            
            var logMessage = GetFormattedMessage(message, category1, category2);
            
            Debug.LogError(logMessage);
        }
        
        #endregion
        
        #region Format Helpers
        
        [MethodImpl(256)]
        private static string GetFormattedMessage(string message, string category)
        {
            _logStringBuilderCache.Clear();
            _logStringBuilderCache.Append(CATEGORY_PREFIX);
            
            _logStringBuilderCache.Append(CATEGORY_OPEN);
            _logStringBuilderCache.Append(category);
            _logStringBuilderCache.Append(CATEGORY_CLOSE);
            
            _logStringBuilderCache.Append(' ');
            _logStringBuilderCache.Append(message);
            
            return _logStringBuilderCache.ToString();
        }
        
        [MethodImpl(256)]
        private static string GetFormattedMessage(string message, string category1, string category2)
        {
            _logStringBuilderCache.Clear();
            _logStringBuilderCache.Append(CATEGORY_PREFIX);
            
            _logStringBuilderCache.Append(CATEGORY_OPEN);
            _logStringBuilderCache.Append(category1);
            _logStringBuilderCache.Append(CATEGORY_CLOSE);
            
            _logStringBuilderCache.Append(CATEGORY_OPEN);
            _logStringBuilderCache.Append(category2);
            _logStringBuilderCache.Append(CATEGORY_CLOSE);
            
            _logStringBuilderCache.Append(' ');
            _logStringBuilderCache.Append(message);
            
            return _logStringBuilderCache.ToString();
        }
        
        [MethodImpl(256)]
        private static string GetFormattedMessage(string message, params string[] categories)
        {
            _logStringBuilderCache.Clear();
            _logStringBuilderCache.Append(CATEGORY_PREFIX);
            
            foreach (var category in categories)
            {
                _logStringBuilderCache.Append(CATEGORY_OPEN);
                _logStringBuilderCache.Append(category);
                _logStringBuilderCache.Append(CATEGORY_CLOSE);
            }
            
            _logStringBuilderCache.Append(' ');
            _logStringBuilderCache.Append(message);
            
            return _logStringBuilderCache.ToString();
        }
        
        #endregion
    }
}