using JetBrains.Annotations;

namespace KDebugger.Services.Tabs
{
    public abstract class DebugTabSettings
    {
    }
    
    public interface IDebugTabSettings
    {
        [NotNull] public DebugTabSettings Settings { get; set; }
    }
}