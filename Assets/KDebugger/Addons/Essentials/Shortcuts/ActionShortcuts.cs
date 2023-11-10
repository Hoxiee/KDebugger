using KDebugger.Services.EventBus;

// ReSharper disable once CheckNamespace
namespace KDebugger.Workflow.Shortcuts
{
    internal static partial class ActionShortcuts
    {
        public sealed class HideOnScreenMessages : IDebugShortcutEvent
        {
            public void Execute()
            {
                KDebug.Tools.OnScreenTools.ToggleOnScreenDebugMessagesVisibility();
            }
        }
        
        public sealed class ClearOnScreenMessagesWithoutKey : IDebugShortcutEvent
        {
            public void Execute()
            {
                KDebug.Tools.OnScreenTools.RemoveOnScreenDebugMessagesWithoutKey();
            }
        }
    }
}