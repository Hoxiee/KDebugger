using KDebugger.DebugPanel.TabSystem.Tab;
using UnityEngine;

namespace KDebugger.DebugPanel.TabSystem
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(KTab))]
    public abstract class KTabControl : MonoBehaviour
    {
        public abstract string Id { get; }

        private bool _callOnEnable;

        private KTab _tab;
        protected KTab Tab => _tab = _tab 
            ? _tab 
            : _tab = GetComponent<KTab>();

        private void Awake()
        {
        }

        private void Start()
        {
            _callOnEnable = true;
            
            OnTabInit();
            
            OnEnable();
        }

        private void OnEnable()
        {
            if (!_callOnEnable) return;
            
            OnTabEnter();
        }

        private void OnDisable()
        {
            OnTabExit();
        }

        protected virtual void OnTabInit()
        {
        }

        protected virtual void OnTabEnter()
        {
        }

        protected virtual void OnTabExit()
        {
        }
    }
}