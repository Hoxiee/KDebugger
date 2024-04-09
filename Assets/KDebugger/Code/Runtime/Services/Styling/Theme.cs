using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using JetBrains.Annotations;
using KDebugger.Core;
using KDebugger.Services.Styling.Binding;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Services.Styling
{
    [CreateAssetMenu(menuName = MenuPaths.ROOT + "Theme", fileName = "New Theme", order = MenuPaths.ITEM_ORDER_SETTINGS)]
    public sealed class Theme : DebugScriptableObject
    {
        [SerializeField] private string _name;
        [SerializeField] private List<Entry> _entries = new List<Entry>();
        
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
        /// <remarks>Method only for Editor!</remarks>
        [ContextMenu("Refresh")]
        internal void Editor_Refresh()
        {
            if (!KBootSettings.ThemeDatabase || KBootSettings.ThemeDatabase.Definition == null)
            {
                _entries.Clear();
                
                return;
            }
            
            var cachedEntries = _entries.ToArray();
            var newEntries = new List<Entry>();
            
            _entries.Clear();
            
            foreach (var definitionEntry in KBootSettings.ThemeDatabase.Definition.Entries)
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
        
        /// <remarks>Method only for Editor!</remarks>
        private void Editor_RefreshAllBinders()
        {
            KBootSettings.ThemeDatabase.Editor_RefreshAllBinders();
        }
#endif
        
        [Serializable]
        [SuppressMessage("ReSharper", "InconsistentNaming")]
        public sealed class Entry
        {
            [field: SerializeField, HideInInspector] public string GUID { get; private set; }
            
            [SerializeField, HideInInspector] private string _id;
            [SerializeReference] private BinderBase _binderDefinition;
            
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
            /// <remarks>Method only for Editor!</remarks>
            internal void UpdateID(string newID)
            {
                _id = newID;
            }
            
            /// <remarks>Method only for Editor!</remarks>
            internal void GenerateGUID()
            {
                GUID = Guid.NewGuid().ToString();
            }
#endif
        }
    }
}