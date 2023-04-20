using KDebugger.Core.Logger;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.Settings;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Core.Styling.Binding
{
    public sealed class ThemeBinder : DebugBehaviour
    {
        [Dropdown(nameof(KeyValues))]
        [SerializeField] private string _key;
        
        [ValidateInput(nameof(BinderValidator))]
        [SerializeReference] private BinderBase _binder;
        
        [Resolve] private KSettings _settings;
        [Resolve] private IDebugLogger _logger;
        
        private Theme.ThemeEntry _entry;
        
#if UNITY_EDITOR
        private TriDropdownList<string> KeyValues
        {
            get
            {
                var list = new TriDropdownList<string>();
                
                if (!KBootSettings.TryGetInstance(out var bootSettings)) return list;
                
                var themeDefinition = bootSettings.ThemeDefinition;
                
                if (!themeDefinition) return list;
                
                foreach (var entry in themeDefinition.Entries)
                {
                    list.Add(entry.Name, entry.Name);
                }
                
                return list;
            }
        }
        
        private TriValidationResult BinderValidator()
        {
            if (_binder == null)
            {
                return TriValidationResult.Warning("Binder not assigned");
            }
            
            if (!TryGetComponent(_binder.ComponentType, out _))
            {
                return TriValidationResult.Error($"{_binder?.ComponentType.Name} is required");
            }
            
            return TriValidationResult.Valid;
        }
#endif

        protected override void Awaked()
        {
            if (_entry == null && !_settings.UI.Theme.TryGetEntry(_key, out _entry)) return;

            _binder.Init(this);
            _binder.Bind(_entry);
        }
        
        protected override void Destroyed()
        {
            _binder.Dispose();
        }
    }
}