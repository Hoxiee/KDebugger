using UnityEngine;

namespace KDebugger.DebugPanel
{
    public sealed class KShortcutListener : MonoBehaviour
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