using KDebugger.Core;
using KDebugger.Services.Settings;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Services.Styling.Binding
{
    public class ThemeBinder : DebugBehaviour
    {
#if UNITY_EDITOR
        [Dropdown(nameof(EditorProp_ThemeEntryList))]
#endif
        [SerializeField] private string _guid;
        
        [SerializeField, HideInInspector] protected Theme.Entry Entry;

        [SerializeField] private ThemeDatabase _themeDatabase;

#if UNITY_EDITOR
        private DropdownList<string> EditorProp_ThemeEntryList
        {
            get
            {
                var list = new DropdownList<string>()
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
#endif
        
        protected override void Awaked()
        {
            _themeDatabase = KDebug.Services.Resolve<ThemeDatabase>();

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
        
        #region EDITOR
        
#if UNITY_EDITOR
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
                return !KBootSettings.ThemeDatabase ? _themeDatabase : KBootSettings.ThemeDatabase;
            }
        }
#endif
        
        #endregion
    }
}