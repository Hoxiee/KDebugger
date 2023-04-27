using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using KDebugger.Core.ServiceLocator;
using KDebugger.Core.Styling.Binding;
using KDebugger.Plugins.TriInspector;
using KDebugger.Workflow;
using UnityEngine;

#if UNITY_EDITOR
using KDebugger.Plugins.ShizoGames.Utilities;
#endif

namespace KDebugger.Core.Styling
{
    [HideMonoScript]
    [CreateAssetMenu(menuName = MenuPaths.ROOT + "Styling/Theme Database", fileName = "New ThemeDatabase", order = 111)]
    public sealed class ThemeDatabase : DebugScriptableObject, IDebugService
    {
        [ValidateInput(nameof(ValidateName))]
        [SerializeField] private string _name;
        
        [Dropdown(nameof(ThemeList))]
        [ValidateInput(nameof(ValidateCurrentTheme))]
        [SerializeField] private Theme _currentTheme;
        
        [InlineProperty, HideLabel]
        [OnValueChanged(nameof(RefreshAllThemes))]
        [SerializeField] private ThemeDefinition _definition = new ThemeDefinition();
        
        [LabelText("Attached themes")]
        [ValidateInput(nameof(ValidateThemes))]
        [SerializeField, ReadOnly, ShowInEditMode] private List<Theme> _themes = new List<Theme>();
        
        public event Action<Theme> ThemeChanged; 
        
        public string Name => _name;
        public Theme CurrentTheme => _currentTheme;
        public ThemeDefinition Definition => _definition;
        public IReadOnlyList<Theme> Themes => _themes;
        
#if UNITY_EDITOR
        private TriDropdownList<Theme> ThemeList
        {
            get
            {
                var list = new TriDropdownList<Theme>();
                
                foreach (var theme in _themes)
                {
                    list.Add(theme.Name, theme);
                }
                
                return list;
            }
        }
#endif
        
        public bool TrySetTheme(string theme)
        {
            var result = _themes.FirstOrDefault(t => t.Name == theme);
            
            if (result)
            {
                _currentTheme = result;
                
                ThemeChanged?.Invoke(_currentTheme);
                
                return true;
            }
            
            return false;
        }
        
        public bool TrySetTheme(Theme theme)
        {
            if (ThemeBelongsThisDatabase(theme))
            {
                var index = _themes.IndexOf(theme);
                
                _currentTheme = _themes[index];
                
                ThemeChanged?.Invoke(_currentTheme);
                
                return true;
            }
            
            return false;
        }
        
        public bool TryGetTheme(string themeName, out Theme theme)
        {
            var result = _themes.FirstOrDefault(t => t.Name == themeName);
            
            if (result)
            {
                theme = result;
                
                return true;
            }
            
            theme = null;
            
            return false;
        }
        
        public bool ThemeBelongsThisDatabase(Theme theme)
        {
            return _themes.Contains(theme);
        }
        
        public bool ThemeBelongsThisDatabase(string theme)
        {
            return _themes.Any(t => t.Name == theme);
        }
        
#if UNITY_EDITOR
        private void RefreshAllThemes()
        {
            foreach (var theme in _themes)
            {
                theme.Refresh();
            }
        }
#endif
        
#if UNITY_EDITOR
        private TriValidationResult ValidateName()
        {
            if (string.IsNullOrEmpty(_name))
            {
                return TriValidationResult.Warning("Name cannot be empty");
            }
            
            foreach (var database in AssetDatabaseUtility.LoadAllAssetsWithType<ThemeDatabase>(typeof(ThemeDatabase)))
            {
                if (this != database && database.Name == _name)
                {
                    return TriValidationResult.Error("This name is already used in another theme database");
                }
            }
            
            return TriValidationResult.Valid;
        }

        private TriValidationResult ValidateCurrentTheme()
        {
            if (!_currentTheme || _currentTheme.ThemeDatabase != this)
            {
                _currentTheme = null;
            }
            
            return TriValidationResult.Valid;
        }
        
        private TriValidationResult ValidateThemes()
        {
            foreach (var theme in _themes.ToArray())
            {
                if (!theme)
                {
                    _themes.Remove(theme);
                }
            }
            
            _themes.Clear();
            
            foreach (var theme in AssetDatabaseUtility.LoadAllAssetsWithType<Theme>(typeof(Theme)))
            {
                if (theme.ThemeDatabase == this)
                {
                    if (_themes.Contains(theme))
                    {
                        var index = _themes.IndexOf(theme);
                
                        _themes[index] = theme;
                    }

                    _themes.Add(theme);
                }
            }
            
            return TriValidationResult.Valid;
        }
#endif
        
        [Serializable]
        public sealed class ThemeDefinition
        {
            [ListDrawerSettings(AlwaysExpanded = true)]
            [ValidateInput(nameof(ValidateEntriesList))]
            [SerializeField] private List<Entry> _entries = new List<Entry>();
            
            public IReadOnlyList<Entry> Entries => _entries;
            
#if UNITY_EDITOR
            private TriValidationResult ValidateEntriesList()
            {
                var entryDefinition = _entries.Where(t => string.IsNullOrEmpty(t.ID)).ToArray();
                
                if (entryDefinition.Any())
                {
                    return TriValidationResult.Warning($"List contains {entryDefinition.Length.ToString()} empty entries");
                }
                
                var hasDuplicates = _entries
                    .GroupBy(x => new { x.ID })
                    .Any(g => g.Count() > 1);
                
                if (hasDuplicates)
                {
                    return TriValidationResult.Error("List contains conflicting entries");
                }
                
                return TriValidationResult.Valid;
            }
#endif
            
            [DeclareHorizontalGroup("Group", Sizes = new float[] { 0, 125 })]
            [Serializable]
            public sealed class Entry
            {
                [GroupNext("Group")]
                [HideLabel]
                [SerializeField] private string _id;
                
                [HideLabel] [Dropdown(nameof(BinderValues))]
                [SerializeField] private string _type;
                
                public string ID => _id;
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
}