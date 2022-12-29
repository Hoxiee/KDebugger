using System.Reflection;
using KDebugger.Systems.TabSystem.Tabs.Base;
using UnityEngine;

namespace KDebugger.Systems.TabSystem
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(KTabBase))]
    public abstract class KTabControl : MonoBehaviour
    {
        public abstract string Id { get; }

        private bool _callOnEnable;

        private KTabBase _tab;
        protected KTabBase Tab => _tab = _tab 
            ? _tab 
            : _tab = GetComponent<KTabBase>();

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

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (!Tab) return;
            if (Tab.Id == Id) return;
            
            var id = typeof(KTabBase).GetProperty("Id", BindingFlags.Public | BindingFlags.Instance);

            if (id == null) return;
            
            id.SetValue(Tab, Id);
        }
#endif
    }
}