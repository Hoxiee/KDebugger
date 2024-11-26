using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using NiDebugger.VContainer.Unity;

namespace NiDebugger.Core
{
    internal sealed class DebuggerEntryPoint : IStartable, ITickable, IFixedTickable, ILateTickable, IDisposable
    {
        private readonly List<NiBehaviour> _behaviours = new(128);
        
        public void Start()
        {
            NiDebug.Root.AddComponent<QuitListener>();
        }
        
        public void Tick()
        {
            for (var i = 0; i < _behaviours.Count; i++)
            {
                var behaviour = _behaviours[i];
                
                if (!CanUpdate(behaviour)) continue;

                behaviour.OnTick();
            }
        }

        public void FixedTick()
        {
            for (var i = 0; i < _behaviours.Count; i++)
            {
                var behaviour = _behaviours[i];
                
                if (!CanUpdate(behaviour)) continue;

                behaviour.OnFixedTick();
            }
        }

        public void LateTick()
        {
            for (var i = 0; i < _behaviours.Count; i++)
            {
                var behaviour = _behaviours[i];
                
                if (!CanUpdate(behaviour)) continue;

                behaviour.OnLateTick();
            }
        }

        public void Dispose()
        {
            _behaviours.Clear();
        }

        [MethodImpl(256)]
        public void AddToUpdateLoop(NiBehaviour behaviour)
        {
            _behaviours.Add(behaviour);
        }

        [MethodImpl(256)]
        public void RemoveFromUpdateLoop(NiBehaviour behaviour)
        {
            _behaviours.Remove(behaviour);
        }

        [MethodImpl(256)]
        private static bool CanUpdate(NiBehaviour behaviour)
        {
            return behaviour.gameObject.activeSelf && behaviour.isActiveAndEnabled;
        }
    }
}