using System;
using NiDebugger.OnScreenLog;
using UnityEngine;
using Object = UnityEngine.Object;

namespace NiDebugger
{
    public static partial class NiDebug
    {
        private static OnScreenLogController _onScreenLog;

        private static void CreateOnScreenLog()
        {
            _onScreenLog = Object.Instantiate(NiBootSettings.References.OnScreenLog, Root.transform);
            _onScreenLog.name = "OnScreenLog";  
        }
        
        /// <summary>
        /// A method similar to the <b>AddOnScreenDebugMessage</b> function from <b>UnrealEngine</b>. <br/>
        /// Adds a string with a debug message to the screen.
        /// </summary>
        /// <remarks>
        /// Will duplicate every call because there is no key (key == 0).
        /// </remarks>
        /// <param name="key">A unique key to prevent the same message from being added multiple times.</param>
        /// <param name="timeToDisplay">How long to display the message, in seconds. Cannot be less than 0.</param>
        /// <param name="debugMessage">The message to display.</param>
        /// <param name="color">The color to display the text in.</param>
        /// <param name="textSize">The size of the message text.</param>
        public static void AddOnScreenDebugMessage(int key, float timeToDisplay, string debugMessage,
            Color color = default,
            uint textSize = 0)
        {
            _onScreenLog.AddOrUpdateDebugMessage(key, timeToDisplay, debugMessage, false, color, textSize);
        }

        /// <summary>
        /// A method similar to the <b>AddOnScreenDebugMessage</b> function from <b>UnrealEngine</b>. <br/>
        /// Adds a string with a debug message to the screen. <br/>
        /// </summary>
        /// <remarks>
        /// Will duplicate every call because there is no key (key == 0).
        /// </remarks>
        /// <param name="timeToDisplay">How long to display the message, in seconds. Cannot be less than 0.</param>
        /// <param name="debugMessage">The message to display.</param>
        /// <param name="newerOnTop">Should there be a message at the top?</param>
        /// <param name="color">The color to display the text in.</param>
        /// <param name="textSize">The size of the message text.</param>
        public static void AddOnScreenDebugMessage(float timeToDisplay, string debugMessage, bool newerOnTop = false,
            Color color = default, uint textSize = 0)
        {
            _onScreenLog.AddOrUpdateDebugMessage(0, timeToDisplay, debugMessage, newerOnTop, color, textSize);
        }

        /// <summary>
        /// A method similar to the <b>AddOnScreenDebugMessage</b> function from <b>UnrealEngine</b>. <br/>
        /// Adds a string with a debug message to the screen.
        /// </summary>
        /// <remarks>
        /// Will duplicate every call because there is no key (key == 0).
        /// </remarks>
        /// <param name="key">A unique key to prevent the same message from being added multiple times.</param>
        /// <param name="debugMessage">The message to display.</param>
        /// <param name="expression">If the condition returns false, debug message will be deleted.</param>
        /// <param name="color">The color to display the text in.</param>
        /// <param name="textSize">The size of the message text.</param>
        public static void AddOnScreenDebugMessage(int key, string debugMessage, Func<bool> expression,
            Color color = default, uint textSize = 0)
        {
            _onScreenLog.AddOrUpdateDebugMessage(key, debugMessage, expression, false, color, textSize);
        }

        /// <summary>
        /// A method similar to the <b>AddOnScreenDebugMessage</b> function from <b>UnrealEngine</b>. <br/>
        /// Adds a string with a debug message to the screen. <br/>
        /// </summary>
        /// <remarks>
        /// Will duplicate every call because there is no key (key == 0).
        /// </remarks>
        /// <param name="debugMessage">The message to display.</param>
        /// <param name="expression">If the condition returns false, debug message will be deleted.</param>
        /// <param name="newerOnTop">Should there be a message at the top?</param>
        /// <param name="color">The color to display the text in.</param>
        /// <param name="textSize">The size of the message text.</param>
        public static void AddOnScreenDebugMessage(string debugMessage, Func<bool> expression, bool newerOnTop = false,
            Color color = default, uint textSize = 0)
        {
            _onScreenLog.AddOrUpdateDebugMessage(0, debugMessage, expression, newerOnTop, color, textSize);
        }

