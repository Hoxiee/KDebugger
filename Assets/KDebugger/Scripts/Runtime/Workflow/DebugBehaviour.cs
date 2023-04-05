using UnityEngine;

namespace KDebugger.Workflow
{
    public abstract class DebugBehaviour : MonoBehaviour
    {
        private bool _setup;
        private RectTransform _rectTransform;
        
        internal bool WorkIfDisabled { get; private set; }
        
        public RectTransform RectTransform => _rectTransform ??= transform as RectTransform;
        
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
        
        protected void SetWorkIfDisabled(bool workIfDisabled = true)
        {
            WorkIfDisabled = workIfDisabled;
        }
        
        public virtual void OnEnabled() { }
        public virtual void OnDisabled() { }
        
        public virtual void OnTick() { }
        public virtual void OnFixedTick() { }
        public virtual void OnLateTick() { }
    }
}