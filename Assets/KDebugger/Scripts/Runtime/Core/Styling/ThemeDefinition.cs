using System;
using System.Collections.Generic;
using System.Linq;
using KDebugger.Plugins.TriInspector;
using KDebugger.Workflow;
using UnityEditor;
using UnityEngine;

namespace KDebugger.Core.Styling
{
#if KDEBUGGER_DEV
    [CreateAssetMenu(menuName = MenuPaths.INTERNAL + "Theme Definition", fileName = "Theme Definition", order = 111)]
#endif
    [HideMonoScript]
    public sealed class ThemeDefinition : DebugScriptableObject
    {
        [ListDrawerSettings(AlwaysExpanded = true)]
        [ValidateInput(nameof(ValidateEntriesList))]
        [SerializeField] private List<ThemeEntryDefinition> _entries = new List<ThemeEntryDefinition>();
        
        public IReadOnlyList<ThemeEntryDefinition> Entries => _entries;
        
#if UNITY_EDITOR
        [ContextMenu("Refresh All Themes")]
        private void RefreshAllThemes()
        {
            var guids = AssetDatabase.FindAssets($"t:{nameof(Theme)}");
            
            foreach (var guid in guids)
            {
                var theme = AssetDatabase.LoadAssetAtPath<Theme>(AssetDatabase.GUIDToAssetPath(guid));
                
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
            
            RefreshAllThemes();
            
            return TriValidationResult.Valid;
        }
#endif
        
        [DeclareHorizontalGroup("Group", Sizes = new float[] { 0, 125 })]
        [Serializable]
        public sealed class ThemeEntryDefinition
        {
            [GroupNext("Group")]
            [HideLabel]
            [SerializeField] private string _name;
            
            [HideLabel]
            [SerializeField] private Theme.ThemeEntry.DefinitionType _type;
            
            public Theme.ThemeEntry.DefinitionType Type => _type;
            public string Name => _name;
        }
    }
}