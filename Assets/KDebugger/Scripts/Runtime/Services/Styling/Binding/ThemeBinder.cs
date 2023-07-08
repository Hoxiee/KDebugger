using JetBrains.Annotations;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.Settings;
using KDebugger.Workflow;
using UnityEngine;

#if UNITY_EDITOR
using KDebugger.Plugins.ShizoGames.ShizoUtility.Editor;
#endif

namespace KDebugger.Services.Styling.Binding
{
    [DeclareToggleGroup("Toggle", Title = "Override Theme Database")]
    public class ThemeBinder : DebugBehaviour
    {
        [Group("Toggle")]
        [OnValueChanged("Editor_ValueChanged_OverrideThemeDatabase")]
        [SerializeField] private bool _overrideThemeDatabase;
        
        [Group("Toggle")]
        [Dropdown("EditorProp_ThemeDatabaseList")]
        [SerializeField] private ThemeDatabase _themeDatabase;
        
        [LabelText("Key"), LabelWidth(35)]
        [Dropdown("EditorProp_ThemeEntryList")]
        [ValidateInput("Editor_Validation_GUID")]
        [SerializeField] private string _guid;
        
        [SerializeField, HideInInspector] protected Theme.Entry Entry;
        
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
            Entry?.Binder?.Dispose();
            
            _themeDatabase.ThemeChanged -= ChangeTheme;
        }
        
        protected virtual void ChangeTheme(Theme theme)
        {
            if (!_themeDatabase.CurrentTheme.TryGetEntryByGUID(_guid, out var entry))
            {
                Debug.LogError($"[Styling][Theme Binder] Theme entry \"{_guid}\" was not found in \"{_themeDatabase.CurrentTheme.Name}\" theme", this);
                
                return;
            }

            if (Entry is { Binder: { } })
            {
                Entry.Binder.Unbind(this);
                Entry.Binder.Dispose();
            }

            Entry = entry;

            Entry.Binder.Init();
            Entry.Binder.Bind(this);
            
            OnBind();
        }
        
        protected virtual void OnBind()
        {
        }
        
        #region EDITOR - TRI INSPECTOR
        
#if UNITY_EDITOR
        [UsedImplicitly]
        private TriDropdownList<ThemeDatabase> EditorProp_ThemeDatabaseList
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
        
        [UsedImplicitly]
        private TriDropdownList<string> EditorProp_ThemeEntryList
        {
            get
            {
                var list = new TriDropdownList<string>
                {
                    { "[None]", string.Empty }
                };
                
                if (!_themeDatabase) return list;
                
                foreach (var definitionEntry in _themeDatabase.Definition.Entries)
                {
                    if (definitionEntry?.Type == null) continue;

                    if (_themeDatabase.CurrentTheme.TryGetEntryByGUID(definitionEntry.GUID, out var entry))
                    {
                        if (entry.Binder.GetType().BaseType!.IsGenericType)
                        {
                            if (GetComponent(entry.Binder.GetType().BaseType!.GenericTypeArguments[0]))
                            {
                                list.Add(entry.ID, entry.GUID);
                            }
                        }
                        else
                        {
                            list.Add(entry.ID, entry.GUID);
                        }
                    }
                }
                
                return list;
            }
        }
        
        [ContextMenu("Refresh")]
        internal void Editor_Refresh()
        {
            if (!enabled) return;
            
            _themeDatabase = GetThemeDatabase();

            if (!_themeDatabase || !_themeDatabase.CurrentTheme || !_themeDatabase.CurrentTheme.TryGetEntryByGUID(_guid, out var entry))
            {
                return;
            }
            
            entry.Binder.Init();
            entry.Binder.Bind(this);
            
            OnBind();
            
            return;

            ThemeDatabase GetThemeDatabase()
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
        }

        [UsedImplicitly]
        private void Editor_ValueChanged_OverrideThemeDatabase()
        {
            _themeDatabase = _overrideThemeDatabase ? _themeDatabase : null;
        }

        [UsedImplicitly]
        private TriValidationResult Editor_Validation_GUID()
        {
            Editor_Refresh();
            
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
            
            if (!themeDatabase.CurrentTheme.TryGetEntryByGUID(_guid, out var entry))
            {
                return TriValidationResult.Error("Theme entry was not found");
            }
            
            return entry.Binder.Validate(this);
        }
#endif
        
        #endregion
    }
}