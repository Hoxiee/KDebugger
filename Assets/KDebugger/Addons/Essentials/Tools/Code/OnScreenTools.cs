using JetBrains.Annotations;
using KDebugger.Core.ServiceLocator;
using KDebugger.Services.Panel;
using KDebugger.Services.Tools;
using KDebugger.Tools;
using KDebugger.Workflow;
using TMPro;
using UnityEngine;

namespace KDebugger.Tools
{
    public sealed class OnScreenTools : DebugBehaviour, IDebugTool
    {
        public const string RESOURCE_PATH = "KDebugger/Addons/Essentials/Tools/OnScreenTools";
        
        [Header("Prefabs")]
        [SerializeField] private TextMeshPro _onScreenDebugMessage;
        
        [Resolve] private IDebugPanel _debugPanel;
        
        public void Setup()
        {
            _onScreenDebugMessage = Instantiate(_onScreenDebugMessage, _debugPanel.ToolContainer);
        }
        
        public void Dispose()
        {
            Destroy(_onScreenDebugMessage.gameObject);
        }
        
        [PublicAPI]
        public void AddOnScreenDebugMessage()
        {
            
        }
    }
}

public sealed partial class DebugToolsContainer
{
    private OnScreenTools _onScreenTools;
    
    public void AddOnScreenDebugMessage()
    {
        EnsureOnScreenTools();
        
        _onScreenTools.AddOnScreenDebugMessage();
    }
    
    private void EnsureOnScreenTools()
    {
        if (_onScreenTools != null) return;

        // _onScreenTools = ;
    }
}