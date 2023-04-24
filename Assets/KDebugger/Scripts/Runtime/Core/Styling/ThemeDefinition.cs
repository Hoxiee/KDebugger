using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using KDebugger.Core.Styling.Binding;
using KDebugger.Plugins.TriInspector;
using KDebugger.Workflow;
using UnityEngine;

#if UNITY_EDITOR
using KDebugger.Plugins.ShizoGames.Utilities;
#endif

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
        
#if UNITY_EDITOR
        [ContextMenu("Refresh All Themes")]
        private void RefreshAllThemes()
        {
            foreach (var theme in AssetDatabaseUtility.LoadAllAssetsWithType<Theme>(typeof(Theme)))
            {
                theme.Refresh();
            }
        }
#endif
        
        [DeclareHorizontalGroup("Group", Sizes = new float[] { 0, 125 })]
        [Serializable]
        public sealed class ThemeEntryDefinition
        {
            [GroupNext("Group")]
            [HideLabel]
            [SerializeField] private string _name;
            
            [HideLabel] [Dropdown(nameof(BinderValues))]
            [SerializeField] private string _type;
            
            public string Name => _name;
            public Type Type => Type.GetType(_type);
            
#if UNITY_EDITOR
            private TriDropdownList<string> BinderValues
            {
                get
                {
                    var list = new TriDropdownList<string>();
                    
                    foreach (var type in typeof(BinderBase).Assembly.GetTypes())
                    {
                        if (!type.IsSubclassOf(typeof(BinderBase)) || type.IsGenericType) continue;
                        
                        var displayName = type.Name.EndsWith("Binder")
                            ? type.Name.Substring(0, type.Name.Length - 6)
                            : type.Name;
                        
                        displayName = Regex.Replace(displayName, @"(?<!^)([A-Z])", " $1");
                        
                        list.Add(displayName, type.AssemblyQualifiedName);
                    }
                    
                    return list;
                }
            }
#endif
        }
    }
}