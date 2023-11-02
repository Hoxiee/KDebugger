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
        
        public void Dispose()
        {
            if (!_isSetup) return;
            
            Destroy(_screenMessageController.gameObject);
        }
        
        [PublicAPI]
        public void AddOnScreenDebugMessage(string key, float timeToDisplay, string debugMessage, Color displayColor = default)
        {
            _screenMessageController.AddOrUpdateDebugMessage(key, timeToDisplay, debugMessage, displayColor);
        }
    }
}

public sealed partial class DebugToolsContainer
{
    private OnScreenTools _onScreenTools;
    
    /// <summary>
    /// A method similar to the <b>AddOnScreenDebugMessage</b> function from <b>UnrealEngine</b>. <br/>
    /// </summary>
    /// <param name="key">A unique key to prevent the same message from being added multiple times.</param>
    /// <param name="timeToDisplay">How long to display the message, in seconds.</param>
    /// <param name="debugMessage">The message to display.</param>
    /// <param name="displayColor">The color to display the text in.</param>
    public void AddOnScreenDebugMessage(string key, float timeToDisplay, string debugMessage, Color displayColor = default)
    {
        if (!_onScreenTools)
        {
            _onScreenTools = Object.FindObjectOfType<OnScreenTools>();
        }
        
        _onScreenTools.AddOnScreenDebugMessage(key, timeToDisplay, debugMessage, displayColor);
    }
}