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
        [Dropdown(nameof(ThemeNameList))]
        [ValidateInput(nameof(ValidateEntry))]
        [SerializeField] private string _key;
        
        [Resolve] private KSettings _settings;
        [Resolve] private IDebugLogger _logger;
        [Resolve] private ThemeDatabase _themeDatabase;
        
        [SerializeField, HideInInspector] private Theme.ThemeEntry _entry;
        
#if UNITY_EDITOR
        private TriDropdownList<string> ThemeNameList
        {
            get
            {
                var list = new TriDropdownList<string>();
                
                if (!KBootSettings.TryGetInstance(out var bootSettings)) return list;
                
                var themeDefinition = bootSettings.ThemeDatabase;
                
                if (!themeDefinition) return list;
                
                foreach (var entry in themeDefinition.Definition.Entries)
                {
                    list.Add(entry.ID, entry.ID);
                }
                
                return list;
            }
        }
#endif
        
        protected override void Awaked()
        {
            ChangeTheme(_themeDatabase.CurrentTheme);
            
            _themeDatabase.ThemeChanged += ChangeTheme;
        }
        
        protected override void Destroyed()
        {
            _entry?.Binder.Dispose();
            
            _themeDatabase.ThemeChanged -= ChangeTheme;
        }
        
        private void ChangeTheme(Theme theme)
        {
            if (!_themeDatabase.CurrentTheme.TryGetEntry(_key, out var entry))
            {
                _logger.LogError($"Theme entry \"{_key}\" was not found in \"{_themeDatabase.CurrentTheme.Name}\" theme");
                
                return;
            }

            _entry?.Binder.Unbind();
            _entry?.Binder.Dispose();
            
            _entry = entry;
            
            _entry.Binder.Init(this, _logger);
            _entry.Binder.Bind();
        }
        
#if UNITY_EDITOR
        private void OnValidate()
        {
            if (Application.isPlaying) return;
            
            Process();
        }
        
        [ContextMenu("Process")]
        private void Process()
        {
            if (!KBootSettings.TryGetInstance(out var bootSettings)) return;

            var themeDatabase = bootSettings.ThemeDatabase;
            
            if (!themeDatabase || !themeDatabase.CurrentTheme || !themeDatabase.CurrentTheme.TryGetEntry(_key, out var entry)) return;
            
            entry.Binder.Init(this, bootSettings.LoggerImpl);
            entry.Binder.Bind();
        }
        
        private TriValidationResult ValidateEntry()
        {
            if (!KValidationUtility.ValidateBootSettings(out var result, out var bootSettings))
            {
                return result;
            }
            
            if (!bootSettings.ThemeDatabase.CurrentTheme.TryGetEntry(_key, out var entry))
            {
                return TriValidationResult.Error("Theme entry was not found");
            }
            
            if (entry.Binder == null)
            {
                return TriValidationResult.Error("Binder is empty");
            }
            
            return entry.Binder.Validate();
        }
#endif
    }
}