using UnityEngine;

namespace Kato.KDebugger.Runtime.DebugPanel.TabSystem
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(KTab))]
    public abstract class KTabControl : MonoBehaviour
    {
        public abstract string Id { get; }
        
        private KTab _tab;
        
        protected KTab Tab
        {
            get
            {
                if (!_tab)
                {
                    _tab = GetComponent<KTab>();
                }
                
                return _tab;
            }
        }
    }
}