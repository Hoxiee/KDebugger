using System.Collections.Generic;
using System.Linq;
using KDebugger.Core;
using KDebugger.Services.Styling.Binding;
using UnityEditor;
using UnityEngine.UIElements;

namespace KDebugger.Editor.UI.Editors
{
    [CustomEditor(typeof(ThemeBinder))]
    public sealed class ThemeBinderEditor : UnityEditor.Editor
    {
        private SerializedProperty _guidProperty;
        
        private ThemeBinder _themeBinder;
        private Dictionary<string, string> _guids;
        
        private void Awake()
        {
            _guidProperty = serializedObject.FindProperty("_guid");
            
            _themeBinder = (ThemeBinder)serializedObject.targetObject;
        }
        
        public override VisualElement CreateInspectorGUI()
        {
            if (!KBootSettings.ThemeDatabase) return new Label("ThemeDatabase is missing.");
            
            UpdateGuids();
            
            var element = new DropdownField("Key")
            {
                choices = _guids.Keys.ToList()
            };
            
            element.RegisterValueChangedCallback(evt =>
            {
                _guidProperty.stringValue = _guids[evt.newValue];

                serializedObject.ApplyModifiedPropertiesWithoutUndo();
                
                _themeBinder.Editor_Refresh();
            });
            
            element.SetValueWithoutNotify(_guids.FirstOrDefault(kvp => kvp.Value == _guidProperty.stringValue).Key);
            
            return element;
        }
        
        private void UpdateGuids()
        {
            _guids = new Dictionary<string, string> {{"[None]", string.Empty}};
            
            foreach (var definitionEntry in KBootSettings.ThemeDatabase.Definition.Entries)
            {
                if (definitionEntry?.Type == null) continue;

                if (KBootSettings.ThemeDatabase.CurrentTheme.TryGetEntryByGUID(definitionEntry.GUID, out var entry))
                {
                    if (entry.Binder.GetType().BaseType!.IsGenericType)
                    {
                        if (_themeBinder!.GetComponent(entry.Binder.GetType().BaseType!.GenericTypeArguments[0]))
                        {
                            _guids.Add(entry.ID, entry.GUID);
                        }
                    }
                    else
                    {
                        _guids.Add(entry.ID, entry.GUID);
                    }
                }
            }
        }
    }
}