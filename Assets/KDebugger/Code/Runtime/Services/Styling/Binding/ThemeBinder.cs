using KDebugger.Core;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Services.Styling.Binding
{
    public class ThemeBinder : DebugBehaviour
    {
        [SerializeField] private string _guid;
        
        [SerializeField, HideInInspector] protected Theme.Entry Entry;
        
        protected override void Awaked()
        {
            if (!this) return;
            
            ChangeTheme(KBootSettings.ThemeDatabase.CurrentTheme);
            
            KBootSettings.ThemeDatabase.ThemeChanged += ChangeTheme;
        }

        protected override void Destroyed()
        {
            Entry?.Binder?.Dispose();
            
            KBootSettings.ThemeDatabase.ThemeChanged -= ChangeTheme;
        }
        
        protected virtual void ChangeTheme(Theme theme)
        {
            if (!KBootSettings.ThemeDatabase.CurrentTheme.TryGetEntryByGUID(_guid, out var entry))
            {
                Debug.LogError($"[Styling][Theme Binder] Theme entry \"{_guid}\" was not found in \"{KBootSettings.ThemeDatabase.CurrentTheme.Name}\" theme", this);
                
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

        public void Refresh()
        {
            if (Entry == null) return;
            
            Entry.Binder.Bind(this);
        }
        
        #region EDITOR
        
#if UNITY_EDITOR
        [ContextMenu("Refresh")]
        internal void Editor_Refresh()
        {
            if (!enabled) return;
            
            if (!KBootSettings.ThemeDatabase.CurrentTheme || 
                !KBootSettings.ThemeDatabase.CurrentTheme.TryGetEntryByGUID(_guid, out var entry))
            {
                return;
            }
            
            entry.Binder.Init();
            entry.Binder.Bind(this);
            
            OnBind();
        }
#endif
        
        #endregion
    }
}