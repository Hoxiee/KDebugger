using KDebugger.DebugPanel.TabSystem.Tab;
using UnityEngine;

namespace KDebugger.DebugPanel.TabSystem
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(KTab))]
    public abstract class KTabControl : MonoBehaviour
    {
        public abstract string Id { get; }

        private KTab _tab;
        protected KTab Tab => _tab = _tab 
            ? _tab 
            : _tab = GetComponent<KTab>();

        protected virtual void OnEnable()
        {
            OnTabEnter();
        }

        protected virtual void OnDisable()
        {
            OnTabExit();
        }

        protected virtual void OnTabEnter()
        {
        }

        protected virtual void OnTabExit()
        {
        }
    }
}