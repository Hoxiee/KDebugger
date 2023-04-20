using KDebugger.Core.Logger;
using KDebugger.Services.Settings;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Core.Styling.Binders.Base
{
    internal abstract class BaseBinder<T> : DebugBehaviour where T : MonoBehaviour
    {
        [SerializeField] private string _key;

        private Theme.ThemeEntry _entry;
        private IDebugLogger _logger;
        private KSettings _settings;
        private Theme _theme;
        private T _component;
        
        private void Awake()
        {
            _settings = KDebug.Services.Resolve<KSettings>();
            _theme = _settings.UI.Theme;
            _component = GetComponent<T>();
            
            if (!_component)
            {
                Debug.LogError($"[KDEBUGGER] Error when bind! {typeof(T).Name} component not found.");
                
                _logger.LogError("Error when bind!", typeof(T).Name, "component not found.");
                
                return;
            }
            
            if (!_theme.TryGetEntry(_key, out _entry))
            {
                Debug.LogError($"[KDEBUGGER] Error when bind! Entry with \"{_key}\" key not found.");
                
                return;
            }
            
            Bind(_component, _entry);
        }
        
        protected abstract void Bind(T component, Theme.ThemeEntry entry);
    }
}