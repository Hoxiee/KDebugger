using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using KDebugger.Core.ServiceLocator;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.Settings;
using KDebugger.Workflow;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace KDebugger.Core.Styling
{
    [HideMonoScript]
    [CreateAssetMenu(menuName = MenuPaths.ROOT + "Theme", fileName = "New Theme", order = 111)]
    public sealed class Theme : DebugScriptableObject, IDebugService
    {
        [ValidateInput(nameof(ValidateName))]
        [SerializeField] private string _name;
        
        [Space]
        [ValidateInput(nameof(ValidateThemeEntries))] [HideLabel]
        [TableList(Draggable = false, AlwaysExpanded = true, HideAddButton = true, HideRemoveButton = true, AllowToggleVisibility = false)]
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
        
#if UNITY_EDITOR
        private void Reset()
        {
            _entries.Clear();
            
            Refresh();
        }
        
        private TriValidationResult ValidateName()
        {
            if (string.IsNullOrEmpty(_name))
            {
                return TriValidationResult.Warning("Theme name cannot be empty.");
            }
            
            var guids = AssetDatabase.FindAssets($"t:{nameof(Theme)}");
                    
            foreach (var guid in guids)
            {
                var theme = AssetDatabase.LoadAssetAtPath<Theme>(AssetDatabase.GUIDToAssetPath(guid));

                if (this != theme && theme.Name == Name)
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

            var definitions = themeEntries.Entries;
            
            _entries.Clear();

            var entries = new List<ThemeEntry>();
            
            foreach (var definition in definitions)
            {
                var entry = cachedEntries.FirstOrDefault(t => t.Type == definition.Type && t.Name == definition.Name);
                
                if (entry != null)
                {
                    entries.Add(entry);
                    
                    continue;
                }
                
                entries.Add(definition);
            }

            _entries = entries;
#endif
        }
        
        [Serializable]
        public sealed class ThemeEntry
        {
            [TableElementSettings(MinSize = 150)]
            [DisplayAsString]
            [SerializeField] private string _name;
            
            [ShowIf(nameof(_type), ConditionType.Or, DefinitionType.ColorWithImage, DefinitionType.SelectableWithImage)]
            [TableElementSettings(MinSize = 45, MaxSize = 45)]
            [LabelText("Img.")]
            [SerializeField] private Sprite _image;
            
            [TableElementSettings(MinSize = 45, MaxSize = 45)]
            [LabelText("Norm.")]
            [SerializeField] private Color _normal = Color.white;
            
            [ShowIf(nameof(_type), ConditionType.Or, DefinitionType.Selectable, DefinitionType.SelectableWithImage)]
            [TableElementSettings(MinSize = 45, MaxSize = 45)]
            [LabelText("High.")]
            [SerializeField] private Color _highlighted = new Color32(245, 245, 245, 255);
            
            [ShowIf(nameof(_type), ConditionType.Or, DefinitionType.Selectable, DefinitionType.SelectableWithImage)]
            [TableElementSettings(MinSize = 45, MaxSize = 45)]
            [LabelText("Press.")]
            [SerializeField] private Color _pressed = new Color32(200, 200, 200, 255);
            
            [ShowIf(nameof(_type), ConditionType.Or, DefinitionType.Selectable, DefinitionType.SelectableWithImage)]
            [TableElementSettings(MinSize = 45, MaxSize = 45)]
            [LabelText("Sel.")]
            [SerializeField] private Color _selected = new Color32(245, 245, 245, 255);
            
            [ShowIf(nameof(_type), ConditionType.Or, DefinitionType.Selectable, DefinitionType.SelectableWithImage)]
            [TableElementSettings(MinSize = 45, MaxSize = 45)]
            [LabelText("Dsbld.")]
            [SerializeField] private Color _disabled = new Color32(200, 200, 200, 128);
            
            private DefinitionType _type;
            
            public DefinitionType Type => _type;
            public string Name => _name;
            public Sprite Image => _image;
            public Color Normal => _normal;
            public Color Highlighted => _highlighted;
            public Color Pressed => _pressed;
            public Color Selected => _selected;
            public Color Disabled => _disabled;
            
            public ThemeEntry(DefinitionType type, string name)
            {
                _type = type;
                _name = name;
            }
            
            public enum DefinitionType
            {
                Color,
                ColorWithImage,
                Selectable,
                SelectableWithImage,
            }
        }
    }
}