using KDebugger.Services.Tools;
using KDebugger.Tools;

namespace KDebugger.Tools
{
    public sealed class OnScreenTools : DebugTool
    {
        public void AddOnScreenDebugMessage()
        {
            
        }

        protected override void OnSetup()
        {
            
        }

        protected override void OnDispose()
        {
            
        }
    }
}

public sealed partial class DebugToolsContainer
{
    private OnScreenTools _onScreenTools = new OnScreenTools();

    // public OnScreenTools OnScreen => 
    
    public void AddOnScreenDebugMessage()
    {
        EnsureOnScreenTools();
        
        _onScreenTools.AddOnScreenDebugMessage();
    }
    
    private void EnsureOnScreenTools()
    {
        if (_onScreenTools != null) return;

        _onScreenTools = new OnScreenTools();
    }
}