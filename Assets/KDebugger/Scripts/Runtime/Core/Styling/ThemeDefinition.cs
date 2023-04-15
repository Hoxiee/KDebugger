using System;
using System.Collections.Generic;
using System.Linq;
using KDebugger.Plugins.TriInspector;
using KDebugger.Workflow;
using UnityEditor;
using UnityEngine;

namespace KDebugger.Core.Styling
{
    [HideMonoScript]
    [CreateAssetMenu(menuName = "KDebugger/Internal/Theme Definition", fileName = "Theme Definition", order = 111)]
    public sealed class ThemeDefinition : DebugScriptableObject
    {
        [TableList(AlwaysExpanded = true)]
        [ValidateInput(nameof(ValidateEntriesList))]
        [SerializeField] private List<ThemeEntryDefinition> _entries = new List<ThemeEntryDefinition>();
        
        public IReadOnlyList<Theme.ThemeEntry> Colors => _entries.Select(t => t.ToColorDefinition()).ToList();
        
#if UNITY_EDITOR
        [ContextMenu("Refresh All Themes")]
        private void RefreshAllThemes()
        {
            var guids = AssetDatabase.FindAssets("t:Theme");
            var paths = guids.Select(AssetDatabase.GUIDToAssetPath);
            
            foreach (var path in paths)
            {
                var theme = AssetDatabase.LoadAssetAtPath<Theme>(path);
                
                theme.Refresh();
            }
        }
        
        private TriValidationResult ValidateEntriesList()
        {
            var hasDuplicates = _entries
                .GroupBy(x => new { x.Name })
                .Any(g => g.Count() > 1);
            
            if (hasDuplicates)
            {
                return TriValidationResult.Error("The list contains conflicting entries.");
            }
            else
            {
                RefreshAllThemes();
                
                return TriValidationResult.Valid;
            }
        }
#endif
        
        [Serializable]
        private sealed class ThemeEntryDefinition
        {
            [TableElementSettings(MinSize = 115, MaxSize = 115)]
            [SerializeField] private Theme.ThemeEntry.DefinitionType _type;
            
            [SerializeField] private string _name;
            
#if UNITY_EDITOR
            // public Theme.ThemeEntry.DefinitionType Type => _type;
            public string Name => _name;
#endif
            
            public Theme.ThemeEntry ToColorDefinition()
            {
                return new Theme.ThemeEntry(_type, _name);
            }
        }
    }
}