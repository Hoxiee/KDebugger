using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace KDebugger.DebugPanel
{
    public sealed class KShortcutListener : MonoBehaviour
    {
#if ENABLE_INPUT_SYSTEM
        private InputAction _inputAction;
        
        private void Awake()
        {
            // _inputAction.started += 
        }
#else
        private void Update()
        {
            
        }
#endif
    }
}