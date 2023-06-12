namespace KDebugger.Services.EventBus
{
    public interface IDebugShortcutEvent : IDebugEvent
    {
        void Execute();
    }
}