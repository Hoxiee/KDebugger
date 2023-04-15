using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using KDebugger.Core.ServiceLocator;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.Settings;
using KDebugger.Workflow;
using UnityEngine;
using UnityEngine.UI;
using Debug = UnityEngine.Debug;

namespace KDebugger.Core.Styling
{
    [HideMonoScript]
    [CreateAssetMenu(menuName = "KDebugger/Theme", fileName = "New Theme", order = 111)]
    public sealed class Theme : DebugScriptableObject, IDebugService
    {
        [HideLabel] [ValidateInput(nameof(ValidateThemeEntries))]
        [TableList(Draggable = false, AlwaysExpanded = true, HideAddButton = true, HideRemoveButton = true, AllowToggleVisibility = false)]
        [SerializeField] private List<ThemeEntry> _entries = new List<ThemeEntry>();
        
#if UNITY_EDITOR
        private void Reset()
        {
            _entries.Clear();
            
            Refresh();
        }

        private TriValidationResult ValidateThemeEntries()
        {
            var bootSettings = KBootSettings.GetInstance();

            if (!bootSettings)
            {
                return TriValidationResult.Error("BootSettings was not found.");
            }

            var themeEntries = bootSettings.ThemeDefinition;

            if (!themeEntries)
            {
                return TriValidationResult.Error("ThemeEntries is not set in BootSettings.");
            }
            
            return TriValidationResult.Valid;
        }
#endif
        
        [Conditional("UNITY_EDITOR")]
        internal void Refresh()
        {
#if UNITY_EDITOR
            var cachedEntries = _entries.ToArray();
            
            var bootSettings = KBootSettings.GetInstance();

            if (!bootSettings)
            {
                return;
            }

            var themeEntries = bootSettings.ThemeDefinition;

            if (!themeEntries)
            {
                return;
            }
            
            var definitions = themeEntries.Colors;
            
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
            [DisplayAsString] [TableElementSettings(MinSize = 125)]
            [SerializeField] private string _name;
            
            [ShowIf(nameof(_type), DefinitionType.ColorWithImage)]
            [LabelText("Img.")] [TableElementSettings(MinSize = 45, MaxSize = 45)]
            [SerializeField] private Image _image;
            
            [LabelText("Norm.")] [TableElementSettings(MinSize = 45, MaxSize = 45)]
            [SerializeField] private Color _normal = Color.white;
            
            [ShowIf(nameof(_type), DefinitionType.Selectable)]
            [LabelText("High.")] [TableElementSettings(MinSize = 45, MaxSize = 45)]
            [SerializeField] private Color _highlighted = new Color32(245, 245, 245, 255);
            
            [ShowIf(nameof(_type), DefinitionType.Selectable)]
            [LabelText("Press.")] [TableElementSettings(MinSize = 45, MaxSize = 45)]
            [SerializeField] private Color _pressed = new Color32(200, 200, 200, 255);
            
            [ShowIf(nameof(_type), DefinitionType.Selectable)]
            [LabelText("Sel.")] [TableElementSettings(MinSize = 45, MaxSize = 45)]
            [SerializeField] private Color _selected = new Color32(245, 245, 245, 255);
            
            [ShowIf(nameof(_type), DefinitionType.Selectable)]
            [LabelText("Dsbld.")] [TableElementSettings(MinSize = 45, MaxSize = 45)]
            [SerializeField] private Color _disabled = new Color32(200, 200, 200, 128);
            
            private DefinitionType _type;

            public DefinitionType Type => _type;
            public string Name => _name;
            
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
            }
        }
    }
}