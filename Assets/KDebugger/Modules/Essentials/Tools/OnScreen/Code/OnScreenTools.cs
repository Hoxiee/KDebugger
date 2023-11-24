using System;
using JetBrains.Annotations;
using KDebugger.Core.ServiceLocator;
using KDebugger.Services.Panel;
using KDebugger.Tools.OnScreen;
using KDebugger.Workflow;
using UnityEngine;
using Object = UnityEngine.Object;

namespace KDebugger.Tools.OnScreen
{
    [DebugToolResource("KDebugger/Modules/Essentials/Tools/OnScreenTools")]
    public sealed class OnScreenTools : DebugBehaviour, IDebugTool
    {
        [Header("Prefabs")]
        [SerializeField] private DebugMessageController _screenMessageController;
        
        [Resolve] private IDebugPanel _debugPanel;
        
        private bool _isSetup;
        
        protected override void Awaked()
        {
            _screenMessageController = Instantiate(_screenMessageController, _debugPanel.ToolContainer.transform);
            
            _isSetup = true;
        }
        
        protected override void Destroyed()
        {
            Dispose();
        }
        
        // private int _counter1;
        // private int _counter2;
        //
        // internal override void OnTick()
        // {
        //     if (Input.GetKeyDown(KeyCode.F))
        //     {
        //         KDebug.Tools.AddOnScreenDebugMessage(10, 0, "F", Color.red);
        //     }
        //     if (Input.GetKeyDown(KeyCode.G))
        //     {
        //         KDebug.Tools.AddOnScreenDebugMessage(11, 0, "G", Color.cyan);
        //     }
        //     if (Input.GetKeyDown(KeyCode.H))
        //     {
        //         KDebug.Tools.AddOnScreenDebugMessage(12, 0, "H", Color.green);
        //     }
        //     if (Input.GetKeyDown(KeyCode.J))
        //     {
        //         KDebug.Tools.AddOnScreenDebugMessage(13, 0, "J", Color.magenta);
        //     }
        //     
        //     if (Input.GetKeyDown(KeyCode.X))
        //     {
        //         KDebug.Tools.AddOnScreenDebugMessage(0f, $"[TOP] Counter: {(_counter1++).ToString()}", true, Color.cyan);
        //     }
        //     if (Input.GetKeyDown(KeyCode.C))
        //     {
        //         KDebug.Tools.AddOnScreenDebugMessage(0f, $"[BOTTOM] Counter: {(_counter2++).ToString()}", false, Color.yellow);
        //     }
        // }
        
        public void Dispose()
        {
            if (!_isSetup) return;
            
            Destroy(_screenMessageController.gameObject);
        }
        
        [PublicAPI]
        public void AddOnScreenDebugMessage(int key, float timeToDisplay, string debugMessage, bool newerOnTop = false, 
            Color displayColor = default, uint textSize = 0)
        {
            _screenMessageController.AddOrUpdateDebugMessage(key, timeToDisplay, debugMessage, newerOnTop, displayColor, textSize);
        }

        [PublicAPI]
        public void AddOnScreenDebugMessage(int key, string debugMessage, Func<bool> expression, bool newerOnTop = false, 
            Color displayColor = default, uint textSize = 0)
        {
            _screenMessageController.AddOrUpdateDebugMessage(key, debugMessage, expression, newerOnTop, displayColor, textSize);
        }

        [PublicAPI]
        public void AddOnScreenDebugMessage(int key, float timeToDisplay, float pollingTime, Func<string> debugMessageGetter,
            bool newerOnTop = false, Color displayColor = default, uint textSize = 0)
        {
            _screenMessageController.AddOrUpdateDebugMessage(key, timeToDisplay, pollingTime, debugMessageGetter, newerOnTop, 
                displayColor, textSize);
        }

        [PublicAPI]
        public void AddOnScreenDebugMessage(int key, float pollingTime, Func<string> debugMessageGetter, Func<bool> expression,
            bool newerOnTop = false, Color displayColor = default, uint textSize = 0)
        {
            _screenMessageController.AddOrUpdateDebugMessage(key, pollingTime, debugMessageGetter, expression, newerOnTop, 
                displayColor, textSize);
        }

        [PublicAPI]
        public void RemoveOnScreenDebugMessage(int key)
        {
            _screenMessageController.RemoveDebugMessage(key);
        }
        
        [PublicAPI]
        public void ToggleOnScreenDebugMessagesVisibility()
        {
            _screenMessageController.CanvasGroup.alpha = _screenMessageController.CanvasGroup.alpha == 0 ? 1 : 0;
        }

        [PublicAPI]
        public void RemoveOnScreenDebugMessagesWithoutKey()
        {
            _screenMessageController.RemoveDebugMessagesWithoutKey();
        }
    }
}

