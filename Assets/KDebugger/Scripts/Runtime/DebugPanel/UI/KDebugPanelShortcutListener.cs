using UnityEngine;

namespace Kato.KDebugger.Runtime.DebugPanel.UI
{
    public sealed class KDebugPanelShortcutListener : MonoBehaviour
    {
#if ENABLE_INPUT_SYSTEM
        private void Awake()
        {
            
        }
#else
        private void Update()
        {
            
        }
#endif
    }
}