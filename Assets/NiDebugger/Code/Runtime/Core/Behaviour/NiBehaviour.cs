using NiDebugger.Core;
using UnityEngine;

namespace NiDebugger
{
    public abstract class NiBehaviour : MonoBehaviour
    {
        private bool _hasInLoop;
        
        public bool DidAwake { get; private set; }
        public bool DidStart { get; private set; }
        
        protected virtual void Awake()
        {
            if (!NiDebug.Initialized) return;
            
            NiDebug.Scope.Container.Inject(this);
            
            Awaked();
            
            DidAwake = true;
            
            PostAwaked();
        }
        
        private void Start()
        {
            if (!NiDebug.Initialized) return;

            Started();

            DidStart = true;
        }
        
        private void OnDestroy()
        {
            if (!NiDebug.Initialized) return;
            
            Destroyed();
        }
        
        private void OnEnable()
        {
            if (!NiDebug.Initialized) return;
            
            Enabled();
            
            if (_hasInLoop) return;
            
            NiDebug.EntryPoint.AddToUpdateLoop(this);
            
            _hasInLoop = true;
        }
        
        private void OnDisable()
        {
            if (!NiDebug.Initialized) return;
            
            Disabled();
            
            if (!_hasInLoop) return;
            
            NiDebug.EntryPoint.RemoveFromUpdateLoop(this);
            
            _hasInLoop = false;
        }
        
        protected virtual void Awaked() { }
        protected virtual void PostAwaked() { }
        
        protected virtual void Started() { }
        protected virtual void Enabled() { }
        protected virtual void Disabled() { }
        protected virtual void Destroyed() { }
        
        internal virtual void OnTick() { }
        internal virtual void OnFixedTick() { }
        internal virtual void OnLateTick() { }
    }
}