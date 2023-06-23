using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.Styling.Binding;
using KDebugger.Workflow;
using UnityEngine;

#if UNITY_EDITOR
using KDebugger.Plugins.ShizoGames.ShizoUtility.Editor;
#endif

namespace KDebugger.Services.Styling
{
    [CreateAssetMenu(menuName = MenuPaths.ROOT + "Styling/Theme", fileName = "New Theme", order = 111)]
    public sealed class Theme : DebugScriptableObject
    {
        // TODO: Make once init in inspector to select attached database.
        [PropertySpace(0, 16)]
        [OnValueChanged("Editor_Refresh")]
        [SerializeField] private ThemeDatabase _attachedDatabase;
        
        [ValidateInput("Editor_Validation_Name")]
        [SerializeField] private string _name;
        
        [OnValueChanged("Editor_RefreshAllBinders")]
        [ListDrawerSettings(Draggable = false, AlwaysExpanded = true, HideAddButton = true, HideRemoveButton = true)]
        [SerializeField] private List<Entry> _entries = new List<Entry>();
        
        public ThemeDatabase AttachedDatabase => _attachedDatabase;
        public string Name => _name;
        
#if UNITY_EDITOR
        private void Reset()
        {
            _entries.Clear();
            
            Editor_Refresh();
        }
#endif
        
        [PublicAPI]
        public bool TryGetEntryByKey(string key, out Entry entry)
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
        
        [PublicAPI]
        public bool TryGetEntryByGUID(string guid, out Entry entry)
        {
            var result = _entries.FirstOrDefault(t => t.GUID == guid);
            
            if (result == null)
            {
                entry = null;
                
                return false;
            }
            
            entry = result;
            
            return true;
        }
        
        [PublicAPI]
        public bool TryGetBinder<T>(string key, out T binder) where T : BinderBase
        {
            var result = _entries.FirstOrDefault(t => t.ID == key);
            
            if (result == null)
            {
                binder = null;
                
                return false;
            }
            
            binder = result.Binder as T;
            
            return binder != null;
        }
        
#if UNITY_EDITOR
        [UsedImplicitly]
        [ContextMenu("Refresh")]
        internal void Editor_Refresh()
        {
            if (!_attachedDatabase || _attachedDatabase.Definition == null)
            {
                _entries.Clear();
                
                return;
            }
            
            var cachedEntries = _entries.ToArray();
            var newEntries = new List<Entry>();
            
            _entries.Clear();
            
            foreach (var definitionEntry in _attachedDatabase.Definition.Entries)
            {
                var result = cachedEntries
                    .FirstOrDefault(t => t.BinderType == definitionEntry.Type && t.GUID == definitionEntry.GUID);

                if (result != null)
                {
                    result.UpdateID(definitionEntry.ID);
                    newEntries.Add(result);
                    
                    continue;
                }
                
                if (definitionEntry.Type != null)
                {
                    newEntries.Add(new Entry(definitionEntry));
                }
            }
            
            foreach (var entry in newEntries)
            {
                _entries.Add(entry);
            }
        }
        
        [UsedImplicitly]
        private void Editor_RefreshAllBinders()
        {
            _attachedDatabase.Editor_RefreshAllBinders();
        }
        
        [UsedImplicitly]
        private TriValidationResult Editor_Validation_Name()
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
        [DeclareBoxGroup("Group/Binder", Title = "$" + nameof(ID), HeaderColor = "#FFAA00")]
        [Serializable]
        public sealed class Entry
        {
            [field: SerializeField, HideInInspector] public string GUID { get; private set; }
            
            [DisplayAsString, HideLabel]
            [SerializeField, HideInInspector] private string _id;
            
            [Group("Group/Binder")]
            [InlineProperty, HideLabel]
            [PropertySpace(0, 4)]
            [SerializeReference, HideReferencePicker] private BinderBase _binderDefinition;
            
            public string ID => _id;
            public Type BinderType => _binderDefinition.GetType();
            
            public BinderBase Binder => _binderDefinition;
            
            internal Entry(ThemeDatabase.ThemeDefinition.Entry entry)
            {
                GUID = entry.GUID;
                
                _id = entry.ID;
                _binderDefinition = Activator.CreateInstance(entry.Type) as BinderBase;
            }
            
#if UNITY_EDITOR
            /// <summary>
            /// Only works in unity editor.
            /// </summary>
            internal void UpdateID(string newID)
            {
                _id = newID;
            }
#endif
        }
    }
}