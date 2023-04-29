using System;
using System.Collections.Generic;
using System.Linq;
using KDebugger.Plugins.ShizoGames.Utilities;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.Styling.Binding;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Services.Styling
{
    [CreateAssetMenu(menuName = MenuPaths.ROOT + "Styling/Theme", fileName = "New Theme", order = 111)]
    public sealed class Theme : DebugScriptableObject
    {
        // TODO: Make once init in inspector to select attached database.
        [PropertySpace(0, 16)]
        [OnValueChanged(nameof(Refresh))]
        [SerializeField] private ThemeDatabase _attachedDatabase;
        
        [ValidateInput(nameof(ValidateName))]
        [SerializeField] private string _name;
        
        [HideLabel]
        [ListDrawerSettings(Draggable = false, AlwaysExpanded = true, HideAddButton = true, HideRemoveButton = true)]
        [SerializeField] private List<Entry> _entries = new List<Entry>();
        
        public ThemeDatabase AttachedDatabase => _attachedDatabase;
        public string Name => _name;
        
#if UNITY_EDITOR
        private void Reset()
        {
            _entries.Clear();
            
            Refresh();
        }
        
        internal void Refresh()
        {
            if (!_attachedDatabase || _attachedDatabase.Definition == null)
            {
                _entries.Clear();
                
                return;
            }
            
            var cachedEntries = _entries.ToArray();
            var entries = new List<Entry>();
            
            _entries.Clear();
            
            foreach (var definitionEntry in _attachedDatabase.Definition.Entries)
            {
                var result = cachedEntries
                    .FirstOrDefault(t => t.BinderType == definitionEntry.Type && t.ID == definitionEntry.ID);
                
                if (result != null)
                {
                    entries.Add(result);
                    
                    continue;
                }
                
                if (definitionEntry.Type != null)
                {
                    entries.Add(new Entry(definitionEntry));
                }
            }
            
            foreach (var entry in entries)
            {
                _entries.Add(entry);
            }
        }
#endif
        
        public bool TryGetEntry(string key, out Entry entry)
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

#if UNITY_EDITOR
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
#endif
        
        [DeclareHorizontalGroup("Group")]
        [DeclareBoxGroup("Group/Binder", Title = "$" + nameof(ID), HeaderColor = "#00FFFF")]
        [Serializable]
        public sealed class Entry
        {
            [DisplayAsString, HideLabel]
            [SerializeField, HideInInspector] private string _id;
            
            [Group("Group/Binder")]
            [InlineProperty, HideLabel]
            [PropertySpace(0, 4)]
            [SerializeReference, HideReferencePicker] private BinderBase _binderDefinition;
            
            public string ID => _id;
            public Type BinderType => _binderDefinition.GetType();
            
            public BinderBase Binder { get; private set; }
            
            internal Entry(ThemeDatabase.ThemeDefinition.Entry entry)
            {
                _id = entry.ID;
                _binderDefinition = Activator.CreateInstance(entry.Type) as BinderBase;
            }
            
            public void ResetBinder()
            {
                Binder = null;
            }
            
            public void CreateBinder()
            {
                Binder ??= _binderDefinition.Clone() as BinderBase;
            }
        }
    }
}