        /// <summary>
        /// A method similar to the <b>AddOnScreenDebugMessage</b> function from <b>UnrealEngine</b>. <br/>
        /// Adds a string with a debug message to the screen. <br/>
        /// </summary>
        /// <remarks>
        /// Will duplicate every call because there is no key (key == 0).
        /// </remarks>
        /// <param name="key">A unique key to prevent the same message from being added multiple times.</param>
        /// <param name="timeToDisplay">How long to display the message, in seconds. Cannot be less than 0.</param>
        /// <param name="pollingTime">Getter polling time.</param>
        /// <param name="debugMessageGetter">The getter message to display.</param>
        /// <param name="displayColor">The color to display the text in.</param>
        /// <param name="textSize">The size of the message text.</param>
        public static void AddOnScreenDebugMessage(int key, float timeToDisplay, float pollingTime,
            Func<string> debugMessageGetter,
            Color displayColor = default, uint textSize = 0)
        {
            _onScreenLog.AddOrUpdateDebugMessage(key, timeToDisplay, pollingTime, debugMessageGetter, false, displayColor, textSize);
        }

        /// <summary>
        /// A method similar to the <b>AddOnScreenDebugMessage</b> function from <b>UnrealEngine</b>. <br/>
        /// Adds a string with a debug message to the screen. <br/>
        /// </summary>
        /// <remarks>
        /// Will duplicate every call because there is no key (key == 0).
        /// </remarks>
        /// <param name="timeToDisplay">How long to display the message, in seconds. Cannot be less than 0.</param>
        /// <param name="pollingTime">Getter polling time.</param>
        /// <param name="messageGetter">The getter message to display.</param>
        /// <param name="newerOnTop">Should there be a message at the top?</param>
        /// <param name="displayColor">The color to display the text in.</param>
        /// <param name="textSize">The size of the message text.</param>
        public static void AddOnScreenDebugMessage(float timeToDisplay, float pollingTime, Func<string> messageGetter,
            bool newerOnTop = false, Color displayColor = default, uint textSize = 0)
        {
            _onScreenLog.AddOrUpdateDebugMessage(0, timeToDisplay, pollingTime, messageGetter, newerOnTop, displayColor, textSize);
        }

        /// <summary>
        /// A method similar to the <b>AddOnScreenDebugMessage</b> function from <b>UnrealEngine</b>. <br/>
        /// Adds a string with a debug message to the screen.
        /// </summary>
        /// <remarks>
        /// Will duplicate every call because there is no key (key == 0).
        /// </remarks>
        /// <param name="key">A unique key to prevent the same message from being added multiple times.</param>
        /// <param name="pollingTime">Getter polling time.</param>
        /// <param name="messageGetter">The getter message to display.</param>
        /// <param name="expression">If the condition returns false, debug message will be deleted.</param>
        /// <param name="displayColor">The color to display the text in.</param>
        /// <param name="textSize">The size of the message text.</param>
        public static void AddOnScreenDebugMessage(int key, float pollingTime, Func<string> messageGetter, Func<bool> expression,
            Color displayColor = default, uint textSize = 0)
        {
            _onScreenLog.AddOrUpdateDebugMessage(key, pollingTime, messageGetter, expression, false, displayColor, textSize);
        }

        /// <summary>
        /// A method similar to the <b>AddOnScreenDebugMessage</b> function from <b>UnrealEngine</b>. <br/>
        /// Adds a string with a debug message to the screen. <br/>
        /// </summary>
        /// <remarks>
        /// Will duplicate every call because there is no key (key == 0).
        /// </remarks>
        /// <param name="pollingTime">Getter polling time.</param>
        /// <param name="messageGetter">The getter message to display.</param>
        /// <param name="expression">If the condition returns false, debug message will be deleted.</param>
        /// <param name="newerOnTop">Should there be a message at the top?</param>
        /// <param name="displayColor">The color to display the text in.</param>
        /// <param name="textSize">The size of the message text.</param>
        public static void AddOnScreenDebugMessage(float pollingTime, Func<string> messageGetter, Func<bool> expression,
            bool newerOnTop = false, Color displayColor = default, uint textSize = 0)
        {
            _onScreenLog.AddOrUpdateDebugMessage(0, pollingTime, messageGetter, expression, false, displayColor, textSize);
        }

        /// <summary>
        /// Deletes the debug message, if any.
        /// </summary>
        /// <param name="key">The key of the unique message to be deleted.</param>
        public static void RemoveOnScreenMessage(int key)
        {
            _onScreenLog.RemoveDebugMessage(key);
        }
    }
}