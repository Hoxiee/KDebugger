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
            
            OnAwake();
        }
        
        private void Start()
        {
            OnStart();
        }
        
        private void OnEnable()
        {
            OnEnabled();
            
            if (_setup) return;
            
            DebugBehaviourUpdater.AddToLoop(this);
            
            _setup = true;
        }
        
        private void OnDisable()
        {
            OnDisabled();
            
            if (!_setup) return;
            
            DebugBehaviourUpdater.RemoveFromLoop(this);
            
            _setup = false;
        }

        protected virtual void OnAwake() { }
        protected virtual void OnStart() { }
        protected virtual void OnEnabled() { }
        protected virtual void OnDisabled() { }
        
        public virtual void OnTick() { }
        public virtual void OnFixedTick() { }
        public virtual void OnLateTick() { }
    }
}