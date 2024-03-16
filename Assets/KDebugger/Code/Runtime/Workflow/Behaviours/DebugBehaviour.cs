using KDebugger.Core.ServiceLocator;
using UnityEngine;

namespace KDebugger.Workflow
{
    public abstract class DebugBehaviour : MonoBehaviour
    {
        private bool _hasInLoop;
        
        public bool DidAwake { get; private set; }
        public bool DidStart { get; private set; }
        
        protected void Awake()
        {
            if (!KDebug.Initialized) return;
            
            this.EnsureServicesWithAttributes();

            Awaked();

            DidAwake = true;
        }
        
        private void Start()
        {
            if (!KDebug.Initialized) return;

            Started();

            DidStart = true;
        }
        
        private void OnDestroy()
        {
            if (!KDebug.Initialized) return;
            
            Destroyed();
        }
        
        private void OnEnable()
        {
            if (!KDebug.Initialized) return;
            
            Enabled();
            
            if (_hasInLoop) return;
            
            DebugBehaviourUpdater.AddToLoop(this);
            
            _hasInLoop = true;
        }
        
        private void OnDisable()
        {
            if (!KDebug.Initialized) return;
            
            Disabled();
            
            if (!_hasInLoop) return;
            
            DebugBehaviourUpdater.RemoveFromLoop(this);
            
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