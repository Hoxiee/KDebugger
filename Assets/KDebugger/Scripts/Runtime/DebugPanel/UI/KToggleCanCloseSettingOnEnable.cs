using UnityEngine;

namespace KDebugger.DebugPanel.UI
{
    public sealed class KToggleCanCloseSettingOnEnable : KMonoBehaviour
    {
        [SerializeField] private bool _canCloseIfEnabled;
        
        private void OnEnable()
        {
            KDebug.Settings.Shortcuts.CanCloseOnEscape = _canCloseIfEnabled;
        }
        
        private void OnDisable()
        {
            KDebug.Settings.Shortcuts.CanCloseOnEscape = !_canCloseIfEnabled;
        }
    }
}