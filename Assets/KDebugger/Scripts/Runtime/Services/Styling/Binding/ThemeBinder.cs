using KDebugger.Core;
using KDebugger.Plugins.ShizoGames.Utilities;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.Settings;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Services.Styling.Binding
{
    [DeclareToggleGroup("Toggle", Title = "Override Theme Database")]
    public sealed class ThemeBinder : DebugBehaviour
    {
        [Group("Toggle")]
        [OnValueChanged(nameof(OverrideThemeDatabaseChanged))]
        [SerializeField] private bool _overrideThemeDatabase;
        
        [Group("Toggle")]
        [Dropdown(nameof(ThemeDatabaseList))]
        [SerializeField] private ThemeDatabase _themeDatabase;
        
        [Dropdown(nameof(ThemeNameList))]
        [ValidateInput(nameof(ValidateEntry))]
        [SerializeField] private string _key;
        
        [SerializeField, HideInInspector] private Theme.Entry _entry;
        
#if UNITY_EDITOR
        private TriDropdownList<ThemeDatabase> ThemeDatabaseList
        {
            get
            {
                var list = new TriDropdownList<ThemeDatabase>();
                
                foreach (var database in AssetDatabaseUtility.LoadAllAssetsWithType<ThemeDatabase>(typeof(ThemeDatabase)))
                {
                    list.Add(database.Name, database);
                }
                
                return list;
            }
        }
        
        private TriDropdownList<string> ThemeNameList
        {
            get
            {
                var list = new TriDropdownList<string>
                {
                    { "[None]", string.Empty }
                };
                
                if (!_themeDatabase) return list;
                
                foreach (var entry in _themeDatabase.Definition.Entries)
                {
                    if (entry?.Type == null) continue;
                    
                    list.Add(entry.ID, entry.ID);
                }
                
                return list;
            }
        }
#endif
        
        protected override void Awaked()
        {
            if (_overrideThemeDatabase)
            {
                if (!_themeDatabase)
                {
                    Debug.LogError("[Styling][Theme Binder] Theme Database overloaded but not assigned");

                    return;
                }
            }
            else
            {
                _themeDatabase = KDebug.Services.Resolve<ThemeDatabase>();
            }

            if (!_themeDatabase)
            {
                Debug.LogError("[Styling][Theme Binder] Theme Database was not found");

                return;
            }
            
            ChangeTheme(_themeDatabase.CurrentTheme);
            
            _themeDatabase.ThemeChanged += ChangeTheme;
        }
        
        protected override void Destroyed()
        {
            _entry?.Binder?.Dispose();
            
            _themeDatabase.ThemeChanged -= ChangeTheme;
        }
        
        private void ChangeTheme(Theme theme)
        {
            if (!_themeDatabase.CurrentTheme.TryGetEntry(_key, out var entry))
            {
                Debug.LogError($"[Styling][Theme Binder] Theme entry \"{_key}\" was not found in \"{_themeDatabase.CurrentTheme.Name}\" theme");
                
                return;
            }
            
            _entry?.Binder?.Unbind();
            _entry?.Binder?.Dispose();
            
            _entry?.ResetBinder();
            
            _entry = entry;

            _entry.CreateBinder();
            
            _entry.Binder.Init(this);
            _entry.Binder.Bind();
        }
        
#if UNITY_EDITOR
        [ContextMenu("Refresh")]
        internal void Refresh()
        {
            _themeDatabase = GetThemeDatabase();
            
            if (!_themeDatabase || !_themeDatabase.CurrentTheme || !_themeDatabase.CurrentTheme.TryGetEntry(_key, out var entry)) return;
            
            entry.ResetBinder();
            entry.CreateBinder();
            
            entry.Binder.Init(this);
            entry.Binder.Bind();
        }
        
        private void OverrideThemeDatabaseChanged()
        {
            _themeDatabase = _overrideThemeDatabase ? _themeDatabase : null;
        }
        
        private ThemeDatabase GetThemeDatabase()
        {
            var themeDatabase = _themeDatabase;
            
            if (_overrideThemeDatabase)
            {
                if (!themeDatabase) return null;
            }
            else
            {
                if (!KBootSettings.TryGetInstance(out var bootSettings)) return themeDatabase;
                if (!bootSettings.ThemeDatabase) return themeDatabase;
                
                themeDatabase = bootSettings.ThemeDatabase;
            }

            return themeDatabase;
        }
        
        private TriValidationResult ValidateEntry()
        {
            Refresh();
            
            var themeDatabase = _overrideThemeDatabase ? _themeDatabase : null;
            
            if (!_overrideThemeDatabase)
            {
                if (!KBootSettings.TryGetInstance(out var bootSettings))
                {
                    return TriValidationResult.Error("Boot Settings was not found");
                }
                
                if (!bootSettings.ThemeDatabase)
                {
                    return TriValidationResult.Error("Theme Database was not assigned in Boot Settings");
                }
                
                themeDatabase = bootSettings.ThemeDatabase;
            }
            
            if (!themeDatabase)
            {
                return TriValidationResult.Error("Theme Database was not found");
            }
            
            if (!themeDatabase.CurrentTheme)
            {
                return TriValidationResult.Error("Current Theme not selected");
            }
            
            if (!themeDatabase.CurrentTheme.TryGetEntry(_key, out var entry))
            {
                return TriValidationResult.Error("Theme entry was not found");
            }
            
            return entry.Binder.Validate();
        }
#endif
    }
}