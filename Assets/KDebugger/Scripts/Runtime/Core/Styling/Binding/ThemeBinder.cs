using KDebugger.Plugins.TriInspector;
using KDebugger.Services.Logger;
using KDebugger.Services.Settings;
using KDebugger.Utilities;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Core.Styling.Binding
{
    [DisallowMultipleComponent]
    public sealed class ThemeBinder : DebugBehaviour
    {
        [Dropdown(nameof(KeyValues))]
        [ValidateInput(nameof(ValidateEntry))]
        [OnValueChanged(nameof(Process))]
        [SerializeField] private string _key;
        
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
#endif
        
        protected override void Awaked()
        {
            if (!_settings.UI.Theme.TryGetEntry(_key, out _entry))
            {
                Debug.LogError($"Theme entry \"{_key}\" was not found");
                
                return;
            }

            _entry.Binder.Init(this, _logger);
            _entry.Binder.Bind();
        }
        
        protected override void Destroyed()
        {
            if (_entry == null) return;
            
            _entry.Binder.Dispose();
        }
        
#if UNITY_EDITOR
        [ContextMenu("Process")]
        private void Process()
        {
            if (!KBootSettings.TryGetInstance(out var bootSettings)) return;
            
            var settings = bootSettings.CurrentSettings;
            
            if (!settings) return;
            
            if (!settings.UI.Theme.TryGetEntry(_key, out var entry)) return;
            
            if (entry.Binder == null) return;

            entry.Binder.Init(this, bootSettings.LoggerImpl);
            entry.Binder.Bind();
        }
        
        private TriValidationResult ValidateEntry()
        {
            if (!KValidationUtility.ValidateCurrentSettings(out var result, out var settings))
            {
                return result;
            }
            
            if (!settings.UI.Theme.TryGetEntry(_key, out var entry))
            {
                return TriValidationResult.Error("Theme entry was not found");
            }
            
            if (entry.Binder == null)
            {
                return TriValidationResult.Error("Binder is empty");
            }
            
            if (!TryGetComponent(entry.Binder.ComponentType, out _))
            {
                return TriValidationResult.Error($"{entry.Binder?.ComponentType.Name} is required");
            }
            
            return TriValidationResult.Valid;
        }
#endif
    }
}