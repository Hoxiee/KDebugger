using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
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
    [CreateAssetMenu(menuName = MenuPaths.ROOT + "Styling/Theme", fileName = "New Theme", order = 111)]
    public sealed class Theme : DebugScriptableObject
    {
        [Dropdown(nameof(ThemeDatabaseList))]
        [OnValueChanged(nameof(ThemeDatabaseChanged))]
        [SerializeField] private ThemeDatabase _themeDatabase;
        
        [ValidateInput(nameof(ValidateName))]
        [SerializeField] private string _name;
        
        [HideLabel]
        [ValidateInput(nameof(ValidateEntriesList))]
        [ListDrawerSettings(Draggable = false, AlwaysExpanded = true, HideAddButton = true, HideRemoveButton = true)]
        [SerializeField] private List<ThemeEntry> _entries = new List<ThemeEntry>();
        
        public ThemeDatabase ThemeDatabase => _themeDatabase;
        public string Name => _name;
        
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
#endif
        
#if UNITY_EDITOR
        private void Reset()
        {
            _entries.Clear();
            
            Refresh();
        }
#endif
        
        public bool TryGetEntry(string key, out ThemeEntry entry)
        {
            var result = _entries.FirstOrDefault(t => t.ID == key);
            
            if (result == null)
            {
                entry = null;
                
                return false;
            }
            
            entry = result;
            
            return true;
        }

        /// <remarks>
        /// Only works in unity editor.
        /// </remarks>
        [Conditional("UNITY_EDITOR")]
        internal void Refresh()
        {
#if UNITY_EDITOR
            if (!_themeDatabase || _themeDatabase.Definition == null) return;
            
            var cachedEntries = _entries.ToArray();
            var entries = new List<ThemeEntry>();
            
            _entries.Clear();
            
            foreach (var definitionEntry in _themeDatabase.Definition.Entries)
            {
                var result = cachedEntries
                    .FirstOrDefault(t => t.Binder.GetType() == definitionEntry.Type && t.ID == definitionEntry.ID);
                
                if (result != null)
                {
                    entries.Add(result);
                    
                    continue;
                }
                
                if (definitionEntry.Type != null)
                {
                    entries.Add(new ThemeEntry(definitionEntry));
                }
            }
            
            foreach (var entry in entries)
            {
                _entries.Add(entry);
            }
#endif
        }
        
#if UNITY_EDITOR
        private void ThemeDatabaseChanged()
        {
            Refresh();
        }
        
        private TriValidationResult ValidateName()
        {
            if (string.IsNullOrEmpty(_name))
            {
                return TriValidationResult.Warning("Name cannot be empty");
            }
                    
            foreach (var theme in AssetDatabaseUtility.LoadAllAssetsWithType<Theme>(typeof(Theme)))
            {
                if (this != theme && theme.Name == _name)
                {
                    return TriValidationResult.Error("This name is already used in another theme");
                }
            }
            
            return TriValidationResult.Valid;
        }
        
        private TriValidationResult ValidateEntriesList()
        {
            if (!KBootSettings.TryGetInstance(out var bootSettings))
            {
                return TriValidationResult.Error("BootSettings was not found");
            }
            
            return bootSettings.ThemeDatabase
                ? TriValidationResult.Valid 
                : TriValidationResult.Error("ThemeDatabase is not set in BootSettings");
        }
#endif
        
        [DeclareHorizontalGroup("Group")]
        [DeclareBoxGroup("Group/Binder", Title = "$" + nameof(ID), HeaderColor = "#00FFFF")]
        [Serializable]
        public sealed class ThemeEntry
        {
            [DisplayAsString, HideLabel]
            [SerializeField, HideInInspector] private string _id;
            
            [Group("Group/Binder")]
            [InlineProperty, HideLabel] [PropertySpace(0, 4)]
            [SerializeReference, HideReferencePicker] private BinderBase _binder;
            
            public string ID => _id;
            public BinderBase Binder => _binder;

            internal ThemeEntry(ThemeDatabase.ThemeDefinition.Entry entry)
            {
                _id = entry.ID;
                _binder = Activator.CreateInstance(entry.Type) as BinderBase;
            }
        }
    }
}