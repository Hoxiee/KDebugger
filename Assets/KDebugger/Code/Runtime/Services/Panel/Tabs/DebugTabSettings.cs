using JetBrains.Annotations;
using UnityEngine.Scripting;

namespace KDebugger.Services.Panel.Tabs
{
    [Preserve]
    public abstract class DebugTabSettings
    {
    }
    
    [Preserve]
    public interface IDebugTabSettings
    {
        [NotNull] public DebugTabSettings Settings { get; set; }
    }
}