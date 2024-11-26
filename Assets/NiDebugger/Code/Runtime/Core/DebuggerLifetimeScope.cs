using NiDebugger.Events;
using NiDebugger.Shortcuts;
using NiDebugger.VContainer;
using NiDebugger.VContainer.Unity;
using UnityEngine;

namespace NiDebugger.Core
{
#if !NI_DEBUGGER_DEV
    [AddComponentMenu("")]
#endif
    [DisallowMultipleComponent]
    internal sealed class DebuggerLifetimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<IEventBus, BasicEventBus>(Lifetime.Singleton);
            builder.Register<IShortcutListener, ShortcutListener>(Lifetime.Singleton);

            // builder.RegisterInstance<IEventBus>(NiBootSettings.Implementations.EventBus);
            
            builder.RegisterInstance(NiBootSettings.References.Commands);
            
            builder.RegisterEntryPoint<DebuggerEntryPoint>();
        }
    }
}
