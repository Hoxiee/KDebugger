using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using KDebugger.Core.ServiceLocator;
using KDebugger.Services.Panel;
using KDebugger.Tools.OnScreen;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Tools.OnScreen
{
    [DebugToolResource("KDebugger/Addons/Essentials/Tools/OnScreenTools")]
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
        
        internal override void OnTick()
        {
            if (Input.GetKeyDown(KeyCode.F))
            {
                KDebug.Tools.AddOnScreenDebugMessage(10, 0, "F", Color.red);
            }
            if (Input.GetKeyDown(KeyCode.G))
            {
                KDebug.Tools.AddOnScreenDebugMessage(11, 0, "G", Color.cyan);
            }
            if (Input.GetKeyDown(KeyCode.H))
            {
                KDebug.Tools.AddOnScreenDebugMessage(12, 0, "H", Color.green);
            }
            if (Input.GetKeyDown(KeyCode.J))
            {
                KDebug.Tools.AddOnScreenDebugMessage(13, 0, "J", Color.magenta);
            }
            
            if (Input.GetKeyDown(KeyCode.X))
            {
                KDebug.Tools.AddOnScreenDebugMessage(2f, "[NEWER ON TOP] XXX", true, Color.yellow);
            }
            if (Input.GetKeyDown(KeyCode.C))
            {
                KDebug.Tools.AddOnScreenDebugMessage(2f, "[] CCC", false, Color.yellow);
            }
        }
        
        public void Dispose()
        {
            if (!_isSetup) return;
            
            Destroy(_screenMessageController.gameObject);
        }
        
        [PublicAPI]
        public void AddOnScreenDebugMessage(int key, float timeToDisplay, string debugMessage, 
            bool newerOnTop = false, Color displayColor = default)
        {
            _screenMessageController.AddOrUpdateDebugMessage(key, timeToDisplay, debugMessage, newerOnTop, displayColor);
        }
    }
}

public sealed partial class DebugToolsContainer
{
    private OnScreenTools _onScreenTools;
    
    private OnScreenTools OnScreenTools => _onScreenTools ??= Object.FindObjectOfType<OnScreenTools>();
    
    /// <summary>
    /// A method similar to the <b>AddOnScreenDebugMessage</b> function from <b>UnrealEngine</b>. <br/>
    /// Adds a string with a debug message to the screen.
    /// </summary>
    /// <param name="key">A unique key to prevent the same message from being added multiple times.</param>
    /// <param name="timeToDisplay">How long to display the message, in seconds.</param>
    /// <param name="debugMessage">The message to display.</param>
    /// <param name="newerOnTop">Should there be a message at the top?</param>
    /// <param name="displayColor">The color to display the text in.</param>
    [MethodImpl(256)]
    public void AddOnScreenDebugMessage(int key, float timeToDisplay, string debugMessage, bool newerOnTop, Color displayColor)
    {
        OnScreenTools.AddOnScreenDebugMessage(key, timeToDisplay, debugMessage, displayColor: displayColor);
    }
    
    /// <summary>
    /// A method similar to the <b>AddOnScreenDebugMessage</b> function from <b>UnrealEngine</b>. <br/>
    /// Adds a string with a debug message to the screen.
    /// </summary>
    /// <param name="key">A unique key to prevent the same message from being added multiple times.</param>
    /// <param name="timeToDisplay">How long to display the message, in seconds.</param>
    /// <param name="debugMessage">The message to display.</param>
    /// <param name="displayColor">The color to display the text in.</param>
    [MethodImpl(256)]
    public void AddOnScreenDebugMessage(int key, float timeToDisplay, string debugMessage, Color displayColor = default)
    {
        OnScreenTools.AddOnScreenDebugMessage(key, timeToDisplay, debugMessage, displayColor: displayColor);
    }
    
    /// <summary>
    /// A method similar to the <b>AddOnScreenDebugMessage</b> function from <b>UnrealEngine</b>. <br/>
    /// Adds a string with a debug message to the screen. <br/>
    /// </summary>
    /// <remarks>
    /// Will duplicate every call because there is no key.
    /// </remarks>
    /// <param name="timeToDisplay">How long to display the message, in seconds.</param>
    /// <param name="debugMessage">The message to display.</param>
    /// <param name="newerOnTop">Should there be a message at the top?</param>
    /// <param name="displayColor">The color to display the text in.</param>
    [MethodImpl(256)]
    public void AddOnScreenDebugMessage(float timeToDisplay, string debugMessage, bool newerOnTop = false, Color displayColor = default)
    {
        OnScreenTools.AddOnScreenDebugMessage(0, timeToDisplay, debugMessage, newerOnTop, displayColor);
    }
}