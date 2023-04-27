using KDebugger.Core;
using KDebugger.Core.ServiceLocator;
using UnityEngine;

namespace KDebugger.Workflow
{
    public abstract class DebugBehaviour : MonoBehaviour
    {
        private bool _addedToLoop;
        private bool _kDebugInitialized;

        internal virtual bool WorkIfDisabled => false;

        private void Awake()
        {
            _kDebugInitialized = KDebug.Initialized;
            
            if (!_kDebugInitialized) return;
            
            this.EnsureServicesWithAttributes();
            
            Awaked();
        }
        
        private void Start()
        {
            if (!_kDebugInitialized) return;
            
            Started();
        }
        
        private void OnDestroy()
        {
            if (!_kDebugInitialized) return;
            
            Destroyed();
        }
        
        private void OnEnable()
        {
            if (!_kDebugInitialized) return;
            
            Enabled();
            
            if (_addedToLoop) return;
            
            DebugBehaviourUpdater.AddToLoop(this);
            
            _addedToLoop = true;
        }
        
        private void OnDisable()
        {
            if (!_kDebugInitialized) return;
            
            Disabled();
            
            if (!_addedToLoop) return;
            if (WorkIfDisabled) return;
            
            DebugBehaviourUpdater.RemoveFromLoop(this);
            
            _addedToLoop = false;
        }
        
        protected virtual void Awaked() { }
        protected virtual void Started() { }
        protected virtual void Enabled() { }
        protected virtual void Disabled() { }
        protected virtual void Destroyed() { }
        
        public virtual void OnTick() { }
        public virtual void OnFixedTick() { }
        public virtual void OnLateTick() { }
    }
}