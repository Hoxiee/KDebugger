using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using KDebugger.Core.ServiceLocator;
using KDebugger.Core.Styling.Binding;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.Settings;
using KDebugger.Workflow;
using UnityEngine;

#if UNITY_EDITOR
using KDebugger.Plugins.ShizoGames.Utilities;
#endif

namespace KDebugger.Core.Styling
{
    [CreateAssetMenu(menuName = MenuPaths.ROOT + "Theme", fileName = "New Theme", order = 111)]
    public sealed class Theme : DebugScriptableObject, IDebugService
    {
        [ValidateInput(nameof(ValidateName))]
        [SerializeField] private string _name;
        
        [Space]
        [HideLabel]
        [ValidateInput(nameof(ValidateThemeEntries))]
        [ListDrawerSettings(Draggable = false, AlwaysExpanded = true, HideAddButton = true, HideRemoveButton = true)]
        [SerializeField] private List<ThemeEntry> _entries = new List<ThemeEntry>();
        
        public string Name => _name;
        
        public bool TryGetEntry(string key, out ThemeEntry entry)
        {
            var result = _entries.FirstOrDefault(t => t.Name == key);
            
            if (result == null)
            {
                entry = null;
                
                return false;
            }
            
            entry = result;
            
            return true;
        }
        
        /// <summary>
        /// Updates all available theme entries using the ThemeDefinition specified in BootSettings.
        /// </summary>
        /// <remarks>
        /// Only works if UNITY_EDITOR is defined.
        /// </remarks>
        [Conditional("UNITY_EDITOR")]
        internal void Refresh()
        {
#if UNITY_EDITOR
            var cachedEntries = _entries.ToArray();
            
            if (!KBootSettings.TryGetInstance(out var bootSettings)) return;
            
            var themeEntries = bootSettings.ThemeDefinition;
            
            if (!themeEntries) return;
            
            _entries.Clear();
            
            var entries = new List<ThemeEntry>();
            
            foreach (var definition in themeEntries.Entries)
            {
                var entry = cachedEntries.FirstOrDefault(t => t.Binder.GetType() == definition.Type && t.Name == definition.Name);
                
                if (entry != null)
                {
                    entries.Add(entry);
                    
                    continue;
                }
                
                if (definition.Type != null)
                {
                    entries.Add(new ThemeEntry(definition));
                }
            }
            
            foreach (var entry in entries)
            {
              _entries.Add(entry);
            }
#endif
        }

#if UNITY_EDITOR
        private TriValidationResult ValidateName()
        {
            if (string.IsNullOrEmpty(_name))
            {
                return TriValidationResult.Warning("Theme name cannot be empty.");
            }
                    
            foreach (var theme in AssetDatabaseUtility.LoadAllAssetsWithType<Theme>(typeof(Theme)))
            {
                if (this != theme && theme.Name == _name)
                {
                    return TriValidationResult.Error("This name is already used in another theme.");
                }
            }
            
            return TriValidationResult.Valid;
        }
        
        private TriValidationResult ValidateThemeEntries()
        {
            if (!KBootSettings.TryGetInstance(out var bootSettings))
            {
                return TriValidationResult.Error("BootSettings was not found.");
            }
            
            return bootSettings.ThemeDefinition 
                ? TriValidationResult.Valid 
                : TriValidationResult.Error("ThemeEntries is not set in BootSettings.");
        }
#endif
        
        [DeclareHorizontalGroup("Group")]
        [DeclareBoxGroup("Group/Binder", Title = "$" + nameof(Name))]
        [Serializable]
        public sealed class ThemeEntry
        {
            [DisplayAsString, HideLabel]
            [SerializeField, HideInInspector] private string _name;
            
            [Group("Group/Binder")]
            [InlineProperty, HideLabel]
            [SerializeReference, HideReferencePicker] private BinderBase _binder;
            
            public string Name => _name;
            public BinderBase Binder => _binder;
            
            public ThemeEntry(ThemeDefinition.ThemeEntryDefinition entry)
            {
                _name = entry.Name;
                _binder = Activator.CreateInstance(entry.Type) as BinderBase;
            }
        }
    }
}