public sealed partial class DebugToolsContainer
{
    private OnScreenTools _onScreenTools;
    
    internal OnScreenTools OnScreenTools => _onScreenTools ??= Object.FindAnyObjectByType<OnScreenTools>();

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
    /// <param name="displayColor">The color to display the text in.</param>
    /// <param name="textSize">The size of the message text.</param>
    public void AddOnScreenDebugMessage(int key, float timeToDisplay, string debugMessage, Color displayColor = default, 
        uint textSize = 0)
    {
        OnScreenTools.AddOnScreenDebugMessage(key, timeToDisplay, debugMessage, false, displayColor, textSize);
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
    /// <param name="displayColor">The color to display the text in.</param>
    /// <param name="textSize">The size of the message text.</param>
    public void AddOnScreenDebugMessage(float timeToDisplay, string debugMessage, bool newerOnTop = false, 
        Color displayColor = default, uint textSize = 0)
    {
        OnScreenTools.AddOnScreenDebugMessage(0, timeToDisplay, debugMessage, newerOnTop, displayColor, textSize);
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
    /// <param name="displayColor">The color to display the text in.</param>
    /// <param name="textSize">The size of the message text.</param>
    public void AddOnScreenDebugMessage(int key, string debugMessage, Func<bool> expression, 
        Color displayColor = default, uint textSize = 0)
    {
        OnScreenTools.AddOnScreenDebugMessage(key, debugMessage, expression, false, displayColor, textSize);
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
    /// <param name="displayColor">The color to display the text in.</param>
    /// <param name="textSize">The size of the message text.</param>
    public void AddOnScreenDebugMessage(string debugMessage, Func<bool> expression, bool newerOnTop = false, 
        Color displayColor = default, uint textSize = 0)
    {
        OnScreenTools.AddOnScreenDebugMessage(0, debugMessage, expression, newerOnTop, displayColor, textSize);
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
    public void AddOnScreenDebugMessage(int key, float timeToDisplay, float pollingTime, Func<string> debugMessageGetter,
        Color displayColor = default, uint textSize = 0)
    {
        OnScreenTools.AddOnScreenDebugMessage(key, timeToDisplay, pollingTime, debugMessageGetter, false, displayColor, textSize);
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
    /// <param name="debugMessageGetter">The getter message to display.</param>
    /// <param name="newerOnTop">Should there be a message at the top?</param>
    /// <param name="displayColor">The color to display the text in.</param>
    /// <param name="textSize">The size of the message text.</param>
    public void AddOnScreenDebugMessage(float timeToDisplay, float pollingTime, Func<string> debugMessageGetter,
        bool newerOnTop = false, Color displayColor = default, uint textSize = 0)
    {
        OnScreenTools.AddOnScreenDebugMessage(0, timeToDisplay, pollingTime, debugMessageGetter, newerOnTop, displayColor, textSize);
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
    /// <param name="debugMessageGetter">The getter message to display.</param>
    /// <param name="expression">If the condition returns false, debug message will be deleted.</param>
    /// <param name="displayColor">The color to display the text in.</param>
    /// <param name="textSize">The size of the message text.</param>
    public void AddOnScreenDebugMessage(int key, float pollingTime, Func<string> debugMessageGetter, Func<bool> expression,
        Color displayColor = default, uint textSize = 0)
    {
        OnScreenTools.AddOnScreenDebugMessage(key, pollingTime, debugMessageGetter, expression, false, displayColor, textSize);
    }
    
    /// <summary>
    /// A method similar to the <b>AddOnScreenDebugMessage</b> function from <b>UnrealEngine</b>. <br/>
    /// Adds a string with a debug message to the screen. <br/>
    /// </summary>
    /// <remarks>
    /// Will duplicate every call because there is no key (key == 0).
    /// </remarks>
    /// <param name="pollingTime">Getter polling time.</param>
    /// <param name="debugMessageGetter">The getter message to display.</param>
    /// <param name="expression">If the condition returns false, debug message will be deleted.</param>
    /// <param name="newerOnTop">Should there be a message at the top?</param>
    /// <param name="displayColor">The color to display the text in.</param>
    /// <param name="textSize">The size of the message text.</param>
    public void AddOnScreenDebugMessage(float pollingTime, Func<string> debugMessageGetter, Func<bool> expression,
        bool newerOnTop = false, Color displayColor = default, uint textSize = 0)
    {
        OnScreenTools.AddOnScreenDebugMessage(0, pollingTime, debugMessageGetter, expression, false, displayColor, textSize);
    }
    
    /// <summary>
    /// Deletes the debug message, if any.
    /// </summary>
    /// <param name="key">The key of the unique message to be deleted.</param>
    public void RemoveOnScreenDebugMessage(int key)
    {
        OnScreenTools.RemoveOnScreenDebugMessage(key);
    }
}