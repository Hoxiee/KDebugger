using KDebugger.Core.ServiceLocator;
using UnityEngine;

namespace KDebugger.Workflow
{
    public abstract class DebugBehaviour : MonoBehaviour
    {
        private bool _setup;
        private RectTransform _rectTransform;
        
        internal virtual bool WorkIfDisabled => false;
        
        public RectTransform RectTransform => _rectTransform ??= transform as RectTransform;
        
        private void Awake()
        {
            this.EnsureServicesWithAttributes();

            Awaked();
        }
        
        private void Start()
        {
            Started();
        }

        private void OnDestroy()
        {
            Destroyed();
        }

        private void OnEnable()
        {
            Enabled();
            
            if (_setup) return;
            
            DebugBehaviourUpdater.AddToLoop(this);
            
            _setup = true;
        }
        
        private void OnDisable()
        {
            Disabled();
            
            if (!_setup) return;
            
            DebugBehaviourUpdater.RemoveFromLoop(this);
            
            _setup = false;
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